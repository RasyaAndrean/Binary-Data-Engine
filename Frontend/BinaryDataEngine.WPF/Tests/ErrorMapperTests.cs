// File: ErrorMapperTests.cs
// Description: Unit tests for C# error mapping and exception handling.
// Dependencies: xunit


using Xunit;
using System;
using BinaryDataEngine.WPF.Services;
using BinaryDataEngine.WPF.Exceptions;

namespace BinaryDataEngine.Tests
{
    public class ErrorMapperTests
    {
        [Fact]
        public void ThrowIfError_SuccessCode_DoesNotThrow()
        {
            // SUCCESS = 0
            Assert.Throws<DataEngineException>(() => 
            {
                try
                {
                    ErrorMapper.ThrowIfError(0);
                }
                catch (DataEngineException)
                {
                    throw;
                }
                catch
                {
                    // Swallow, test expects no throw
                }
            }) == null;  // Actually, no throw expected
        }

        [Fact]
        public void ThrowIfError_FileNotFound_ThrowsDataEngineFileException()
        {
            long FILE_NOT_FOUND = 0x80000002;
            var ex = Assert.Throws<DataEngineFileException>(() =>
                ErrorMapper.ThrowIfError(FILE_NOT_FOUND));

            Assert.NotNull(ex);
            Assert.Contains("not found", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void ThrowIfError_InvalidPattern_ThrowsDataEnginePatternException()
        {
            long INVALID_PATTERN = 0x80000005;
            var ex = Assert.Throws<DataEnginePatternException>(() =>
                ErrorMapper.ThrowIfError(INVALID_PATTERN));

            Assert.NotNull(ex);
        }

        [Fact]
        public void ThrowIfError_PipeError_ThrowsDataEnginePipeException()
        {
            long PIPE_ERROR = 0x80000006;
            var ex = Assert.Throws<DataEnginePipeException>(() =>
                ErrorMapper.ThrowIfError(PIPE_ERROR));

            Assert.NotNull(ex);
        }

        [Fact]
        public void ThrowIfError_InvalidFile_ThrowsDataEngineFileException()
        {
            long INVALID_FILE = 0x80000001;
            var ex = Assert.Throws<DataEngineFileException>(() =>
                ErrorMapper.ThrowIfError(INVALID_FILE));

            Assert.NotNull(ex);
        }

        [Fact]
        public void DataEngineException_HasErrorCode()
        {
            long errorCode = 0x80000002;
            var ex = new DataEngineFileException("Test message", errorCode);

            Assert.Equal(errorCode, ex.ErrorCode);
        }

        [Fact]
        public void DataEngineException_PreservesMessage()
        {
            string message = "Device not ready";
            var ex = new DataEngineException(message, 0x80000001);

            Assert.Contains(message, ex.Message);
        }

        [Fact]
        public void DataEngineFileException_IsDataEngineException()
        {
            var ex = new DataEngineFileException("File error", 0x80000002);
            Assert.IsAssignableFrom<DataEngineException>(ex);
        }

        [Fact]
        public void DataEnginePatternException_IsDataEngineException()
        {
            var ex = new DataEnginePatternException("Pattern error", 0x80000005);
            Assert.IsAssignableFrom<DataEngineException>(ex);
        }

        [Fact]
        public void DataEnginePipeException_IsDataEngineException()
        {
            var ex = new DataEnginePipeException("Pipe error", 0x80000006);
            Assert.IsAssignableFrom<DataEngineException>(ex);
        }

        [Fact]
        public void ThrowIfError_UnknownCode_ThrowsBaseException()
        {
            long UNKNOWN_ERROR = 0x80000009;
            var ex = Assert.Throws<DataEngineException>(() =>
                ErrorMapper.ThrowIfError(UNKNOWN_ERROR));

            Assert.NotNull(ex);
        }

        [Fact]
        public void GetErrorMessage_ValidCode_Returnsstring()
        {
            long FILE_NOT_FOUND = 0x80000002;
            string message = ErrorMapper.GetErrorMessage((int)FILE_NOT_FOUND);

            Assert.NotNull(message);
            Assert.NotEmpty(message);
        }

        [Fact]
        public void GetErrorMessage_InvalidCode_ReturnsUnknown()
        {
            long INVALID_CODE = 0xDEADBEEF;
            string message = ErrorMapper.GetErrorMessage((int)INVALID_CODE);

            Assert.NotNull(message);
            // Should indicate unknown error
            Assert.True(message.Contains("error", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void ThrowIfError_PermissionDenied_ThrowsCorrectException()
        {
            long PERMISSION_DENIED = 0x80000003;
            var ex = Assert.Throws<DataEngineFileException>(() =>
                ErrorMapper.ThrowIfError(PERMISSION_DENIED));

            Assert.NotNull(ex);
        }

        [Fact]
        public void ThrowIfError_MemoryError_ThrowsDataEngineException()
        {
            long MEMORY_ERROR = 0x80000007;
            var ex = Assert.Throws<DataEngineException>(() =>
                ErrorMapper.ThrowIfError(MEMORY_ERROR));

            Assert.NotNull(ex);
        }

        [Fact]
        public void ExceptionCatchByType_CanCatchSpecificException()
        {
            try
            {
                ErrorMapper.ThrowIfError(0x80000002);  // FILE_NOT_FOUND
                Assert.True(false, "Should have thrown");
            }
            catch (DataEngineFileException)
            {
                // Expected
                Assert.True(true);
            }
            catch (DataEngineException)
            {
                Assert.True(false, "Should be caught by more specific handler");
            }
        }

        [Fact]
        public void ExceptionCatchByBase_CanCatchAsBase()
        {
            try
            {
                ErrorMapper.ThrowIfError(0x80000002);  // FILE_NOT_FOUND
                Assert.True(false, "Should have thrown");
            }
            catch (DataEngineException ex)
            {
                // Expected
                Assert.NotNull(ex);
            }
        }
    }
}

