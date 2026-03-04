// File: PipeMessage.cs
// Description: Data transfer object for JSON IPC frames.
// Dependencies: System.Text.Json.Serialization
// Performance: Serialization cost is negligible compared to native work.
using System;
using System.Text.Json.Serialization;

namespace BinaryDataEngine.WPF.Models
{
    // DTO for IPC messages
    public class PipeMessage
    {
        [JsonPropertyName("cmd")]
        public string? Command { get; set; }
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("params")]
        public object? Params { get; set; }
    }
}