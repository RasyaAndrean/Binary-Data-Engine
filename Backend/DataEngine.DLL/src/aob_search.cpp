// File: aob_search.cpp
// Description: Implementation of search_aob function with SSE4.2 optimization for 16-byte patterns.
// Dependencies: aob_search.hpp, <immintrin.h>, <cstring>
// Performance: O(n/m) average via BMH + SIMD bulk comparison; SSE4.2 for 16-byte patterns.
#include "aob_search.hpp"
#include <immintrin.h>
#include <cstring>

// SIMD-accelerated comparison of 16 bytes against pattern with mask support
static inline bool simd_compare_16(const uint8_t* data, const uint8_t* pattern, 
                                    const uint8_t* mask, size_t patternSize)
{
    if (patternSize > 16) return false;
    
    __m128i data_v = _mm_loadu_si128((__m128i*)data);
    __m128i pattern_v = _mm_loadu_si128((__m128i*)pattern);
    __m128i mask_v = _mm_loadu_si128((__m128i*)mask);
    
    // Compare: result[i] = (mask[i]==0) ? 0xFF : (data[i]==pattern[i] ? 0xFF : 0)
    __m128i cmp = _mm_cmpeq_epi8(data_v, pattern_v);
    __m128i mask_positive = _mm_cmpgt_epi8(mask_v, _mm_setzero_si128());
    __m128i result = _mm_or_si128(_mm_andnot_si128(mask_positive, _mm_set1_epi8(0xFF)), 
                                   _mm_and_si128(mask_positive, cmp));
    
    // Check all bytes match (all 0xFF for bytes we care about)
    __m128i all_ff = _mm_set1_epi8(0xFF);
    return _mm_testc_si128(result, all_ff) != 0;
}

int64_t search_aob(const uint8_t* data, size_t dataSize,
                   const uint8_t* pattern, const uint8_t* mask, size_t patternSize)
{
    if (patternSize == 0) return -1;

    size_t last = patternSize - 1;
    size_t shift[256];
    for (size_t i = 0; i < 256; ++i)
        shift[i] = patternSize;

    for (size_t i = 0; i < last; ++i)
        if (mask[i] != 0) // nonzero means must match
            shift[pattern[i]] = last - i;

    size_t idx = 0;
    while (idx + patternSize <= dataSize)
    {
        // Try SIMD for 16-byte patterns (common case)
        if (patternSize <= 16)
        {
            if (simd_compare_16(&data[idx], pattern, mask, patternSize))
                return static_cast<int64_t>(idx);
            idx += shift[data[idx + last]];
        }
        else
        {
            // Fall back to naive comparison for large patterns
            size_t j = last;
            while (true)
            {
                if (mask[j] != 0 && data[idx + j] != pattern[j])
                    break;
                if (j == 0)
                    return static_cast<int64_t>(idx);
                --j;
            }
            idx += shift[data[idx + last]];
        }
    }
    return -1;
}
