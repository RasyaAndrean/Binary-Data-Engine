// File: DataEngineException.cs
// Description: Custom exception hierarchy for DataEngine.dll error codes.
// Dependencies: System
using System;

namespace BinaryDataEngine.WPF.Exceptions
{
    /// <summary>
    /// Base exception for all DataEngine errors.
    /// </summary>
    public class DataEngineException : Exception
    {
        public long ErrorCode { get; }

        public DataEngineException(string message, long errorCode = 0)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }

    /// <summary>
    /// Thrown when file operations fail.
    /// </summary>
    public class DataEngineFileException : DataEngineException
    {
        public DataEngineFileException(string message, long errorCode = 0)
            : base(message, errorCode) { }
    }

    /// <summary>
    /// Thrown when pattern matching fails or pattern is invalid.
    /// </summary>
    public class DataEnginePatternException : DataEngineException
    {
        public DataEnginePatternException(string message, long errorCode = 0)
            : base(message, errorCode) { }
    }

    /// <summary>
    /// Thrown when pipe communication fails.
    /// </summary>
    public class DataEnginePipeException : DataEngineException
    {
        public DataEnginePipeException(string message, long errorCode = 0)
            : base(message, errorCode) { }
    }

    /// <summary>
    /// Static helper for mapping DLL error codes to exceptions.
    /// </summary>
    public static class ErrorMapper
    {
        public enum DllErrorCode : long
        {
            Success = 0x00000000,
            InvalidFile = 0x80000001,
            FileNotFound = 0x80000002,
            PermissionDenied = 0x80000003,
            PatternNotFound = 0x80000004,
            InvalidPattern = 0x80000005,
            PipeError = 0x80000006,
            MemoryError = 0x80000007,
            UnknownError = 0x80000009
        }

        /// <summary>
        /// Throws appropriate exception if errorCode indicates an error.
        /// </summary>
        public static void ThrowIfError(long errorCode)
        {
            if (errorCode == 0)
                return;  // Success, no exception

            switch ((DllErrorCode)errorCode)
            {
                case DllErrorCode.Success:
                    return;

                case DllErrorCode.InvalidFile:
                case DllErrorCode.FileNotFound:
                case DllErrorCode.PermissionDenied:
                    throw new DataEngineFileException(GetErrorMessage(errorCode), errorCode);

                case DllErrorCode.InvalidPattern:
                case DllErrorCode.PatternNotFound:
                    throw new DataEnginePatternException(GetErrorMessage(errorCode), errorCode);

                case DllErrorCode.PipeError:
                    throw new DataEnginePipeException(GetErrorMessage(errorCode), errorCode);

                case DllErrorCode.MemoryError:
                    throw new DataEngineException(GetErrorMessage(errorCode), errorCode);

                case DllErrorCode.UnknownError:
                default:
                    throw new DataEngineException(GetErrorMessage(errorCode), errorCode);
            }
        }

        /// <summary>
        /// Returns human-readable error message for error code.
        /// </summary>
        public static string GetErrorMessage(long errorCode)
        {
            return errorCode switch
            {
                0x80000001 => "Invalid file handle or operation",
                0x80000002 => "File not found",
                0x80000003 => "Permission denied: access not allowed",
                0x80000004 => "Pattern not found in data",
                0x80000005 => "Invalid pattern format",
                0x80000006 => "Pipe communication error",
                0x80000007 => "Memory allocation failed",
                0x80000009 => "Unknown error in DataEngine",
                _ => $"Unknown error code: 0x{errorCode:X8}"
            };
        }
    }
}
