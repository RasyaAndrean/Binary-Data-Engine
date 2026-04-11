# Error Handling Guide

This guide explains how BinaryDataEngine handles errors across all layers &mdash; from the C++ backend through IPC to the C# frontend.

## Error Flow

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   C++       │    │   IPC       │    │   C#        │
│   Backend   │───>│   Layer     │───>│   Frontend  │
│             │    │             │    │             │
│ Error Code  │    │ JSON Error  │    │ Exception   │
│ (DWORD)     │    │ Response    │    │ (Typed)     │
└─────────────┘    └─────────────┘    └─────────────┘
```

1. The C++ backend returns a numeric error code.
2. The pipe server wraps it in a JSON response with `error_code` and `error_message`.
3. The C# frontend's `ErrorMapper` converts the code into a typed exception.

## Error Codes

| Hex | Name | C# Exception | Description |
|-----|------|-------------|-------------|
| `0x00000000` | Success | &mdash; | Operation completed successfully |
| `0x80000001` | InvalidFile | `DataEngineFileException` | Invalid file handle or operation |
| `0x80000002` | FileNotFound | `DataEngineFileException` | File not found |
| `0x80000003` | PermissionDenied | `DataEngineFileException` | Permission denied |
| `0x80000004` | PatternNotFound | `DataEnginePatternException` | Pattern not found in data |
| `0x80000005` | InvalidPattern | `DataEnginePatternException` | Invalid pattern format |
| `0x80000006` | PipeError | `DataEnginePipeException` | Pipe communication error |
| `0x80000007` | MemoryError | `DataEngineException` | Memory allocation failed |
| `0x80000009` | UnknownError | `DataEngineException` | Unknown error |

## Exception Hierarchy

```
System.Exception
└── DataEngineException              (base, ErrorCode property)
    ├── DataEngineFileException      (file I/O errors: 0x80000001-0x80000003)
    ├── DataEnginePatternException   (search errors: 0x80000004-0x80000005)
    └── DataEnginePipeException      (IPC errors: 0x80000006)
```

All exceptions carry the original numeric `ErrorCode` so callers can inspect the exact failure.

## ErrorMapper

The static `ErrorMapper` class in `Exceptions/DataEngineException.cs` provides two methods:

```csharp
// Throws the appropriate exception if errorCode != 0
ErrorMapper.ThrowIfError(long errorCode);

// Returns a human-readable message for the code
string msg = ErrorMapper.GetErrorMessage(long errorCode);
```

## Handling Errors in Code

### Backend (C++)

Functions return `DWORD` error codes. Zero means success.

```cpp
DWORD result = MapFileToMemory(path, &handle, &ptr, &size);
if (result != 0) {
    // result is one of the error codes above
}
```

### Frontend (C#)

Use `SendCommandAsync` which automatically checks for errors:

```csharp
try
{
    var response = await _pipeService.SendCommandAsync(request);
    // response.IsSuccess is true here
}
catch (DataEngineFileException ex)
{
    // File-related error
}
catch (DataEnginePatternException ex)
{
    // Search-related error
}
catch (DataEnginePipeException ex)
{
    // Communication error
}
```

## Troubleshooting

| Symptom | Likely Cause | Fix |
|---------|-------------|-----|
| "Pipe communication error" | Backend not running | Ensure DataEngine.dll is in the application directory |
| "File not found" | Path changed or file deleted | Verify the file still exists at the given path |
| "Permission denied" | File locked or protected | Close other programs using the file, or run as administrator |
| "Invalid pattern format" | Non-hex characters in search | Use hex bytes only (e.g., `48 8B 44`) |
| "Memory allocation failed" | Insufficient RAM | Close other applications or use a smaller file |
