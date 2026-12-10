#pragma once

// Byte-pattern search over memory and over the code of a loaded module, for locating
// game functions by signature (for example the binding to Valve's aim routine).
//
// A pattern is written as space-separated hex bytes with `?` or `??` as a one-byte
// wildcard: "48 8B 05 ?? ?? ?? ?? 48 85 C0". A signature is useful only if it matches
// exactly one location, so the module scan reports whether the match was unique.

#include <cstddef>
#include <cstdint>
#include <optional>
#include <span>
#include <string_view>
#include <vector>

namespace botcore::sigscan {

struct PatternByte {
    std::uint8_t value = 0;
    bool wildcard = false;
};

class Pattern {
public:
    // Returns nullopt for malformed text or a pattern without any concrete byte.
    static std::optional<Pattern> Parse(std::string_view text);

    std::span<const PatternByte> Bytes() const noexcept { return bytes_; }
    std::size_t Size() const noexcept { return bytes_.size(); }

    // Index of the first concrete byte; scans search for it before verifying the rest.
    std::size_t AnchorIndex() const noexcept { return anchor_; }

    // True when the pattern fits in `data` at `offset` and every concrete byte is equal.
    bool MatchesAt(std::span<const std::byte> data, std::size_t offset) const noexcept;

private:
    explicit Pattern(std::vector<PatternByte> bytes);

    std::vector<PatternByte> bytes_;
    std::size_t anchor_ = 0;
};

// The offset of the first match at or after `start`.
std::optional<std::size_t> FindNext(std::span<const std::byte> haystack, const Pattern& pattern,
                                    std::size_t start = 0) noexcept;

enum class ScanStatus { Unique, NotFound, Ambiguous };

struct ScanResult {
    ScanStatus status = ScanStatus::NotFound;
    std::size_t offset = 0;  // valid when status is Unique
};

ScanResult FindUnique(std::span<const std::byte> haystack, const Pattern& pattern) noexcept;

// The executable sections of a PE image mapped at `imageBase` (a loaded module's base
// address). Returns an empty list when the headers are not a valid 64-bit PE image.
std::vector<std::span<const std::byte>> ExecutableSections(const std::byte* imageBase) noexcept;

struct ModuleScanResult {
    ScanStatus status = ScanStatus::NotFound;
    std::uintptr_t address = 0;  // valid when status is Unique
};

// Scans every executable section of the image at `imageBase`.
ModuleScanResult FindUniqueInImage(const std::byte* imageBase, const Pattern& pattern) noexcept;

#ifdef _WIN32
// Scans the code of a module already loaded in this process, such as "server.dll".
ModuleScanResult FindUniqueInModule(const wchar_t* moduleName, const Pattern& pattern) noexcept;
#endif

}  // namespace botcore::sigscan
