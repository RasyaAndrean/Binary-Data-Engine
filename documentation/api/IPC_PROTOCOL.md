# IPC Protocol Documentation

This document describes the Inter-Process Communication (IPC) protocol used between the BinaryDataEngine C# frontend and C++ backend.

## Overview

BinaryDataEngine uses named pipes for IPC with JSON-RPC 2.0 style messaging. The protocol is designed for:

- **Reliability**: Structured request/response with error handling
- **Performance**: Minimal overhead with binary data transfer where needed
- **Type Safety**: Strongly typed messages with validation
- **Async Support**: Non-blocking operations with correlation IDs

## Architecture

```
┌─────────────────┐                 ┌─────────────────┐
│   C# Frontend   │◄───────────────►│  C++ Backend    │
│                 │   Named Pipe    │   IOCP Server   │
│ PipeClientService│                 │                 │
│                 │◄───────────────►│                 │
└─────────────────┘                 └─────────────────┘
       JSON Messages       │       JSON Messages
                           │
                    ┌─────────────────┐
                    │   Message       │
                    │   Framing       │
                    └─────────────────┘
```

## Message Format

### Request Message

```json
{
  "id": "unique-request-id",
  "cmd": "COMMAND_NAME",
  "params": {
    "param1": "value1",
    "param2": 42
  }
}
```

### Response Message

```json
{
  "id": "matching-request-id",
  "status": "OK",
  "result": {
    "data": "result data"
  }
}
```

### Error Response

```json
{
  "id": "matching-request-id",
  "status": "ERROR",
  "error": {
    "code": 1,
    "message": "Error description"
  }
}
```

## Message Fields

### Common Fields

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `id` | string | Yes | Unique request identifier for correlation |
| `cmd` | string | Yes (request) | Command name |
| `status` | string | Yes (response) | "OK" or "ERROR" |
| `params` | object | No | Command parameters |
| `result` | object | No | Command result data |
| `error` | object | No | Error information |

### ID Generation

Request IDs should be unique within a session. Recommended format:

```
"req-{timestamp}-{sequence}"
```

Example: `"req-1640995200000-001"`

## Commands

### MAP_FILE

Maps a file to memory for analysis.

**Request:**
```json
{
  "id": "req-001",
  "cmd": "MAP_FILE",
  "params": {
    "path": "C:\\data\\file.bin"
  }
}
```

**Parameters:**
- `path` (string): Absolute path to file to map

**Success Response:**
```json
{
  "id": "req-001",
  "status": "OK",
  "result": {
    "size": 1048576,
    "handle": "file_handle_123"
  }
}
```

**Error Codes:** `INVALID_FILE`, `FILE_NOT_FOUND`, `ACCESS_DENIED`, `OUT_OF_MEMORY`

### UNMAP_FILE

Unmaps a previously mapped file.

**Request:**
```json
{
  "id": "req-002",
  "cmd": "UNMAP_FILE",
  "params": {
    "handle": "file_handle_123"
  }
}
```

**Parameters:**
- `handle` (string): File handle from MAP_FILE response

**Success Response:**
```json
{
  "id": "req-002",
  "status": "OK",
  "result": {}
}
```

### SEARCH_AOB

Searches for an Array-of-Bytes pattern in the mapped file.

**Request:**
```json
{
  "id": "req-003",
  "cmd": "SEARCH_AOB",
  "params": {
    "pattern": [72, 139, 0, 0, 0, 0],
    "mask": [255, 255, 0, 0, 0, 0],
    "start_offset": 0,
    "max_results": 100
  }
}
```

**Parameters:**
- `pattern` (array): Array of byte values (0-255)
- `mask` (array, optional): Mask array, 0 = wildcard, non-zero = must match. Must be same length as pattern
- `start_offset` (number, optional): Offset to start search from (default: 0)
- `max_results` (number, optional): Maximum number of results to return (default: 1)

**Success Response:**
```json
{
  "id": "req-003",
  "status": "OK",
  "result": {
    "matches": [
      {
        "offset": 139264,
        "length": 6
      }
    ],
    "elapsed_us": 847,
    "searched_bytes": 1048576
  }
}
```

**Error Codes:** `INVALID_PATTERN`, `NO_FILE_MAPPED`, `OUT_OF_MEMORY`

### CREATE_SHARED_MEMORY

Creates a shared memory block.

**Request:**
```json
{
  "id": "req-004",
  "cmd": "CREATE_SHARED_MEMORY",
  "params": {
    "name": "buffer_001",
    "size": 4096
  }
}
```

**Parameters:**
- `name` (string): Unique name for shared memory block
- `size` (number): Size in bytes

**Success Response:**
```json
{
  "id": "req-004",
  "status": "OK",
  "result": {
    "handle": "shm_handle_456"
  }
}
```

**Error Codes:** `OUT_OF_MEMORY`, `INVALID_NAME`

### WRITE_SHARED_MEMORY

Writes data to shared memory.

**Request:**
```json
{
  "id": "req-005",
  "cmd": "WRITE_SHARED_MEMORY",
  "params": {
    "handle": "shm_handle_456",
    "offset": 0,
    "data": [1, 2, 3, 4, 5]
  }
}
```

**Parameters:**
- `handle` (string): Shared memory handle
- `offset` (number): Offset to write at
- `data` (array): Byte array to write

**Success Response:**
```json
{
  "id": "req-005",
  "status": "OK",
  "result": {
    "bytes_written": 5
  }
}
```

### READ_SHARED_MEMORY

Reads data from shared memory.

**Request:**
```json
{
  "id": "req-006",
  "cmd": "READ_SHARED_MEMORY",
  "params": {
    "handle": "shm_handle_456",
    "offset": 0,
    "length": 5
  }
}
```

**Parameters:**
- `handle` (string): Shared memory handle
- `offset` (number): Offset to read from
- `length` (number): Number of bytes to read

**Success Response:**
```json
{
  "id": "req-006",
  "status": "OK",
  "result": {
    "data": [1, 2, 3, 4, 5]
  }
}
```

### GET_STATUS

Gets current backend status and statistics.

**Request:**
```json
{
  "id": "req-007",
  "cmd": "GET_STATUS"
}
```

**Success Response:**
```json
{
  "id": "req-007",
  "status": "OK",
  "result": {
    "version": "1.0.0",
    "uptime_seconds": 3600,
    "active_connections": 1,
    "memory_mapped_files": 1,
    "shared_memory_blocks": 2,
    "total_memory_usage": 5242880
  }
}
```

## Error Codes

All commands can return the following error codes:

| Code | Name | Description |
|------|------|-------------|
| 0x00000000 | SUCCESS | Operation completed successfully |
| 0x80000001 | INVALID_FILE | File path is invalid or inaccessible |
| 0x80000002 | FILE_NOT_FOUND | Specified file does not exist |
| 0x80000003 | ACCESS_DENIED | Insufficient permissions |
| 0x80000004 | OUT_OF_MEMORY | Memory allocation failed |
| 0x80000005 | INVALID_PATTERN | Pattern or mask is invalid |
| 0x80000006 | PIPE_ERROR | IPC communication error |
| 0x80000007 | TIMEOUT | Operation timed out |
| 0x80000008 | UNKNOWN_ERROR | Unexpected error |

## Message Framing

### Transport Layer

Messages are sent over named pipes with the following framing:

```
┌─────────────┬─────────────┬─────────────────┐
│  Length     │  Type       │  JSON Payload   │
│  (4 bytes)  │  (1 byte)   │  (variable)     │
└─────────────┴─────────────┴─────────────────┘
```

- **Length**: 32-bit little-endian integer indicating payload size
- **Type**: 0x01 for request, 0x02 for response
- **JSON Payload**: UTF-8 encoded JSON message

### Pipe Configuration

- **Pipe Name**: `\\.\pipe\DataEnginePipe`
- **Max Instances**: `PIPE_UNLIMITED_INSTANCES`
- **Buffer Size**: 4096 bytes (configurable)
- **Timeout**: 30 seconds (configurable)

## Implementation Details

### C# Client Implementation

```csharp
public class PipeClientService
{
    private readonly NamedPipeClientStream _pipe;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<JObject>> _pendingRequests;

    public async Task<JObject> SendCommandAsync(string command, JObject parameters)
    {
        var requestId = GenerateRequestId();
        var request = new JObject
        {
            ["id"] = requestId,
            ["cmd"] = command,
            ["params"] = parameters
        };

        var tcs = new TaskCompletionSource<JObject>();
        _pendingRequests[requestId] = tcs;

        await SendMessageAsync(request);
        return await tcs.Task;
    }

    private async Task ListenForResponsesAsync()
    {
        while (_pipe.IsConnected)
        {
            var response = await ReceiveMessageAsync();
            var requestId = response["id"].ToString();

            if (_pendingRequests.TryRemove(requestId, out var tcs))
            {
                if (response["status"].ToString() == "OK")
                {
                    tcs.SetResult((JObject)response["result"]);
                }
                else
                {
                    var error = (JObject)response["error"];
                    var exception = CreateExceptionFromError(error);
                    tcs.SetException(exception);
                }
            }
        }
    }
}
```

### C++ Server Implementation

```cpp
class PipeServer
{
public:
    void Start()
    {
        m_running = true;
        for (size_t i = 0; i < std::thread::hardware_concurrency(); ++i)
        {
            m_threads.emplace_back([this]() { WorkerThread(); });
        }
    }

    void Stop()
    {
        m_running = false;
        for (auto& thread : m_threads)
        {
            if (thread.joinable()) thread.join();
        }
    }

private:
    void WorkerThread()
    {
        while (m_running)
        {
            auto clientPipe = AcceptClientConnection();
            if (!clientPipe) continue;

            // Associate with IOCP
            CreateIoCompletionPort(clientPipe.get(), m_iocp.get(), 0, 0);

            // Start async read
            StartRead(clientPipe.get());
        }
    }

    void HandleRequest(HANDLE pipe, const std::string& jsonRequest)
    {
        try
        {
            auto request = nlohmann::json::parse(jsonRequest);
            auto command = request["cmd"].get<std::string>();

            auto result = ProcessCommand(command, request["params"]);

            nlohmann::json response = {
                {"id", request["id"]},
                {"status", "OK"},
                {"result", result}
            };

            SendResponse(pipe, response.dump());
        }
        catch (const std::exception& e)
        {
            nlohmann::json errorResponse = {
                {"id", request["id"]},
                {"status", "ERROR"},
                {"error", {
                    {"code", GetErrorCode(e)},
                    {"message", e.what()}
                }}
            };

            SendResponse(pipe, errorResponse.dump());
        }
    }
};
```

## Performance Considerations

### Message Size Limits

- Maximum JSON payload: 4096 bytes
- Large data transfers use shared memory
- Binary data encoded as base64 when necessary

### Connection Pooling

- **Persistent connections** reduce setup overhead
- **Connection reuse** for multiple operations
- **Automatic reconnection** on failures

### Latency Optimization

- **Minimal JSON parsing overhead**
- **Direct pipe communication**
- **Async I/O prevents blocking**

## Security Considerations

### Input Validation

- All JSON inputs validated against schema
- File paths checked for validity
- Buffer sizes limited to prevent overflow

### Access Control

- File access respects Windows permissions
- Shared memory names validated
- Commands authenticated by connection

### Error Handling

- Sensitive information not exposed in errors
- Error messages sanitized
- Stack traces not transmitted

## Testing

### Unit Tests

```csharp
[Fact]
public async Task SendCommandAsync_ValidRequest_ReturnsResponse()
{
    var service = new PipeClientService();
    var parameters = new JObject { ["path"] = "test.bin" };

    var result = await service.SendCommandAsync("MAP_FILE", parameters);

    Assert.NotNull(result);
    Assert.True(result.ContainsKey("size"));
}
```

### Integration Tests

```csharp
[Fact]
public async Task FullWorkflow_MapAndSearch_Succeeds()
{
    using var client = new PipeClientService();
    await client.ConnectAsync();

    // Map file
    var mapResult = await client.SendCommandAsync("MAP_FILE",
        new JObject { ["path"] = TestFilePath });

    // Search pattern
    var searchResult = await client.SendCommandAsync("SEARCH_AOB",
        new JObject {
            ["pattern"] = new JArray { 0x48, 0x8B },
            ["mask"] = new JArray { 0xFF, 0xFF }
        });

    Assert.Equal("OK", searchResult["status"]);
}
```

## Troubleshooting

### Common Issues

1. **Pipe Connection Failed**
   - Ensure backend is running
   - Check pipe name matches
   - Verify firewall settings

2. **Invalid JSON**
   - Validate message format
   - Check for proper escaping
   - Ensure UTF-8 encoding

3. **Timeout Errors**
   - Increase timeout values
   - Check for blocking operations
   - Monitor system resources

### Debug Logging

Enable debug logging to trace IPC messages:

```csharp
// C# client
_pipeClient.EnableDebugLogging = true;

// C++ server
#define DEBUG_LOGGING
```

## Future Extensions

### Protocol Versioning

```json
{
  "jsonrpc": "2.0",
  "id": "req-001",
  "method": "map_file",
  "params": {
    "path": "file.bin"
  }
}
```

### Binary Payloads

Support for binary data in messages:

```
┌─────────────┬─────────────┬─────────────────┬─────────────────┐
│  JSON Len   │  Binary Len │  JSON Payload   │  Binary Payload │
│  (4 bytes)  │  (4 bytes)  │  (variable)     │  (variable)     │
└─────────────┴─────────────┴─────────────────┴─────────────────┘
```

### Compression

Optional compression for large payloads using LZ4 or similar.

See [API Reference](API.md) for complete command documentation and [Error Handling](../../guides/ERROR_HANDLING.md) for detailed error management.