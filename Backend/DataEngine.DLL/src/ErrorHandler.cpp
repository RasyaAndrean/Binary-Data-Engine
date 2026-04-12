#include "ErrorHandler.hpp"
#include <windows.h>

static std::map<ErrorHandler::ErrorCode, std::string> g_errorMessages = {
    { ErrorHandler::ErrorCode::SUCCESS, "Operation completed successfully" },
    { ErrorHandler::ErrorCode::INVALID_FILE, "Invalid file path or handle" },
    { ErrorHandler::ErrorCode::FILE_NOT_FOUND, "File not found" },
    { ErrorHandler::ErrorCode::PERMISSION_DENIED, "Permission denied" },
    { ErrorHandler::ErrorCode::PATTERN_NOT_FOUND, "Pattern not found in data" },
    { ErrorHandler::ErrorCode::INVALID_PATTERN, "Invalid AOB pattern or mask" },
    { ErrorHandler::ErrorCode::PIPE_ERROR, "Named pipe communication error" },
    { ErrorHandler::ErrorCode::MEMORY_ERROR, "Memory allocation failed" },
    { ErrorHandler::ErrorCode::UNKNOWN_ERROR, "Unknown error occurred" }
};

ErrorHandler::ErrorCode ErrorHandler::GetLastErrorCode()
{
    return FromWindowsError(GetLastError());
}

std::string ErrorHandler::GetErrorMessage(ErrorCode code)
{
    auto it = g_errorMessages.find(code);
    return it != g_errorMessages.end() ? it->second : "Unknown error";
}

ErrorHandler::ErrorCode ErrorHandler::FromWindowsError(DWORD winError)
{
    switch (winError)
    {
        case ERROR_FILE_NOT_FOUND:
            return ErrorCode::FILE_NOT_FOUND;
        case ERROR_ACCESS_DENIED:
            return ErrorCode::PERMISSION_DENIED;
        case ERROR_NOT_ENOUGH_MEMORY:
            return ErrorCode::MEMORY_ERROR;
        case ERROR_PIPE_NOT_CONNECTED:
            return ErrorCode::PIPE_ERROR;
        default:
            return ErrorCode::UNKNOWN_ERROR;
    }
}

HRESULT ErrorHandler::ErrorCodeToHResult(ErrorCode code)
{
    return static_cast<HRESULT>(code);
}
