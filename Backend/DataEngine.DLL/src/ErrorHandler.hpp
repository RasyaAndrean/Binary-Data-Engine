#pragma once
#include <windows.h>
#include <string>
#include <map>

class ErrorHandler
{
public:
    enum class ErrorCode : unsigned long
    {
        SUCCESS         = 0x00000000,
        INVALID_FILE    = 0x80000001,
        FILE_NOT_FOUND  = 0x80000002,
        PERMISSION_DENIED = 0x80000003,
        PATTERN_NOT_FOUND = 0x80000004,
        INVALID_PATTERN = 0x80000005,
        PIPE_ERROR      = 0x80000006,
        MEMORY_ERROR    = 0x80000007,
        UNKNOWN_ERROR   = 0x80000009
    };

    static ErrorCode GetLastErrorCode();
    static std::string GetErrorMessage(ErrorCode code);
    static ErrorCode FromWindowsError(DWORD winError);
    static HRESULT ErrorCodeToHResult(ErrorCode code);
};
