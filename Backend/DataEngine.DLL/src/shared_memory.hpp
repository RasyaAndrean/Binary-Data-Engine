#pragma once
#include <windows.h>
#include <cstdint>
#include <atomic>
#include <string>

struct SharedHeader
{
    std::atomic<uint32_t> flag;
};

class SharedMemory
{
public:
    SharedMemory(const wchar_t* name, size_t size = 0);
    ~SharedMemory();
    
    bool create();
    bool open();
    void close();
    void* data() const { return m_ptr; }
    size_t size() const { return m_size; }
    
private:
    std::wstring m_name;
    HANDLE m_map = NULL;
    void* m_ptr = nullptr;
    size_t m_size = 0;
};
