# Testing Guide

## Overview

BinaryDataEngine uses two test frameworks:

- **C# (xUnit)** &mdash; 48 tests across 4 test classes
- **C++ (Google Test)** &mdash; tests across 5 test files

## Test Structure

```
Frontend/BinaryDataEngine.WPF/Tests/
├── ErrorMapperTests.cs           # 17 tests  Error code mapping, exception types
├── HexEditorViewModelTests.cs    # 15 tests  Hex rendering, selection, performance
├── FileSystemServiceTests.cs     #  8 tests  Drive enumeration, directory population
└── PipeClientServiceTests.cs     #  8 tests  Pipe connection, command dispatch

Backend/DataEngine.Test/
├── test_aob_search.cpp           # Pattern matching, wildcards
├── test_error_handler.cpp        # Error code mapping
├── test_memory_map.cpp           # File mapping operations
├── test_memory_mapping.cpp       # Large file handling
└── test_pipe_server.cpp          # Named pipe server
```

## Running Tests

### C# Tests

```bash
# Run all tests
dotnet test Frontend/BinaryDataEngine.WPF.Tests/BinaryDataEngine.WPF.Tests.csproj

# With verbose output
dotnet test Frontend/BinaryDataEngine.WPF.Tests/BinaryDataEngine.WPF.Tests.csproj --verbosity normal

# With coverage
dotnet test Frontend/BinaryDataEngine.WPF.Tests/BinaryDataEngine.WPF.Tests.csproj --collect:"XPlat Code Coverage"
```

### C++ Tests

```bash
cd Backend/DataEngine.Test
cmake -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build --config Release
cd build
ctest --output-on-failure -C Release
```

## Test Categories

### ErrorMapperTests

Tests the mapping between numeric error codes (`0x80000001`&ndash;`0x80000009`) and the C# exception hierarchy (`DataEngineFileException`, `DataEnginePatternException`, `DataEnginePipeException`). Verifies that `ThrowIfError(0)` does not throw and that each error code produces the correct exception type and message.

### HexEditorViewModelTests

Tests `LoadFileData`, hex rendering with 16 bytes per line, line number generation, offset jumping, range selection, and `PropertyChanged` events. Includes a performance test asserting that a 1 MB render completes in under 1 second.

### FileSystemServiceTests

Tests `EnumerateDrivesAsync` against the real system drives and `PopulateDirectoryAsync` with temp directories. Covers subdirectory creation, empty directories, non-existent paths, files mixed with directories, nested structures, and access-denied scenarios.

### PipeClientServiceTests

Tests the pipe client lifecycle: construction, `ConnectAsync` failure without a server, `SendCommandAsync` throwing `InvalidOperationException` before connection, `Dispose` idempotency, and `IDisposable` implementation.

### C++ Tests

- **test_aob_search** &mdash; Boyer-Moore-Horspool pattern search with exact matches and wildcard masks
- **test_error_handler** &mdash; Error code definitions and Win32 error mapping
- **test_memory_map / test_memory_mapping** &mdash; File mapping, RAII cleanup, large file handling
- **test_pipe_server** &mdash; Named pipe creation and IOCP operations

## Writing New Tests

Follow the existing patterns:

1. Place C# tests in `Frontend/BinaryDataEngine.WPF/Tests/`.
2. Use `[Fact]` for simple assertions, `[Theory]` for parameterized tests.
3. Use `IAsyncLifetime` for tests requiring setup/teardown.
4. Name tests `MethodName_Scenario_ExpectedResult`.

## Continuous Integration

Tests run automatically on every push and pull request via GitHub Actions (`.github/workflows/ci.yml`). Both Debug and Release configurations are tested.
