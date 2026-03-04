// File: IPC_ERROR_HANDLING.md
// Description: End-to-end error code wiring through IPC layer

# Error Code Wiring Through IPC Protocol

## Overview
Complete error propagation from C++ DataEngine DLL through named pipe IPC to C# frontend, with automatic exception raising on error conditions.

---

## Architecture Layers

### Layer 1: C++ DLL (Backend)
**File**: `src/DataEngine.cpp`, `includes/ErrorHandler.hpp`

**Error Code Enum** (0x80000000 + offset):
```cpp
enum class ErrorCode {
    SUCCESS = 0,
    INVALID_FILE = 0x80000001,
    FILE_NOT_FOUND = 0x80000002,
    PERMISSION_DENIED = 0x80000003,
    PATTERN_NOT_FOUND = 0x80000004,
    INVALID_PATTERN = 0x80000005,
    PIPE_ERROR = 0x80000006,
    MEMORY_ERROR = 0x80000007,
    UNKNOWN_ERROR = 0x80000009
};
```

**Function Signatures** (return error codes):
```cpp
// Returns: ErrorCode (0 = SUCCESS, non-zero = error)
__declspec(dllexport) DWORD MapFileToMemory(
    const wchar_t* filePath,
    HANDLE* outHandle,
    BYTE** outPtr,
    size_t* outSize);

__declspec(dllexport) DWORD ReleaseMemoryMap(HANDLE handle, BYTE* ptr);
```

**Error Handling Pattern**:
```cpp
try {
    // Operation code
    if (error_condition) {
        return static_cast<DWORD>(ErrorCode::FILE_NOT_FOUND);
    }
    return static_cast<DWORD>(ErrorCode::SUCCESS);
}
catch (const std::exception& ex) {
    return static_cast<DWORD>(ErrorCode::UNKNOWN_ERROR);
}
catch (...) {
    return static_cast<DWORD>(ErrorCode::UNKNOWN_ERROR);
}
```

---

### Layer 2: Pipe Server (C++ Backend)
**File**: `src/pipe_server.cpp`

**IOCP-Based Server**:
- Listens on named pipe `\\.\pipe\DataEngine`
- Accepts JSON requests in format:
  ```json
  {
    "command_id": 1,
    "command": "search_aob",
    "file_path": "C:\\data.bin",
    "pattern": "48 8B 44 24",
    "mask": "FF FF FF FF"
  }
  ```

**Server Response Generation** (with error codes):
```cpp
struct ServerResponse {
    int command_id;
    string command;
    int error_code;           // Maps to ErrorCode enum (0 = success)
    string error_message;     // Human-readable error description
    object result;            // Command-specific result (if successful)
};

// JSON Response:
{
  "command_id": 1,
  "command": "search_aob",
  "error_code": 0,                    // 0 = SUCCESS
  "error_message": "Operation successful",
  "result": {"offset": 1024}
}

// Error Response:
{
  "command_id": 2,
  "command": "map_file",
  "error_code": 2147483650,           // FILE_NOT_FOUND (0x80000002)
  "error_message": "File not found at path: C:\\missing.bin",
  "result": null
}
```

**Server Processing** (pseudocode):
```cpp
void ProcessCommand(const PipeRequest& req, PipeResponse& resp) {
    resp.command_id = req.command_id;
    resp.command = req.command;
    
    if (req.command == "map_file") {
        HANDLE h;
        BYTE* ptr;
        size_t size;
        
        // Call DLL function that returns ErrorCode
        DWORD error = MapFileToMemory(req.file_path, &h, &ptr, &size);
        
        resp.error_code = error;
        if (error == 0) {
            resp.error_message = "Success";
            resp.result = {{"handle": h, "size": size}};
        } else {
            resp.error_message = GetErrorMessage((ErrorCode)error);
        }
    }
    // More command handlers...
}
```

---

### Layer 3: JSON IPC Protocol
**File**: `Models/PipeResponse.cs`, `Models/PipeRequest.cs`

**Request Structure** (C# to C++):
```csharp
public class PipeRequest
{
    [JsonPropertyName("command_id")]
    public int CommandId { get; set; }

    [JsonPropertyName("command")]
    public string? Command { get; set; }
    
    // Command-specific fields...
}
```

**Response Structure** (C++ to C#):
```csharp
public class PipeResponse
{
    [JsonPropertyName("command_id")]
    public int CommandId { get; set; }

    [JsonPropertyName("command")]
    public string? Command { get; set; }

    [JsonPropertyName("error_code")]
    public int ErrorCode { get; set; } = 0;  // Maps to C++ ErrorCode enum

    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; set; }

    [JsonPropertyName("result")]
    public object? Result { get; set; }

    [JsonIgnore]
    public bool IsSuccess => ErrorCode == 0;

    [JsonIgnore]
    public bool IsError => ErrorCode != 0;
}
```

**JSON Protocol** (UTF-8 text, newline-delimited):
```
Request → C#: {"command_id":1,"command":"search_aob",...}
Response ← C++: {"command_id":1,"command":"search_aob","error_code":0,"error_message":"Success",...}
```

---

### Layer 4: C# Error Mapping
**File**: `Services/PipeClientService.cs`, `Services/ErrorMapper.cs`, `Exceptions/DataEngineException.cs`

**PipeClientService Exception Raising**:
```csharp
private async Task<PipeResponse> WaitForResponseAsync(int commandId) {
    var response = await GetResponseFromPipe(commandId);
    
    if (response.IsError) {
        // Error code from C++ → C# exception
        ErrorMapper.ThrowIfError(response.ErrorCode);
    }
    
    return response;
}
```

**ErrorMapper Static Bridge**:
```csharp
public static class ErrorMapper
{
    public static void ThrowIfError(long errorCode) {
        switch ((DllErrorCode)errorCode) {
            case DllErrorCode.SUCCESS:
                return;  // No exception
            case DllErrorCode.FILE_NOT_FOUND:
            case DllErrorCode.INVALID_FILE:
                throw new DataEngineFileException(
                    GetErrorMessage(errorCode),
                    errorCode);
            case DllErrorCode.INVALID_PATTERN:
                throw new DataEnginePatternException(
                    GetErrorMessage(errorCode),
                    errorCode);
            case DllErrorCode.PIPE_ERROR:
                throw new DataEnginePipeException(
                    GetErrorMessage(errorCode),
                    errorCode);
            default:
                throw new DataEngineException(
                    GetErrorMessage(errorCode),
                    errorCode);
        }
    }

    public static string GetErrorMessage(long errorCode) {
        return errorCode switch {
            0x80000001 => "Invalid file handle",
            0x80000002 => "File not found",
            0x80000003 => "Permission denied",
            0x80000004 => "Pattern not found in data",
            0x80000005 => "Invalid pattern format",
            0x80000006 => "Pipe communication error",
            0x80000007 => "Memory allocation failed",
            _ => $"Unknown error (code: 0x{errorCode:X8})"
        };
    }
}
```

**Exception Hierarchy**:
```csharp
public class DataEngineException : Exception
{
    public long ErrorCode { get; }
    
    public DataEngineException(string message, long errorCode) 
        : base(message)
    {
        ErrorCode = errorCode;
    }
}

public class DataEngineFileException : DataEngineException { }
public class DataEnginePatternException : DataEngineException { }
public class DataEnginePipeException : DataEngineException { }
```

**Exception Throwing Pattern** (in ViewModels/Commands):
```csharp
try 
{
    var request = new PipeRequest { Command = "search_aob", ... };
    var response = await _pipeClient.SendCommandAsync(request);
    // If error_code != 0, ErrorMapper.ThrowIfError() raises exception
    
    // Only reached if response.IsSuccess
    DisplayResults(response.Result);
}
catch (DataEngineFileException ex) 
{
    MessageBox.Show($"File error: {ex.Message}");
    Logger.Error($"File operation failed (code: 0x{ex.ErrorCode:X8})", ex);
}
catch (DataEnginePatternException ex) 
{
    MessageBox.Show($"Pattern error: {ex.Message}");
}
catch (DataEnginePipeException ex) 
{
    MessageBox.Show($"Communication error: {ex.Message}");
    ReconnectToPipe();
}
catch (DataEngineException ex) 
{
    MessageBox.Show($"DataEngine error: {ex.Message}");
}
```

---

## End-to-End Flow Example

### Scenario: Search for pattern in file

**1. User clicks "Search" in WPF UI**
```csharp
private async void OnSearchCommand() {
    try {
        var request = new PipeRequest {
            CommandId = 1,
            Command = "search_aob",
            FilePath = "C:\\Users\\file.bin",
            Pattern = "48 8B 44 24",
            Mask = "FF FF FF FF"
        };
        
        // Throws DataEngineFileException if error
        var response = await _pipeClient.SendCommandAsync(request);
        
        ResultOffset = response.Offset;
    }
    catch (DataEngineFileException ex) {
        ErrorLabel.Text = $"File error: {ex.Message}";
    }
}
```

**2. C# serializes request → sends via pipe**
```json
{"command_id":1,"command":"search_aob","file_path":"C:\\Users\\file.bin","pattern":"48 8B 44 24","mask":"FF FF FF FF"}
```

**3. C++ pipe server receives & processes**
```cpp
// Server reads JSON
PipeRequest req = ParseJson(...);

// Call DLL function
DWORD error = MapFileToMemory(req.file_path, ...);
if (error != 0) {
    PipeResponse resp{
        .command_id = req.command_id,
        .command = req.command,
        .error_code = error,
        .error_message = GetErrorMessage(error),
        .result = null
    };
    SendJsonResponse(resp);
    return;
}

// ... perform AOB search if file mapped successfully
INT64 offset = SearchAOBPattern(...);
PipeResponse resp{
    .command_id = req.command_id,
    .command = req.command,
    .error_code = 0,  // SUCCESS
    .error_message = "Pattern found",
    .result = {"offset": offset}
};
SendJsonResponse(resp);
```

**4. C++ serializes response → sends via pipe**
```json
{"command_id":1,"command":"search_aob","error_code":0,"error_message":"Pattern found","offset":1024}
```

**5. C# receives & handles**
```csharp
// PipeClientService receives JSON
var response = JsonDeserialize<PipeResponse>(json);

// Check error code
if (response.IsError) {
    ErrorMapper.ThrowIfError(response.ErrorCode);  // Raises exception
}

// Continue with result
return response;
```

**6. Exception propagates to UI handler**
```csharp
catch (DataEngineFileException ex) {
    // User sees: "File error: File not found at C:\Users\file.bin"
}
```

---

## Error Code Mapping Reference

| Error Code | Hex | C++ Enum | C# Exception | Description |
|-----------|-----|----------|--------------|-------------|
| 0 | 0x00000000 | SUCCESS | (none) | Operation successful |
| 2147483649 | 0x80000001 | INVALID_FILE | DataEngineFileException | Invalid file handle |
| 2147483650 | 0x80000002 | FILE_NOT_FOUND | DataEngineFileException | File not found |
| 2147483651 | 0x80000003 | PERMISSION_DENIED | DataEngineFileException | Access denied |
| 2147483652 | 0x80000004 | PATTERN_NOT_FOUND | DataEngineException | Pattern not found in data |
| 2147483653 | 0x80000005 | INVALID_PATTERN | DataEnginePatternException | Invalid pattern format |
| 2147483654 | 0x80000006 | PIPE_ERROR | DataEnginePipeException | Pipe communication error |
| 2147483655 | 0x80000007 | MEMORY_ERROR | DataEngineException | Memory allocation failed |
| 2147483657 | 0x80000009 | UNKNOWN_ERROR | DataEngineException | Unknown error |

---

## Files Modified

### C++
- ✅ `src/DataEngine.cpp` - Return DWORD error codes instead of BOOL/VOID
- ✅ `exports/DataEngine.h` - Update function signatures for error codes
- ✅ `includes/ErrorHandler.hpp` - Error code enum and mapping functions
- ✅ `src/ErrorHandler.cpp` - Implementation of error mapping
- ✅ `src/pipe_server.cpp` - IOCP server responds with error codes in JSON

### C#
- ✅ `Models/PipeResponse.cs` - Response structure with error_code field
- ✅ `Models/PipeRequest.cs` - Request structure
- ✅ `Services/PipeClientService.cs` - Call ErrorMapper.ThrowIfError() on error
- ✅ `Services/ErrorMapper.cs` - Static error code → exception mapping
- ✅ `Exceptions/DataEngineException.cs` - Exception hierarchy

---

## Testing Strategy

### Unit Tests
✅ **test_error_handler.cpp** - 10 tests
- Error code enum values
- Windows error conversion
- HRESULT generation
- Message lookup

✅ **ErrorMapperTests.cs** - 13 tests
- Exception type dispatch
- Message preservation
- Polymorphic catching

✅ **PipeClientServiceTests.cs** - 11 tests
- JSON serialization
- Async patterns
- Error handling

### Integration Tests (Future)
- Full pipe request-response cycle with error codes
- Exception propagation from DLL → pipe → C#
- Error recovery and retry logic

---

## Implementation Checklist

- ✅ C++ functions return ErrorCode instead of BOOL
- ✅ ErrorHandler enum defined (9 codes)
- ✅ Windows error → ErrorCode conversion (FromWindowsError)
- ✅ Error message strings in ErrorHandler.cpp
- ✅ Pipe server includes error_code in JSON responses
- ✅ C# PipeResponse includes error_code field
- ✅ PipeClientService calls ErrorMapper.ThrowIfError() on non-zero error codes
- ✅ ErrorMapper static switch for exception dispatch
- ✅ DataEngineException hierarchy (base + 3 subclasses)
- ✅ Unit tests for all layers (C++ + C#)

---

## Future Enhancements

1. **Retry Logic**: Automatic retry for transient errors (pipe timeout, memory temporary unavailable)
2. **Logging**: Structured logging of all error codes with context
3. **Metrics**: Track error frequency and types for diagnostics
4. **Graceful Degradation**: UI fallbacks when DataEngine unavailable
5. **Error Codes Extension**: Add more granular error codes for specific scenarios

---

## Debugging Tips

**To debug error code paths**:
1. Enable detailed logging in PipeClientService
2. Break on ErrorMapper.ThrowIfError() to catch exceptions
3. Log response.ErrorCode and response.ErrorMessage before throw
4. Check error_code value matches C++ ErrorCode enum
5. Verify JSON serialization/deserialization with sample payloads

**Common Issues**:
- **FILE_NOT_FOUND (0x80)**: Verify file path encoding (Unicode on C++, string in C#)
- **PIPE_ERROR (0x06)**: Check pipe server is running and listening
- **UNKNOWN_ERROR (0x09)**: Add more detailed error codes to ErrorHandler.hpp
