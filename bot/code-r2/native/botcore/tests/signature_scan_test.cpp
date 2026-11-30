// Unit tests for the signature scanner, on synthetic buffers and a synthetic PE image.

#include <cstdio>
#include <cstring>
#include <initializer_list>
#include <vector>

#include "signature_scan.h"

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

using namespace botcore::sigscan;

namespace {

int g_failures = 0;
int g_checks = 0;

void Check(bool condition, const char* expression, int line) {
    ++g_checks;
    if (!condition) {
        ++g_failures;
        std::printf("FAIL line %d: %s\n", line, expression);
    }
}

#define CHECK(expr) Check((expr), #expr, __LINE__)

std::vector<std::byte> Bytes(std::initializer_list<int> values) {
    std::vector<std::byte> out;
    for (int v : values) out.push_back(static_cast<std::byte>(v));
    return out;
}

Pattern MustParse(const char* text) {
    auto pattern = Pattern::Parse(text);
    if (!pattern) {
        std::printf("FAIL: could not parse '%s'\n", text);
        ++g_failures;
        return *Pattern::Parse("00");
    }
    return *pattern;
}

void TestParse() {
    const auto pattern = Pattern::Parse("48 8b ?? ? C0");
    CHECK(pattern.has_value());
    CHECK(pattern->Size() == 5);
    CHECK(pattern->Bytes()[0].value == 0x48 && !pattern->Bytes()[0].wildcard);
    CHECK(pattern->Bytes()[1].value == 0x8B);
    CHECK(pattern->Bytes()[2].wildcard && pattern->Bytes()[3].wildcard);
    CHECK(pattern->Bytes()[4].value == 0xC0);
    CHECK(Pattern::Parse("  \t48  \n 8B ").has_value());

    CHECK(!Pattern::Parse("").has_value());
    CHECK(!Pattern::Parse("?? ??").has_value());  // nothing concrete to match
    CHECK(!Pattern::Parse("4").has_value());
    CHECK(!Pattern::Parse("488B").has_value());
    CHECK(!Pattern::Parse("4G").has_value());
    CHECK(!Pattern::Parse("48 ???").has_value());

    CHECK(MustParse("?? ?? 05").AnchorIndex() == 2);
}

void TestFind() {
    const auto data = Bytes({0x00, 0x48, 0x8B, 0x05, 0x11, 0x22, 0x48, 0x8B, 0x0D, 0x33, 0x44, 0xC3});

    CHECK(FindNext(data, MustParse("48 8B 05")) == 1u);
    CHECK(FindNext(data, MustParse("48 8B ??")) == 1u);
    CHECK(FindNext(data, MustParse("48 8B ??"), 2) == 6u);
    CHECK(FindNext(data, MustParse("48 8B 0D ?? ?? C3")) == 6u);  // match ending on the last byte
    CHECK(FindNext(data, MustParse("?? 8B 0D")) == 6u);           // leading wildcard
    CHECK(!FindNext(data, MustParse("48 8B 0F")).has_value());
    CHECK(!FindNext(data, MustParse("44 C3 00")).has_value());     // would run past the end
    CHECK(!FindNext(Bytes({0x48}), MustParse("48 8B")).has_value());
    CHECK(!FindNext({}, MustParse("48")).has_value());

    CHECK(MustParse("8B ?? 11").MatchesAt(data, 2));
    CHECK(!MustParse("8B ?? 11").MatchesAt(data, 7));
    CHECK(!MustParse("C3 00").MatchesAt(data, 11));
}

void TestUnique() {
    const auto data = Bytes({0x48, 0x8B, 0x05, 0x48, 0x8B, 0x0D, 0x48, 0x89});

    const ScanResult unique = FindUnique(data, MustParse("48 8B 0D"));
    CHECK(unique.status == ScanStatus::Unique);
    CHECK(unique.offset == 3);
    CHECK(FindUnique(data, MustParse("48 8B ??")).status == ScanStatus::Ambiguous);
    CHECK(FindUnique(data, MustParse("48 8B 0F")).status == ScanStatus::NotFound);

    // Overlapping matches count as two.
    CHECK(FindUnique(Bytes({0xAA, 0xAA, 0xAA}), MustParse("AA AA")).status == ScanStatus::Ambiguous);
}

// A 64-bit PE image with one code section and one data section, laid out as the loader
// would map it.
class SyntheticImage {
public:
    static constexpr std::size_t kSize = 0x3000;
    static constexpr std::size_t kCodeRva = 0x1000;
    static constexpr std::size_t kDataRva = 0x2000;
    static constexpr std::size_t kSectionSize = 0x200;

    SyntheticImage() : bytes_(kSize) {
        constexpr std::size_t ntOffset = 0x80;
        constexpr std::size_t fileHeader = ntOffset + 4;
        constexpr std::size_t optionalHeader = fileHeader + 20;
        constexpr std::uint16_t optionalHeaderSize = 240;
        constexpr std::size_t sectionTable = optionalHeader + optionalHeaderSize;

        Write<std::uint16_t>(0, 0x5A4D);
        Write<std::int32_t>(0x3C, ntOffset);
        Write<std::uint32_t>(ntOffset, 0x00004550);
        Write<std::uint16_t>(fileHeader, 0x8664);
        Write<std::uint16_t>(fileHeader + 2, 2);
        Write<std::uint16_t>(fileHeader + 16, optionalHeaderSize);
        Write<std::uint16_t>(optionalHeader, 0x20B);
        Write<std::uint32_t>(optionalHeader + 56, kSize);

        WriteSection(sectionTable, ".text", kCodeRva, 0x60000020);       // code | execute | read
        WriteSection(sectionTable + 40, ".data", kDataRva, 0xC0000040);  // initialized data | read | write
    }

    void Place(std::size_t rva, std::initializer_list<int> values) {
        std::size_t at = rva;
        for (int v : values) bytes_[at++] = static_cast<std::byte>(v);
    }

    const std::byte* Base() const { return bytes_.data(); }

private:
    template <class T>
    void Write(std::size_t offset, T value) {
        std::memcpy(bytes_.data() + offset, &value, sizeof(T));
    }

    void WriteSection(std::size_t header, const char* name, std::size_t rva, std::uint32_t characteristics) {
        std::memcpy(bytes_.data() + header, name, std::strlen(name));
        Write<std::uint32_t>(header + 8, kSectionSize);
        Write<std::uint32_t>(header + 12, static_cast<std::uint32_t>(rva));
        Write<std::uint32_t>(header + 36, characteristics);
    }

    std::vector<std::byte> bytes_;
};

void TestImageScan() {
    SyntheticImage image;
    image.Place(SyntheticImage::kCodeRva + 0x40, {0x40, 0x53, 0x48, 0x83, 0xEC, 0x20, 0x48, 0x8B, 0xD9});
    image.Place(SyntheticImage::kDataRva + 0x10, {0x40, 0x53, 0x48, 0x83, 0xEC, 0x20, 0x48, 0x8B, 0xD9});

    const auto sections = ExecutableSections(image.Base());
    CHECK(sections.size() == 1);
    CHECK(sections.size() == 1 && sections[0].data() == image.Base() + SyntheticImage::kCodeRva);
    CHECK(sections.size() == 1 && sections[0].size() == SyntheticImage::kSectionSize);

    // The copy in the data section is ignored: signatures name code.
    const ModuleScanResult found = FindUniqueInImage(image.Base(), MustParse("40 53 48 83 EC ?? 48 8B D9"));
    CHECK(found.status == ScanStatus::Unique);
    CHECK(found.address == reinterpret_cast<std::uintptr_t>(image.Base() + SyntheticImage::kCodeRva + 0x40));

    image.Place(SyntheticImage::kCodeRva + 0x100, {0x40, 0x53, 0x48, 0x83, 0xEC, 0x28, 0x48, 0x8B, 0xD9});
    CHECK(FindUniqueInImage(image.Base(), MustParse("40 53 48 83 EC ?? 48 8B D9")).status == ScanStatus::Ambiguous);
    CHECK(FindUniqueInImage(image.Base(), MustParse("40 53 48 83 EC 28")).status == ScanStatus::Unique);
    CHECK(FindUniqueInImage(image.Base(), MustParse("CC CC 90 90")).status == ScanStatus::NotFound);

    std::vector<std::byte> notAnImage(SyntheticImage::kSize);
    CHECK(ExecutableSections(notAnImage.data()).empty());
    CHECK(ExecutableSections(nullptr).empty());
}

#ifdef _WIN32
__declspec(noinline) int MarkerFunction(int value) { return value * 7 + 3; }

// The section parser on a real mapped image: this test executable.
void TestLoadedModule() {
    const auto* base = reinterpret_cast<const std::byte*>(GetModuleHandleW(nullptr));
    const auto* marker = reinterpret_cast<const std::byte*>(&MarkerFunction);
    bool inCode = false;
    for (const auto section : ExecutableSections(base)) {
        inCode = inCode || (marker >= section.data() && marker < section.data() + section.size());
    }
    CHECK(inCode);
    CHECK(MarkerFunction(1) == 10);
    CHECK(FindUniqueInModule(L"botcore-module-that-is-not-loaded.dll", MustParse("CC")).status ==
          ScanStatus::NotFound);
}
#endif

}  // namespace

int main() {
    TestParse();
    TestFind();
    TestUnique();
    TestImageScan();
#ifdef _WIN32
    TestLoadedModule();
#endif
    if (g_failures != 0) {
        std::printf("signature_scan_test: %d of %d checks FAILED\n", g_failures, g_checks);
        return 1;
    }
    std::printf("signature_scan_test: all %d checks passed\n", g_checks);
    return 0;
}
