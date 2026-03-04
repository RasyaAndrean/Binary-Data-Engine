# Error Handling Guide

This guide explains how BinaryDataEngine handles errors across all layers of the application, from C++ backend to C# frontend.

## Table of Contents

- [Error Architecture](#error-architecture)
- [Error Codes](#error-codes)
- [Exception Types](#exception-types)
- [Error Propagation](#error-propagation)
- [User Experience](#user-experience)
- [Troubleshooting](#troubleshooting)

## Error Architecture

BinaryDataEngine implements a comprehensive error handling system that ensures:

- **Consistent error reporting** across all layers
- **User-friendly messages** in the UI
- **Detailed logging** for developers
- **Graceful degradation** when errors occur

### Error Flow

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   C++       │    │   IPC       │    │   C#       │
│   Backend   │───►│   Layer     │───►│   Frontend │
│             │    │             │    │            │
│ Error Code  │    │ JSON Error  │    │ Exception  │
│ (HRESULT)   │    │ Response    │    │ (Typed)    │
└─────────────┘    └─────────────┘    └─────────────┘
       │                │                │
       ▼                ▼                ▼
   Logged to        Sent over       Caught by
   debug output     named pipe      UI layer
```

## Error Codes

BinaryDataEngine defines 9 error codes that cover all common failure scenarios:

### Error Code Reference

| Code | Hex Value | Name | Category | Description |
|------|-----------|------|----------|-------------|
| 0 | 0x00000000 | SUCCESS | Success | Operation completed successfully |
| 1 | 0x80000001 | INVALID_FILE | File I/O | File path invalid or inaccessible |
| 2 | 0x80000002 | FILE_NOT_FOUND | File I/O | Specified file does not exist |
| 3 | 0x80000003 | ACCESS_DENIED | File I/O | Insufficient permissions to access file |
| 4 | 0x80000004 | OUT_OF_MEMORY | Resource | Memory allocation failed |
| 5 | 0x80000005 | INVALID_PATTERN | Input | Pattern or mask is invalid |
| 6 | 0x80000006 | PIPE_ERROR | IPC | Named pipe communication error |
| 7 | 0x80000007 | TIMEOUT | Timeout | Operation timed out |
| 8 | 0x80000008 | UNKNOWN_ERROR | Generic | Unexpected error occurred |

### Error Code Details

#### SUCCESS (0x00000000)
- **Meaning**: Operation completed without errors
- **Triggers**: Normal completion of any operation
- **User Action**: None required

#### INVALID_FILE (0x80000001)
- **Meaning**: File path is malformed or points to invalid location
- **Triggers**: Null paths, invalid characters, paths too long
- **Examples**: `C:\invalid\path\*.txt`, empty string, UNC paths with invalid syntax
- **User Action**: Check file path and ensure it exists

#### FILE_NOT_FOUND (0x80000002)
- **Meaning**: Specified file does not exist on disk
- **Triggers**: File deleted after selection, network path unavailable
- **Examples**: Opening a file that was moved or deleted
- **User Action**: Verify file exists and path is correct

#### ACCESS_DENIED (0x80000003)
- **Meaning**: Insufficient permissions to access the file
- **Triggers**: File locked by another process, insufficient user permissions
- **Examples**: Trying to open system files, files in protected directories
- **User Action**: Run as administrator or check file permissions

#### OUT_OF_MEMORY (0x80000004)
- **Meaning**: System ran out of memory during operation
- **Triggers**: Large file mapping, insufficient RAM
- **Examples**: Mapping files larger than available memory
- **User Action**: Close other applications, use smaller files, or add more RAM

#### INVALID_PATTERN (0x80000005)
- **Meaning**: Search pattern is malformed or invalid
- **Triggers**: Non-hex characters, odd number of digits, empty patterns
- **Examples**: `GG HH`, `123`, empty string
- **User Action**: Use valid hexadecimal bytes (0-9, A-F, a-f)

#### PIPE_ERROR (0x80000006)
- **Meaning**: Inter-process communication failed
- **Triggers**: Backend not running, pipe corruption, connection lost
- **Examples**: Backend DLL not found, pipe buffer overflow
- **User Action**: Restart application, check backend installation

#### TIMEOUT (0x80000007)
- **Meaning**: Operation took too long to complete
- **Triggers**: Very large files, complex searches, system overload
- **Examples**: Searching 1GB+ files, heavy system load
- **User Action**: Use smaller files, optimize patterns, reduce system load

#### UNKNOWN_ERROR (0x80000008)
- **Meaning**: Unexpected error occurred
- **Triggers**: Bugs, system failures, edge cases
- **Examples**: Null pointer dereferences, API failures
- **User Action**: Report bug with reproduction steps

## Exception Types

The C# frontend maps error codes to specific exception types:

### Exception Hierarchy

```csharp
System.Exception
├── DataEngineException (base class)
│   ├── FileAccessException
│   │   ├── FileNotFoundException
│   │   └── AccessDeniedException
│   ├── OutOfMemoryException
│   ├── PatternException
│   ├── PipeException
│   └── TimeoutException
```

### Exception Details

#### DataEngineException (Base)
```csharp
public class DataEngineException : Exception
{
    public int ErrorCode { get; }
    public string ErrorName { get; }

    public DataEngineException(int errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
        ErrorName = GetErrorName(errorCode);
    }
}
```

#### FileAccessException
- **Error Codes**: INVALID_FILE, FILE_NOT_FOUND, ACCESS_DENIED
- **Usage**: File operation failures
- **UI Display**: "File Access Error"

#### OutOfMemoryException
- **Error Codes**: OUT_OF_MEMORY
- **Usage**: Memory allocation failures
- **UI Display**: "Out of Memory"

#### PatternException
- **Error Codes**: INVALID_PATTERN
- **Usage**: Invalid search patterns
- **UI Display**: "Invalid Pattern"

#### PipeException
- **Error Codes**: PIPE_ERROR
- **Usage**: IPC communication failures
- **UI Display**: "Communication Error"

#### TimeoutException
- **Error Codes**: TIMEOUT
- **Usage**: Operation timeouts
- **UI Display**: "Operation Timed Out"

## Error Propagation

### C++ Backend Error Generation

```cpp
// ErrorHandler.hpp
class ErrorHandler {
public:
    enum class ErrorCode {
        SUCCESS = 0x00000000,
        INVALID_FILE = 0x80000001,
        FILE_NOT_FOUND = 0x80000002,
        // ... other codes
    };

    static ErrorCode GetLastError();
    static void SetLastError(ErrorCode code);
    static std::string GetErrorMessage(ErrorCode code);
};
```

### IPC Error Transmission

```json
// Error response format
{
  "id": "req-123",
  "status": "ERROR",
  "error": {
    "code": 1,
    "message": "File path is invalid or inaccessible",
    "details": {
      "path": "C:\\invalid\\path\\file.bin",
      "operation": "MapFileToMemory"
    }
  }
}
```

### C# Error Handling

```csharp
// ErrorMapper.cs
public static class ErrorMapper
{
    public static Exception CreateExceptionFromError(JObject error)
    {
        int code = error["code"].Value<int>();
        string message = error["message"].Value<string>();

        return code switch
        {
            0x80000001 or 0x80000002 or 0x80000003 => new FileAccessException(code, message),
            0x80000004 => new OutOfMemoryException(message),
            0x80000005 => new PatternException(message),
            0x80000006 => new PipeException(message),
            0x80000007 => new TimeoutException(message),
            _ => new DataEngineException(code, message)
        };
    }
}
```

## User Experience

### Error Display in UI

#### Status Bar Messages

- **Success**: Green text, "Ready" or "Operation completed"
- **Warning**: Yellow text, "Operation slow" or "Large file detected"
- **Error**: Red text, specific error message

#### Dialog Boxes

For critical errors, modal dialogs appear with:

- **Error Title**: Descriptive title (e.g., "File Access Error")
- **Error Message**: User-friendly explanation
- **Action Buttons**: "Retry", "Cancel", "Help"

#### Inline Validation

- **Pattern Input**: Real-time validation with red highlighting
- **File Selection**: Immediate feedback for invalid paths
- **Search Progress**: Cancel button during long operations

### Error Recovery

#### Automatic Recovery

- **Pipe Disconnection**: Automatic reconnection attempts
- **Memory Pressure**: Garbage collection and cleanup
- **File Locking**: Retry with exponential backoff

#### User-Initiated Recovery

- **Retry Button**: Retry failed operations
- **Alternative Paths**: Suggest alternative approaches
- **Settings Adjustment**: Modify timeouts or limits

## Troubleshooting

### Common Error Scenarios

#### "File not found" During Search

**Symptoms**: Search fails immediately with FILE_NOT_FOUND
**Causes**:
- File moved or deleted after opening
- Network path became unavailable
- Case sensitivity issues (rare on Windows)

**Solutions**:
1. Reopen the file
2. Check network connectivity
3. Verify file permissions

#### "Out of memory" with Large Files

**Symptoms**: Application crashes or shows error dialog
**Causes**:
- File larger than available RAM
- Memory fragmentation
- Other applications consuming memory

**Solutions**:
1. Close unnecessary applications
2. Use smaller file segments
3. Add more RAM to system
4. Use 64-bit addressing (future feature)

#### "Invalid pattern" Errors

**Symptoms**: Search input turns red, operation fails
**Causes**:
- Non-hexadecimal characters
- Odd number of digits
- Empty or whitespace-only input

**Solutions**:
1. Use only 0-9, A-F, a-f characters
2. Ensure even number of characters (2 per byte)
3. Remove spaces and special characters

#### "Communication error" on Startup

**Symptoms**: Application starts but operations fail
**Causes**:
- Backend DLL not found in PATH
- Corrupted installation
- Antivirus blocking pipe communication

**Solutions**:
1. Reinstall application
2. Add to antivirus exclusions
3. Check Windows Firewall settings

### Diagnostic Tools

#### Debug Logging

Enable debug logging to see detailed error information:

```csharp
// In application settings
Settings.EnableDebugLogging = true;
```

#### Error Logs

Check these locations for error logs:

- **Application Data**: `%APPDATA%\BinaryDataEngine\logs\`
- **Installation Directory**: `logs\` subfolder
- **Windows Event Viewer**: Application logs

#### Performance Counters

Monitor system resources during errors:

- **Memory Usage**: Task Manager → Performance tab
- **Disk I/O**: Resource Monitor → Disk tab
- **Network**: If using network files

### Getting Help

#### Self-Help Resources

1. **Check Documentation**: Search for your error code
2. **GitHub Issues**: Search existing bug reports
3. **Community Forums**: Ask other users

#### Reporting Bugs

When reporting errors, include:

- **Error Code**: Exact HRESULT value
- **Steps to Reproduce**: Detailed sequence
- **Environment**: OS version, .NET version, file sizes
- **Logs**: Debug logs if available

```markdown
## Bug Report: FILE_NOT_FOUND Error

**Error Code**: 0x80000002
**Steps**:
1. Open application
2. Click "Open File"
3. Select "C:\test\data.bin"
4. Click "Open"

**Expected**: File opens successfully
**Actual**: "File not found" error

**Environment**:
- Windows 11 Pro 22H2
- .NET 8.0.100
- File exists and is readable
```

## Best Practices

### Error Prevention

#### Input Validation

```csharp
// Validate file path before operations
public bool IsValidFilePath(string path)
{
    return !string.IsNullOrEmpty(path) &&
           Path.IsPathRooted(path) &&
           path.Length <= MAX_PATH_LENGTH;
}
```

#### Resource Management

```csharp
// Use using statements for proper cleanup
using (var fileStream = File.OpenRead(filePath))
{
    // File operations
} // Automatic disposal
```

#### Timeout Handling

```csharp
// Set reasonable timeouts
var result = await operation.WithTimeout(TimeSpan.FromSeconds(30));
```

### Error Handling Patterns

#### Try-Catch with Specific Exceptions

```csharp
try
{
    await fileService.OpenFileAsync(filePath);
}
catch (FileNotFoundException ex)
{
    await ShowErrorDialogAsync("File not found. Please check the path.");
}
catch (AccessDeniedException ex)
{
    await ShowErrorDialogAsync("Access denied. Try running as administrator.");
}
catch (DataEngineException ex)
{
    await ShowErrorDialogAsync($"Operation failed: {ex.Message}");
}
```

#### Async Error Handling

```csharp
public async Task<Result<T>> SafeExecuteAsync<T>(Func<Task<T>> operation)
{
    try
    {
        var result = await operation();
        return Result.Success(result);
    }
    catch (Exception ex)
    {
        LogError(ex);
        return Result.Failure<T>(ex);
    }
}
```

### Testing Error Conditions

#### Unit Test Error Scenarios

```csharp
[Fact]
public async Task SearchPatternAsync_InvalidPattern_ThrowsPatternException()
{
    // Arrange
    var service = new PipeClientService();
    var invalidPattern = new byte[] { 0xGG }; // Invalid hex

    // Act & Assert
    await Assert.ThrowsAsync<PatternException>(() =>
        service.SearchPatternAsync(invalidPattern));
}
```

#### Integration Test Error Recovery

```csharp
[Fact]
public async Task PipeReconnection_AfterFailure_Succeeds()
{
    // Arrange: Simulate pipe failure
    var service = new PipeClientService();

    // Act: Force disconnection then reconnect
    await service.DisconnectAsync();
    await service.ConnectAsync();

    // Assert: Operations work again
    var result = await service.GetStatusAsync();
    Assert.Equal("OK", result.Status);
}
```

This comprehensive error handling system ensures BinaryDataEngine provides clear feedback and graceful failure recovery, making it reliable for production use.