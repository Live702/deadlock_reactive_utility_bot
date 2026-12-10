#include "signature_scan.h"

#include <cstring>
#include <utility>

#ifdef _WIN32
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#endif

namespace botcore::sigscan {
namespace {

std::optional<std::uint8_t> HexDigit(char c) noexcept {
    if (c >= '0' && c <= '9') return static_cast<std::uint8_t>(c - '0');
    if (c >= 'a' && c <= 'f') return static_cast<std::uint8_t>(c - 'a' + 10);
    if (c >= 'A' && c <= 'F') return static_cast<std::uint8_t>(c - 'A' + 10);
    return std::nullopt;
}

bool IsSpace(char c) noexcept { return c == ' ' || c == '\t' || c == '\r' || c == '\n'; }

// Minimal PE layout, read field by field so the parser does not depend on <windows.h>
// and can be tested on a synthetic image.
constexpr std::uint16_t kDosMagic = 0x5A4D;            // "MZ"
constexpr std::uint32_t kNtSignature = 0x00004550;     // "PE\0\0"
constexpr std::uint16_t kOptionalMagicPe32Plus = 0x20B;
constexpr std::size_t kDosLfanewOffset = 0x3C;
constexpr std::size_t kFileHeaderSize = 20;
constexpr std::size_t kSectionHeaderSize = 40;
constexpr std::size_t kSizeOfImageOffset = 56;          // within the PE32+ optional header
constexpr std::uint32_t kSectionMemExecute = 0x20000000;

template <class T>
T Read(const std::byte* base, std::size_t offset) noexcept {
    T value;
    std::memcpy(&value, base + offset, sizeof(T));
    return value;
}

}  // namespace

Pattern::Pattern(std::vector<PatternByte> bytes) : bytes_(std::move(bytes)) {
    while (bytes_[anchor_].wildcard) {
        ++anchor_;
    }
}

std::optional<Pattern> Pattern::Parse(std::string_view text) {
    std::vector<PatternByte> bytes;
    std::size_t i = 0;
    while (i < text.size()) {
        if (IsSpace(text[i])) {
            ++i;
            continue;
        }
        std::size_t end = i;
        while (end < text.size() && !IsSpace(text[end])) {
            ++end;
        }
        const std::string_view token = text.substr(i, end - i);
        i = end;

        if (token == "?" || token == "??") {
            bytes.push_back({0, true});
            continue;
        }
        if (token.size() != 2) {
            return std::nullopt;
        }
        const auto high = HexDigit(token[0]);
        const auto low = HexDigit(token[1]);
        if (!high || !low) {
            return std::nullopt;
        }
        bytes.push_back({static_cast<std::uint8_t>((*high << 4) | *low), false});
    }

    bool hasConcreteByte = false;
    for (const PatternByte& b : bytes) {
        hasConcreteByte = hasConcreteByte || !b.wildcard;
    }
    if (!hasConcreteByte) {
        return std::nullopt;
    }
    return Pattern(std::move(bytes));
}

bool Pattern::MatchesAt(std::span<const std::byte> data, std::size_t offset) const noexcept {
    if (offset > data.size() || data.size() - offset < bytes_.size()) {
        return false;
    }
    for (std::size_t i = 0; i < bytes_.size(); ++i) {
        if (!bytes_[i].wildcard && data[offset + i] != std::byte{bytes_[i].value}) {
            return false;
        }
    }
    return true;
}

std::optional<std::size_t> FindNext(std::span<const std::byte> haystack, const Pattern& pattern,
                                    std::size_t start) noexcept {
    const std::size_t size = pattern.Size();
    if (size > haystack.size()) {
        return std::nullopt;
    }
    const std::size_t lastStart = haystack.size() - size;
    const std::size_t anchor = pattern.AnchorIndex();
    const int anchorValue = pattern.Bytes()[anchor].value;

    std::size_t candidate = start;
    while (candidate <= lastStart) {
        // Jump to the next place the first concrete byte occurs, then verify the rest.
        const void* hit = std::memchr(haystack.data() + candidate + anchor, anchorValue, lastStart - candidate + 1);
        if (hit == nullptr) {
            return std::nullopt;
        }
        candidate = static_cast<std::size_t>(static_cast<const std::byte*>(hit) - haystack.data()) - anchor;
        if (pattern.MatchesAt(haystack, candidate)) {
            return candidate;
        }
        ++candidate;
    }
    return std::nullopt;
}

ScanResult FindUnique(std::span<const std::byte> haystack, const Pattern& pattern) noexcept {
    const auto first = FindNext(haystack, pattern, 0);
    if (!first) {
        return {ScanStatus::NotFound, 0};
    }
    if (FindNext(haystack, pattern, *first + 1)) {
        return {ScanStatus::Ambiguous, 0};
    }
    return {ScanStatus::Unique, *first};
}

std::vector<std::span<const std::byte>> ExecutableSections(const std::byte* imageBase) noexcept {
    std::vector<std::span<const std::byte>> sections;
    if (imageBase == nullptr || Read<std::uint16_t>(imageBase, 0) != kDosMagic) {
        return sections;
    }
    const auto ntOffset = static_cast<std::size_t>(Read<std::int32_t>(imageBase, kDosLfanewOffset));
    if (Read<std::uint32_t>(imageBase, ntOffset) != kNtSignature) {
        return sections;
    }
    const std::size_t fileHeader = ntOffset + 4;
    const auto sectionCount = Read<std::uint16_t>(imageBase, fileHeader + 2);
    const auto optionalHeaderSize = Read<std::uint16_t>(imageBase, fileHeader + 16);
    const std::size_t optionalHeader = fileHeader + kFileHeaderSize;
    if (Read<std::uint16_t>(imageBase, optionalHeader) != kOptionalMagicPe32Plus) {
        return sections;
    }
    const auto sizeOfImage = Read<std::uint32_t>(imageBase, optionalHeader + kSizeOfImageOffset);

    const std::size_t sectionTable = optionalHeader + optionalHeaderSize;
    for (std::uint16_t i = 0; i < sectionCount; ++i) {
        const std::size_t header = sectionTable + i * kSectionHeaderSize;
        const auto virtualSize = Read<std::uint32_t>(imageBase, header + 8);
        const auto virtualAddress = Read<std::uint32_t>(imageBase, header + 12);
        const auto characteristics = Read<std::uint32_t>(imageBase, header + 36);
        const bool inImage = virtualAddress <= sizeOfImage && virtualSize <= sizeOfImage - virtualAddress;
        if ((characteristics & kSectionMemExecute) != 0 && virtualSize > 0 && inImage) {
            sections.emplace_back(imageBase + virtualAddress, virtualSize);
        }
    }
    return sections;
}

ModuleScanResult FindUniqueInImage(const std::byte* imageBase, const Pattern& pattern) noexcept {
    ModuleScanResult result;
    for (const std::span<const std::byte> section : ExecutableSections(imageBase)) {
        const ScanResult found = FindUnique(section, pattern);
        if (found.status == ScanStatus::Ambiguous) {
            return {ScanStatus::Ambiguous, 0};
        }
        if (found.status == ScanStatus::Unique) {
            if (result.status == ScanStatus::Unique) {
                return {ScanStatus::Ambiguous, 0};
            }
            result = {ScanStatus::Unique, reinterpret_cast<std::uintptr_t>(section.data() + found.offset)};
        }
    }
    return result;
}

#ifdef _WIN32
ModuleScanResult FindUniqueInModule(const wchar_t* moduleName, const Pattern& pattern) noexcept {
    const HMODULE module = GetModuleHandleW(moduleName);
    if (module == nullptr) {
        return {};
    }
    return FindUniqueInImage(reinterpret_cast<const std::byte*>(module), pattern);
}
#endif

}  // namespace botcore::sigscan
