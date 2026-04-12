#pragma once
#include <windows.h>
#include <cstddef>
#include <stdexcept>

class MemoryMap
{
public:
    MemoryMap() = default;
    ~MemoryMap();
    
    void open(const wchar_t* path);
    void close();
    const unsigned char* data() const { return m_ptr; }
    size_t size() const { return m_size; }
    
private:
    HANDLE m_file = INVALID_HANDLE_VALUE;
    HANDLE m_map = NULL;
    unsigned char* m_ptr = nullptr;
    size_t m_size = 0;
};
