#include <windows.h>
#include <stdexcept>
#include "ErrorHandler.hpp"
#include "memory_map.hpp"
#include "aob_search.hpp"
#include "shared_memory.hpp"

extern "C" {

// MapFileToMemory: Opens a file and maps it to memory
// Returns: 0 = SUCCESS, non-zero = ErrorCode value
__declspec(dllexport) unsigned long MapFileToMemory(
    const wchar_t* filePath,
    HANDLE* outHandle,
    unsigned char** outPtr,
    size_t* outSize)
{
    if (!filePath || !outHandle || !outPtr || !outSize)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::INVALID_FILE);
    }

    try
    {
        MemoryMap* mm = new MemoryMap();
        mm->open(filePath);
        *outHandle = static_cast<HANDLE>(mm);
        *outPtr = const_cast<unsigned char*>(mm->data());
        *outSize = mm->size();
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::SUCCESS);
    }
    catch (const std::exception&)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::UNKNOWN_ERROR);
    }
    catch (...)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::UNKNOWN_ERROR);
    }
}

__declspec(dllexport) unsigned long ReleaseMemoryMap(HANDLE handle, unsigned char* ptr)
{
    (void)ptr;

    if (!handle)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::INVALID_FILE);
    }

    try
    {
        MemoryMap* mm = reinterpret_cast<MemoryMap*>(handle);
        delete mm;
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::SUCCESS);
    }
    catch (...)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::UNKNOWN_ERROR);
    }
}

// SearchAOBPattern: Search for array-of-bytes pattern with mask
__declspec(dllexport) long long SearchAOBPattern(
    const unsigned char* data,
    size_t dataSize,
    const unsigned char* pattern,
    const unsigned char* mask,
    size_t patternSize)
{
    if (!data || !pattern || !mask)
    {
        return -1;
    }

    try
    {
        return search_aob(data, dataSize, pattern, mask, patternSize);
    }
    catch (...)
    {
        return -1;
    }
}

// CreateSharedMemory: Create a named shared memory block
__declspec(dllexport) HANDLE CreateSharedMemory(const wchar_t* name, size_t size)
{
    if (!name || size == 0)
    {
        return NULL;
    }

    try
    {
        SharedMemory* shm = new SharedMemory(name, size);
        if (shm->create())
            return static_cast<HANDLE>(shm);
        delete shm;
        return NULL;
    }
    catch (...)
    {
        return NULL;
    }
}

// MapSharedMemory: Open existing shared memory and return pointer
__declspec(dllexport) unsigned char* MapSharedMemory(const wchar_t* name, size_t* outSize)
{
    if (!name || !outSize)
    {
        return NULL;
    }

    try
    {
        SharedMemory* shm = new SharedMemory(name, 0);
        if (shm->open())
        {
            *outSize = shm->size();
            return static_cast<unsigned char*>(shm->data());
        }
        delete shm;
        return NULL;
    }
    catch (...)
    {
        return NULL;
    }
}

// ReleaseSharedMemory: Release shared memory handle
__declspec(dllexport) unsigned long ReleaseSharedMemory(HANDLE handle)
{
    if (!handle)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::INVALID_FILE);
    }

    try
    {
        SharedMemory* shm = static_cast<SharedMemory*>(handle);
        delete shm;
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::SUCCESS);
    }
    catch (...)
    {
        return static_cast<unsigned long>(ErrorHandler::ErrorCode::UNKNOWN_ERROR);
    }
}

}
