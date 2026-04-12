// File: aob_search.hpp
// Description: Declaration of AOB search algorithm with wildcard support.
// Dependencies: <cstddef>, <cstdint>
// Performance: target O(n/m) average; can be extended with SIMD.
#pragma once
// aob_search.hpp: boyer-moore-horspool with wildcard and SSE4.2 optimization
#include <cstddef>
#include <cstdint>

// mask byte == 0 indicates wildcard, any other value requires exact match
int64_t search_aob(const uint8_t* data, size_t dataSize,
                   const uint8_t* pattern, const uint8_t* mask, size_t patternSize);
