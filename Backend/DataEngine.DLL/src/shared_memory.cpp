#include "shared_memory.hpp"
#include <windows.h>
#include <cstring>

SharedMemory::SharedMemory(const wchar_t* name, size_t size)
    : m_name(name), m_size(size)
{
}

SharedMemory::~SharedMemory()
{
    close();
}

bool SharedMemory::create()
{
    if (m_size == 0)
        return false;
    
    m_map = CreateFileMappingW(INVALID_HANDLE_VALUE, NULL, PAGE_READWRITE, 0, (DWORD)m_size, m_name.c_str());
    if (!m_map)
        return false;
    
    m_ptr = MapViewOfFile(m_map, FILE_MAP_ALL_ACCESS, 0, 0, m_size);
    return m_ptr != nullptr;
}

bool SharedMemory::open()
{
    m_map = OpenFileMappingW(FILE_MAP_ALL_ACCESS, FALSE, m_name.c_str());
    if (!m_map)
        return false;
    
    m_ptr = MapViewOfFile(m_map, FILE_MAP_ALL_ACCESS, 0, 0, 0);
    return m_ptr != nullptr;
}

void SharedMemory::close()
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
}
