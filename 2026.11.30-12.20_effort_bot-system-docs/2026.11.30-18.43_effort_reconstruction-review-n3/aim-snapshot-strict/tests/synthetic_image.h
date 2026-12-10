#pragma once

// A 64-bit PE image laid out as the Windows loader maps it, with one code section and one
// data section, for scanner and binding tests.

#include <cstddef>
#include <cstdint>
#include <cstring>
#include <initializer_list>
#include <span>
#include <vector>

class SyntheticImage {
public:
    static constexpr std::size_t kCodeRva = 0x1000;

    explicit SyntheticImage(std::size_t sectionSize = 0x200)
        : sectionSize_(sectionSize), dataRva_(kCodeRva + Align(sectionSize)), bytes_(dataRva_ + Align(sectionSize)) {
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
        Write<std::uint32_t>(optionalHeader + 56, static_cast<std::uint32_t>(bytes_.size()));

        WriteSection(sectionTable, ".text", kCodeRva, 0x60000020);       // code | execute | read
        WriteSection(sectionTable + 40, ".data", dataRva_, 0xC0000040);  // initialized data | read | write
    }

    std::size_t SectionSize() const { return sectionSize_; }
    std::size_t DataRva() const { return dataRva_; }

    void Place(std::size_t rva, std::initializer_list<int> values) {
        std::size_t at = rva;
        for (int v : values) bytes_[at++] = static_cast<std::byte>(v);
    }

    void Place(std::size_t rva, std::span<const std::byte> values) {
        std::memcpy(bytes_.data() + rva, values.data(), values.size());
    }

    const std::byte* Base() const { return bytes_.data(); }

private:
    static std::size_t Align(std::size_t size) { return (size + 0xFFF) & ~std::size_t{0xFFF}; }

    template <class T>
    void Write(std::size_t offset, T value) {
        std::memcpy(bytes_.data() + offset, &value, sizeof(T));
    }

    void WriteSection(std::size_t header, const char* name, std::size_t rva, std::uint32_t characteristics) {
        std::memcpy(bytes_.data() + header, name, std::strlen(name));
        Write<std::uint32_t>(header + 8, static_cast<std::uint32_t>(sectionSize_));
        Write<std::uint32_t>(header + 12, static_cast<std::uint32_t>(rva));
        Write<std::uint32_t>(header + 36, characteristics);
    }

    std::size_t sectionSize_;
    std::size_t dataRva_;
    std::vector<std::byte> bytes_;
};
