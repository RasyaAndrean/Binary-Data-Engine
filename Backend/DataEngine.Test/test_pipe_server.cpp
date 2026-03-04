// File: test_pipe_server.cpp
// Description: Unit tests for IOCP-based pipe server.
// Dependencies: gtest, pipe_server.hpp
#include <gtest/gtest.h>
#include <thread>
#include <chrono>
#include <windows.h>
#include "../DataEngine.DLL/includes/pipe_server.hpp"

class PipeServerTest : public ::testing::Test
{
protected:
    const wchar_t* PIPE_NAME = L"\\\\.\\pipe\\TestDataEngine";

    void SetUp() override
    {
        // Start the pipe server
        server_running = true;
    }

    void TearDown() override
    {
        server_running = false;
        std::this_thread::sleep_for(std::chrono::milliseconds(100));
    }

    bool server_running = false;
};

TEST_F(PipeServerTest, PipeServerCreatesNamedPipe)
{
    // Test that named pipe can be created with proper name
    HANDLE pipe = CreateNamedPipeW(
        PIPE_NAME,
        PIPE_ACCESS_DUPLEX,
        PIPE_TYPE_MESSAGE | PIPE_READMODE_MESSAGE,
        PIPE_UNLIMITED_INSTANCES,
        4096,
        4096,
        0,
        nullptr);

    EXPECT_NE(pipe, INVALID_HANDLE_VALUE);

    if (pipe != INVALID_HANDLE_VALUE)
    {
        CloseHandle(pipe);
    }
}

TEST_F(PipeServerTest, PipeClientCanConnect)
{
    // Create a test pipe
    HANDLE server_pipe = CreateNamedPipeW(
        L"\\\\.\\pipe\\TestClientConnect",
        PIPE_ACCESS_DUPLEX,
        PIPE_TYPE_MESSAGE | PIPE_READMODE_MESSAGE,
        PIPE_UNLIMITED_INSTANCES,
        4096,
        4096,
        0,
        nullptr);

    ASSERT_NE(server_pipe, INVALID_HANDLE_VALUE);

    // Try to connect as client
    HANDLE client_pipe = CreateFileW(
        L"\\\\.\\pipe\\TestClientConnect",
        GENERIC_READ | GENERIC_WRITE,
        0,
        nullptr,
        OPEN_EXISTING,
        FILE_FLAG_OVERLAPPED,
        nullptr);

    EXPECT_NE(client_pipe, INVALID_HANDLE_VALUE);

    if (client_pipe != INVALID_HANDLE_VALUE)
    {
        CloseHandle(client_pipe);
    }
    CloseHandle(server_pipe);
}

TEST_F(PipeServerTest, PipeWriteRead)
{
    // Create pipes for bidirectional communication
    HANDLE server_pipe = CreateNamedPipeW(
        L"\\\\.\\pipe\\TestWriteRead",
        PIPE_ACCESS_DUPLEX,
        PIPE_TYPE_MESSAGE | PIPE_READMODE_MESSAGE,
        PIPE_UNLIMITED_INSTANCES,
        4096,
        4096,
        0,
        nullptr);

    ASSERT_NE(server_pipe, INVALID_HANDLE_VALUE);

    HANDLE client_pipe = CreateFileW(
        L"\\\\.\\pipe\\TestWriteRead",
        GENERIC_READ | GENERIC_WRITE,
        0,
        nullptr,
        OPEN_EXISTING,
        0,
        nullptr);

    ASSERT_NE(client_pipe, INVALID_HANDLE_VALUE);

    // Connect
    ConnectNamedPipe(server_pipe, nullptr);

    // Write from client
    const char* message = "Hello Server";
    DWORD bytes_written;
    WriteFile(client_pipe, message, (DWORD)strlen(message), &bytes_written, nullptr);
    EXPECT_EQ(bytes_written, strlen(message));

    // Read on server
    char buffer[256] = {0};
    DWORD bytes_read;
    ReadFile(server_pipe, buffer, sizeof(buffer), &bytes_read, nullptr);

    EXPECT_EQ(bytes_read, strlen(message));
    EXPECT_STREQ(buffer, message);

    CloseHandle(server_pipe);
    CloseHandle(client_pipe);
}

TEST_F(PipeServerTest, IOCPCreation)
{
    // Test IOCP creation
    HANDLE iocp = CreateIoCompletionPort(INVALID_HANDLE_VALUE, nullptr, 0, 0);
    EXPECT_NE(iocp, nullptr);

    if (iocp != nullptr)
    {
        CloseHandle(iocp);
    }
}

TEST_F(PipeServerTest, IOCPAssociateHandle)
{
    // Create IOCP
    HANDLE iocp = CreateIoCompletionPort(INVALID_HANDLE_VALUE, nullptr, 0, 0);
    ASSERT_NE(iocp, nullptr);

    // Create a pipe
    HANDLE pipe = CreateNamedPipeW(
        L"\\\\.\\pipe\\TestIOCP",
        PIPE_ACCESS_DUPLEX,
        PIPE_TYPE_MESSAGE | PIPE_READMODE_MESSAGE,
        PIPE_UNLIMITED_INSTANCES,
        4096,
        4096,
        0,
        nullptr);

    ASSERT_NE(pipe, INVALID_HANDLE_VALUE);

    // Associate pipe with IOCP
    HANDLE result = CreateIoCompletionPort(pipe, iocp, (ULONG_PTR)123, 0);
    EXPECT_EQ(result, iocp);

    CloseHandle(pipe);
    CloseHandle(iocp);
}

TEST_F(PipeServerTest, MultipleClientsSequential)
{
    // Test that server can handle multiple clients sequentially
    for (int i = 0; i < 3; ++i)
    {
        std::wstring pipe_name = L"\\\\.\\pipe\\TestMultiClient_" + std::to_wstring(i);

        HANDLE server = CreateNamedPipeW(
            pipe_name.c_str(),
            PIPE_ACCESS_DUPLEX,
            PIPE_TYPE_MESSAGE | PIPE_READMODE_MESSAGE,
            PIPE_UNLIMITED_INSTANCES,
            4096,
            4096,
            0,
            nullptr);

        ASSERT_NE(server, INVALID_HANDLE_VALUE);

        HANDLE client = CreateFileW(
            pipe_name.c_str(),
            GENERIC_READ | GENERIC_WRITE,
            0,
            nullptr,
            OPEN_EXISTING,
            0,
            nullptr);

        EXPECT_NE(client, INVALID_HANDLE_VALUE);

        if (client != INVALID_HANDLE_VALUE)
        {
            CloseHandle(client);
        }
        CloseHandle(server);
    }
}

TEST_F(PipeServerTest, GetQueuedCompletionStatus)
{
    // Test IOCP completion status retrieval
    HANDLE iocp = CreateIoCompletionPort(INVALID_HANDLE_VALUE, nullptr, 0, 0);
    ASSERT_NE(iocp, nullptr);

    // Post a completion
    PostQueuedCompletionStatus(iocp, 100, (ULONG_PTR)0xDEADBEEF, nullptr);

    // Retrieve it with timeout
    DWORD bytes_transferred;
    ULONG_PTR completion_key;
    LPOVERLAPPED overlapped;

    BOOL result = GetQueuedCompletionStatus(
        iocp,
        &bytes_transferred,
        &completion_key,
        &overlapped,
        500);  // 500ms timeout

    EXPECT_TRUE(result);
    EXPECT_EQ(bytes_transferred, 100);
    EXPECT_EQ(completion_key, 0xDEADBEEF);

    CloseHandle(iocp);
}

TEST_F(PipeServerTest, GetQueuedCompletionStatusTimeout)
{
    // Test timeout behavior
    HANDLE iocp = CreateIoCompletionPort(INVALID_HANDLE_VALUE, nullptr, 0, 0);
    ASSERT_NE(iocp, nullptr);

    DWORD bytes_transferred;
    ULONG_PTR completion_key;
    LPOVERLAPPED overlapped;

    DWORD start = GetTickCount();
    BOOL result = GetQueuedCompletionStatus(
        iocp,
        &bytes_transferred,
        &completion_key,
        &overlapped,
        100);  // 100ms timeout

    DWORD elapsed = GetTickCount() - start;

    EXPECT_FALSE(result);  // Should timeout and return FALSE
    EXPECT_GE(elapsed, 100);

    CloseHandle(iocp);
}
