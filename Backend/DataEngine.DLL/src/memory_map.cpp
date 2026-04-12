#include "memory_map.hpp"
#include <windows.h>
#include <stdexcept>

MemoryMap::~MemoryMap()
{
    close();
}

void MemoryMap::open(const wchar_t* path)
{
    m_file = CreateFileW(path, GENERIC_READ, FILE_SHARE_READ, NULL, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, NULL);
    if (m_file == INVALID_HANDLE_VALUE)
        throw std::runtime_error("Failed to open file");
    
    LARGE_INTEGER fileSize;
    if (!GetFileSizeEx(m_file, &fileSize))
        throw std::runtime_error("GetFileSizeEx failed");
    
    m_size = static_cast<size_t>(fileSize.QuadPart);
    
    m_map = CreateFileMappingW(m_file, NULL, PAGE_READONLY, 0, 0, NULL);
    if (!m_map)
        throw std::runtime_error("CreateFileMappingW failed");
    
    m_ptr = static_cast<unsigned char*>(MapViewOfFile(m_map, FILE_MAP_READ, 0, 0, 0));
    if (!m_ptr)
        throw std::runtime_error("MapViewOfFile failed");
}

void MemoryMap::close()
{
    if (m_ptr)
    {
        UnmapViewOfFile(m_ptr);
        m_ptr = nullptr;
    }
    if (m_map)
    {
        CloseHandle(m_map);
        m_map = NULL;
    }
    if (m_file != INVALID_HANDLE_VALUE)
    {
        CloseHandle(m_file);
        m_file = INVALID_HANDLE_VALUE;
    }
}
