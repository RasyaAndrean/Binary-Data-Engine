// File: PipeResponse.cs
// Description: Response message structure for pipe IPC with error codes.
// Dependencies: System.Text.Json
using System;
using System.Text.Json.Serialization;

namespace BinaryDataEngine.WPF.Models
{
    /// <summary>
    /// Response from DataEngine DLL through named pipe.
    /// Includes error codes for proper error handling on C# side.
    /// </summary>
    public class PipeResponse
    {
        [JsonPropertyName("command_id")]
        public int CommandId { get; set; }

        [JsonPropertyName("command")]
        public string? Command { get; set; }

        [JsonPropertyName("error_code")]
        public int ErrorCode { get; set; } = 0;  // 0 = SUCCESS, non-zero = error

        [JsonPropertyName("error_message")]
        public string? ErrorMessage { get; set; }

        [JsonPropertyName("result")]
        public object? Result { get; set; }

        [JsonPropertyName("offset")]
        public long Offset { get; set; } = -1;

        [JsonPropertyName("size")]
        public long Size { get; set; } = 0;

        /// <summary>
        /// Indicates whether the response represents a successful operation.
        /// </summary>
        [JsonIgnore]
        public bool IsSuccess => ErrorCode == 0;

        /// <summary>
        /// Indicates whether the response represents an error.
        /// </summary>
        [JsonIgnore]
        public bool IsError => ErrorCode != 0;
    }

    /// <summary>
    /// Request message to DataEngine DLL through named pipe.
    /// </summary>
    public class PipeRequest
    {
        [JsonPropertyName("command_id")]
        public int CommandId { get; set; }

        [JsonPropertyName("command")]
        public string? Command { get; set; }

        [JsonPropertyName("file_path")]
        public string? FilePath { get; set; }

        [JsonPropertyName("pattern")]
        public string? Pattern { get; set; }

        [JsonPropertyName("mask")]
        public string? Mask { get; set; }

        [JsonPropertyName("offset")]
        public long Offset { get; set; } = 0;

        [JsonPropertyName("size")]
        public long Size { get; set; } = 0;

        [JsonPropertyName("shared_memory_name")]
        public string? SharedMemoryName { get; set; }
    }
}
