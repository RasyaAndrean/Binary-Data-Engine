// File: test_error_handler.cpp
// Description: Unit tests for ErrorHandler error code mapping.
// Dependencies: gtest, ErrorHandler.hpp
#include <gtest/gtest.h>
#include "../DataEngine.DLL/includes/ErrorHandler.hpp"

TEST(ErrorHandler, SuccessCodeIsZero)
{
    auto ec = ErrorCode::SUCCESS;
    EXPECT_EQ(static_cast<int>(ec), 0);
}

TEST(ErrorHandler, InvalidFileCodeValue)
{
    auto ec = ErrorCode::INVALID_FILE;
    EXPECT_EQ(static_cast<int>(ec), 0x80000001);
}

TEST(ErrorHandler, GetErrorMessageForSuccess)
{
    auto msg = GetErrorMessage(ErrorCode::SUCCESS);
    EXPECT_FALSE(msg.empty());
    EXPECT_NE(msg.find("Success"), std::string::npos);
}

TEST(ErrorHandler, GetErrorMessageForInvalidFile)
{
    auto msg = GetErrorMessage(ErrorCode::INVALID_FILE);
    EXPECT_FALSE(msg.empty());
    EXPECT_NE(msg.find("Invalid"), std::string::npos);
}

TEST(ErrorHandler, GetErrorMessageForFileNotFound)
{
    auto msg = GetErrorMessage(ErrorCode::FILE_NOT_FOUND);
    EXPECT_FALSE(msg.empty());
}

TEST(ErrorHandler, FromWindowsErrorMapping)
{
    // ERROR_FILE_NOT_FOUND = 2
    auto ec = FromWindowsError(2);
    EXPECT_EQ(ec, ErrorCode::FILE_NOT_FOUND);
}

TEST(ErrorHandler, FromWindowsErrorMappingAccessDenied)
{
    // ERROR_ACCESS_DENIED = 5
    auto ec = FromWindowsError(5);
    EXPECT_EQ(ec, ErrorCode::PERMISSION_DENIED);
}

TEST(ErrorHandler, FromWindowsErrorMappingUnknown)
{
    // Unknown error code should map to UNKNOWN_ERROR
    auto ec = FromWindowsError(0xFFFFFFFF);
    EXPECT_EQ(ec, ErrorCode::UNKNOWN_ERROR);
}

TEST(ErrorHandler, ErrorCodeToHResult)
{
    auto hr = ErrorCodeToHResult(ErrorCode::INVALID_FILE);
    EXPECT_TRUE(FAILED(hr));  // Should be a failure HRESULT
}

TEST(ErrorHandler, ErrorCodeToHResultSuccess)
{
    auto hr = ErrorCodeToHResult(ErrorCode::SUCCESS);
    EXPECT_EQ(hr, S_OK);
}

TEST(ErrorHandler, AllErrorCodesHaveMessages)
{
    // Test that all known error codes have non-empty messages
    std::vector<ErrorCode> codes = {
        ErrorCode::SUCCESS,
        ErrorCode::INVALID_FILE,
        ErrorCode::FILE_NOT_FOUND,
        ErrorCode::PERMISSION_DENIED,
        ErrorCode::PATTERN_NOT_FOUND,
        ErrorCode::INVALID_PATTERN,
        ErrorCode::PIPE_ERROR,
        ErrorCode::MEMORY_ERROR,
        ErrorCode::UNKNOWN_ERROR
    };
    
    for (const auto& code : codes)
    {
        auto msg = GetErrorMessage(code);
        EXPECT_FALSE(msg.empty()) << "Message for error code " << static_cast<int>(code) << " is empty";
    }
}
