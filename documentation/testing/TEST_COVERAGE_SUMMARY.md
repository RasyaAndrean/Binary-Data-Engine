# Test Coverage Summary

## C# Frontend Tests (48 tests)

| Test Class | Tests | Component |
|---|---|---|
| `ErrorMapperTests` | 17 | Error code to exception mapping |
| `HexEditorViewModelTests` | 15 | Hex rendering, selection, performance |
| `FileSystemServiceTests` | 8 | Drive/directory enumeration |
| `PipeClientServiceTests` | 8 | Pipe connection lifecycle |

### ErrorMapperTests (17 tests)

- `ThrowIfError` with success code (no throw)
- `ThrowIfError` for each error code: InvalidFile, FileNotFound, PermissionDenied, InvalidPattern, PipeError, MemoryError, UnknownError
- Exception type assertions: `DataEngineFileException`, `DataEnginePatternException`, `DataEnginePipeException`
- `GetErrorMessage` for valid and invalid codes
- Exception hierarchy (`IsAssignableFrom<DataEngineException>`)
- Error code preservation on exception objects
- Specific vs. base exception catch ordering

### HexEditorViewModelTests (15 tests)

- `LoadFileData` sets `RawData` and triggers `HexDump` rendering
- Line number generation with `0x` offset format
- 16 bytes per line layout
- Offset jumping via `JumpToOffsetCommand`
- Range selection via `SelectRangeCommand` (normal and reversed)
- Edge cases: empty data, single byte, all zeros, all 0xFF, alternating pattern
- `PropertyChanged` events on selection and data load
- Performance: 1 MB render under 1 second

### FileSystemServiceTests (8 tests)

- `EnumerateDrivesAsync` returns drives matching `DriveInfo.GetDrives()`
- `PopulateDirectoryAsync` with subdirectories, files, empty dirs, non-existent paths
- Nested directory hierarchy creation
- Access-denied path handling

### PipeClientServiceTests (8 tests)

- Constructor with valid and empty pipe names
- `ConnectAsync` returns `false` without a running server
- `SendCommandAsync` throws `InvalidOperationException` before connection
- `Dispose` is idempotent
- `IDisposable` interface implementation

## C++ Backend Tests (5 test files)

| Test File | Component |
|---|---|
| `test_aob_search.cpp` | Boyer-Moore-Horspool pattern search |
| `test_error_handler.cpp` | Error code definitions and Win32 mapping |
| `test_memory_map.cpp` | Memory-mapped file operations |
| `test_memory_mapping.cpp` | Large file handling |
| `test_pipe_server.cpp` | IOCP named pipe server |
