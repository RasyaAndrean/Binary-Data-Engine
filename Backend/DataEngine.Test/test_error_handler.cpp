#include <gtest/gtest.h>
#include "../DataEngine.DLL/src/ErrorHandler.hpp"

using ErrorCode = ErrorHandler::ErrorCode;

TEST(ErrorHandlerTest, SuccessCodeIsZero)
{
    auto ec = ErrorCode::SUCCESS;
    EXPECT_EQ(static_cast<unsigned long>(ec), 0UL);
}

TEST(ErrorHandlerTest, InvalidFileCodeValue)
{
    auto ec = ErrorCode::INVALID_FILE;
    EXPECT_EQ(static_cast<unsigned long>(ec), 0x80000001UL);
}

TEST(ErrorHandlerTest, GetErrorMessageForSuccess)
{
    auto msg = ErrorHandler::GetErrorMessage(ErrorCode::SUCCESS);
    EXPECT_FALSE(msg.empty());
}

TEST(ErrorHandlerTest, GetErrorMessageForInvalidFile)
{
    auto msg = ErrorHandler::GetErrorMessage(ErrorCode::INVALID_FILE);
    EXPECT_FALSE(msg.empty());
    EXPECT_NE(msg.find("Invalid"), std::string::npos);
}

TEST(ErrorHandlerTest, GetErrorMessageForFileNotFound)
{
    auto msg = ErrorHandler::GetErrorMessage(ErrorCode::FILE_NOT_FOUND);
    EXPECT_FALSE(msg.empty());
}

TEST(ErrorHandlerTest, FromWindowsErrorFileNotFound)
{
    auto ec = ErrorHandler::FromWindowsError(ERROR_FILE_NOT_FOUND);
    EXPECT_EQ(ec, ErrorCode::FILE_NOT_FOUND);
}

TEST(ErrorHandlerTest, FromWindowsErrorAccessDenied)
{
    auto ec = ErrorHandler::FromWindowsError(ERROR_ACCESS_DENIED);
    EXPECT_EQ(ec, ErrorCode::PERMISSION_DENIED);
}

TEST(ErrorHandlerTest, FromWindowsErrorUnknown)
{
    auto ec = ErrorHandler::FromWindowsError(0xFFFFFFFF);
    EXPECT_EQ(ec, ErrorCode::UNKNOWN_ERROR);
}

TEST(ErrorHandlerTest, ErrorCodeToHResultFailure)
{
    auto hr = ErrorHandler::ErrorCodeToHResult(ErrorCode::INVALID_FILE);
    EXPECT_TRUE(FAILED(hr));
}

TEST(ErrorHandlerTest, ErrorCodeToHResultSuccess)
{
    auto hr = ErrorHandler::ErrorCodeToHResult(ErrorCode::SUCCESS);
    EXPECT_EQ(hr, S_OK);
}

TEST(ErrorHandlerTest, AllErrorCodesHaveMessages)
{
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
        auto msg = ErrorHandler::GetErrorMessage(code);
        EXPECT_FALSE(msg.empty()) << "Message for error code " << static_cast<unsigned long>(code) << " is empty";
    }
}
