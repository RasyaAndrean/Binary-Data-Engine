#pragma once

#include <windows.h>
#include <vector>
#include <memory>
#include <thread>
#include <string>

class PipeServer
{
public:
    PipeServer(const wchar_t* name);
    ~PipeServer();
    bool start();
    void stop();
private:
    HANDLE m_iocp = NULL;
    std::wstring m_name;
    std::vector<std::jthread> m_threads;
    bool m_running = false;
    bool m_connected = false;
};
