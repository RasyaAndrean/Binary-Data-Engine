// File: DataEngine.h
// Description: Public C API declarations for DataEngine DLL, used by C# frontend.
// Dependencies: <windows.h>, <cstddef>, <cstdint>
// Performance: thin wrappers; keep exported functions lightweight.
#pragma once

#include <windows.h>
#include <cstddef>
#include <cstdint>

extern "C" {
    // MapFileToMemory: Opens file and maps to memory
    // Returns: 0 (SUCCESS) or ErrorCode value (0x80000001+)
    __declspec(dllexport) DWORD MapFileToMemory(
        const wchar_t* filePath,
        HANDLE* outHandle,
        BYTE** outPtr,
        size_t* outSize);

    // ReleaseMemoryMap: Cleans up memory mapping
    // Returns: 0 (SUCCESS) or ErrorCode value
    __declspec(dllexport) DWORD ReleaseMemoryMap(HANDLE handle, BYTE* ptr);

    // SearchAOBPattern: Pattern search with wildcard masking
    // Returns: Offset of match (>=0) or -1 if not found
    __declspec(dllexport) INT64 SearchAOBPattern(
        const BYTE* data,
        size_t dataSize,
        const BYTE* pattern,
        const BYTE* mask,
        size_t patternSize);

    // CreateSharedMemory: Creates a shared memory region
    // Returns: HANDLE to shared memory (nullptr on error)
    __declspec(dllexport) HANDLE CreateSharedMemory(const wchar_t* name, size_t size);

    // MapSharedMemory: Maps an existing shared memory region
    // Returns: Pointer to shared memory data (nullptr on error)
    __declspec(dllexport) BYTE* MapSharedMemory(const wchar_t* name, size_t* outSize);

    // ReleaseSharedMemory: Releases shared memory mapping
    // Returns: 0 (SUCCESS) or ErrorCode value
    __declspec(dllexport) DWORD ReleaseSharedMemory(HANDLE handle);
}
