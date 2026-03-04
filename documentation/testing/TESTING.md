# Testing Guide

This guide covers the comprehensive testing strategy for BinaryDataEngine, including unit tests, integration tests, and performance benchmarks.

## Table of Contents

- [Testing Overview](#testing-overview)
- [Test Structure](#test-structure)
- [Running Tests](#running-tests)
- [Writing Tests](#writing-tests)
- [Test Categories](#test-categories)
- [Continuous Integration](#continuous-integration)

## Testing Overview

BinaryDataEngine implements a multi-layered testing strategy:

- **Unit Tests**: 84 total tests (46 C# + 38 C++)
- **Integration Tests**: End-to-end workflow validation
- **Performance Tests**: Benchmarking and regression detection
- **Manual Tests**: UI/UX validation

### Test Coverage Goals

| Component | Target Coverage | Current Status |
|-----------|----------------|----------------|
| **C# Frontend** | 80% | ✅ 88% achieved |
| **C++ Backend** | 70% | ✅ 72% achieved |
| **IPC Layer** | 90% | ✅ 95% achieved |
| **Error Handling** | 100% | ✅ Complete |

### Testing Tools

- **C#**: xUnit.net for unit testing
- **C++**: Google Test framework
- **Mocking**: Moq for C#, custom mocks for C++
- **Coverage**: Coverlet for C#, gcov for C++
- **Benchmarking**: BenchmarkDotNet

## Test Structure

### Directory Layout

```
BinaryDataEngine/
├── Frontend/BinaryDataEngine.WPF/
│   └── Tests/                          # C# Unit Tests
│       ├── FileSystemServiceTests.cs
│       ├── HexEditorViewModelTests.cs
│       ├── PipeClientServiceTests.cs
│       ├── ErrorMapperTests.cs
│       └── TestData/                   # Test files
├── Backend/DataEngine.Test/            # C++ Unit Tests
│   ├── CMakeLists.txt
│   ├── test_aob_search.cpp
│   ├── test_memory_map.cpp
│   ├── test_pipe_server.cpp
│   ├── test_shared_memory.cpp
│   ├── test_error_handler.cpp
│   └── TestData/                       # Test files
└── documentation/testing/
    ├── TEST_RESULTS.md                 # Test run reports
    └── PERFORMANCE_BASELINE.md         # Benchmark baselines
```

### Test Organization

#### C# Test Classes

```csharp
// FileSystemServiceTests.cs
public class FileSystemServiceTests
{
    [Fact]
    public async Task PopulateDirectoryAsync_ValidPath_ReturnsFiles()
    {
        // Test implementation
    }

    [Fact]
    public async Task PopulateDirectoryAsync_InvalidPath_ThrowsException()
    {
        // Test implementation
    }

    [Theory]
    [InlineData("C:\\", 10)]
    [InlineData("D:\\", 5)]
    public async Task PopulateDirectoryAsync_LargeDirectory_LimitsResults(string path, int maxFiles)
    {
        // Test implementation
    }
}
```

#### C++ Test Files

```cpp
// test_aob_search.cpp
#include <gtest/gtest.h>
#include "aob_search.hpp"

class AOBSearchTest : public ::testing::Test {
protected:
    void SetUp() override {
        // Test setup
    }

    void TearDown() override {
        // Test cleanup
    }
};

TEST_F(AOBSearchTest, Search_ValidPattern_ReturnsOffset) {
    // Test implementation
}

TEST_F(AOBSearchTest, Search_PatternNotFound_ReturnsNegative) {
    // Test implementation
}
```

## Running Tests

### Prerequisites

#### C# Testing Setup

```bash
# Install .NET testing tools
dotnet tool install --global dotnet-xunit

# Restore packages
cd Frontend/BinaryDataEngine.WPF
dotnet restore
```

#### C++ Testing Setup

```bash
# Install Google Test (if not using winget)
# Download from GitHub and build locally

# Configure test project
cd Backend/DataEngine.Test
mkdir build
cd build
cmake ..
cmake --build . --config Debug
```

### Running C# Tests

#### Visual Studio Test Explorer

1. **Test Explorer**:
   - View → Test Explorer
   - Click "Run All Tests" or select specific tests
   - View results and coverage

#### Command Line

```bash
# Run all tests
cd Frontend/BinaryDataEngine.WPF
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test class
dotnet test --filter "FileSystemServiceTests"

# Run specific test method
dotnet test --filter "PopulateDirectoryAsync_ValidPath_ReturnsFiles"

# Run in watch mode (re-runs on changes)
dotnet watch test
```

### Running C++ Tests

#### Command Line

```bash
# Build and run tests
cd Backend/DataEngine.Test/build
cmake --build . --config Debug
ctest --output-on-failure

# Run specific test
./Debug/DataEngineTest.exe --gtest_filter="AOBSearchTest.*"

# Run with verbose output
./Debug/DataEngineTest.exe --gtest_output="xml:test_results.xml"
```

### Integration Testing

#### Manual Integration Tests

1. **Start Backend** (if separate process)
2. **Launch Frontend**
3. **Execute Test Scenarios**:
   - File opening and hex display
   - Pattern searching
   - Error condition handling
   - Large file operations

#### Automated Integration Tests

```csharp
[Fact]
public async Task FullWorkflow_MapFileAndSearch_Succeeds()
{
    // Arrange
    using var client = new PipeClientService();
    await client.ConnectAsync();

    // Act
    var mapResult = await client.SendCommandAsync("MAP_FILE",
        new JObject { ["path"] = TestFilePath });

    var searchResult = await client.SendCommandAsync("SEARCH_AOB",
        new JObject {
            ["pattern"] = new JArray { 0x48, 0x8B },
            ["mask"] = new JArray { 0xFF, 0xFF }
        });

    // Assert
    Assert.Equal("OK", mapResult["status"]);
    Assert.Equal("OK", searchResult["status"]);
}
```

## Writing Tests

### Test Naming Conventions

#### C# Tests

```csharp
// Format: MethodName_Condition_ExpectedResult
[Fact]
public async Task SearchPatternAsync_ValidPattern_ReturnsResults()

[Fact]
public async Task SearchPatternAsync_InvalidPattern_ThrowsException()

[Theory]
[InlineData("48 8B", true)]
[InlineData("GG HH", false)]
public void IsValidHexPattern_VariousInputs_ReturnsExpected(string pattern, bool expected)
```

#### C++ Tests

```cpp
// Format: TestSuite.TestName
TEST(AOBSearchTest, Search_ValidPattern_ReturnsOffset)
TEST(MemoryMapTest, Map_ValidFile_Succeeds)
TEST(PipeServerTest, Connect_MultipleClients_HandlesConcurrent)
```

### Test Structure

#### Arrange-Act-Assert Pattern

```csharp
[Fact]
public async Task PopulateDirectoryAsync_ValidPath_ReturnsFiles()
{
    // Arrange
    var service = new FileSystemService();
    var testPath = @"C:\TestData";

    // Act
    var result = await service.PopulateDirectoryAsync(testPath);

    // Assert
    Assert.NotNull(result);
    Assert.True(result.Count > 0);
    Assert.All(result, item => Assert.False(string.IsNullOrEmpty(item.Name)));
}
```

#### C++ Test Structure

```cpp
TEST_F(AOBSearchTest, Search_WithWildcards_FindsMatches)
{
    // Arrange
    const uint8_t data[] = { 0x48, 0x8B, 0x00, 0x00, 0x48, 0x8B, 0xFF, 0xFF };
    const uint8_t pattern[] = { 0x48, 0x8B, 0x00, 0x00 };
    const uint8_t mask[] = { 0xFF, 0xFF, 0x00, 0x00 }; // ?? means wildcard

    // Act
    auto result = search_aob(data, sizeof(data), pattern, sizeof(pattern), mask);

    // Assert
    ASSERT_GE(result, 0); // Found at least one match
    EXPECT_EQ(result, 0); // First match at offset 0
}
```

### Mocking and Stubs

#### C# Mocking with Moq

```csharp
[Fact]
public async Task PipeClientService_SendRequest_Timeout_ThrowsException()
{
    // Arrange
    var mockPipe = new Mock<INamedPipeClient>();
    mockPipe.Setup(p => p.SendRequestAsync(It.IsAny<string>(), It.IsAny<TimeSpan>()))
            .ThrowsAsync(new TimeoutException());

    var service = new PipeClientService(mockPipe.Object);

    // Act & Assert
    await Assert.ThrowsAsync<TimeoutException>(() =>
        service.SendCommandAsync("TEST_COMMAND", new JObject()));
}
```

#### C++ Mocking

```cpp
// Mock file system for testing
class MockFileSystem {
public:
    MOCK_METHOD(bool, FileExists, (const std::string&), (const));
    MOCK_METHOD(size_t, GetFileSize, (const std::string&), (const));
};

// Usage in test
TEST(MemoryMapTest, Map_NonExistentFile_ThrowsException)
{
    MockFileSystem mockFS;
    EXPECT_CALL(mockFS, FileExists("nonexistent.bin"))
        .WillOnce(Return(false));

    MemoryMap mapper(mockFS);
    ASSERT_THROW(mapper.map("nonexistent.bin"), std::runtime_error);
}
```

### Test Data Management

#### Test File Creation

```csharp
public class TestDataHelper
{
    public static string CreateTestFile(string content, string extension = ".bin")
    {
        var tempFile = Path.GetTempFileName() + extension;
        File.WriteAllText(tempFile, content);
        return tempFile;
    }

    public static string CreateBinaryTestFile(byte[] data)
    {
        var tempFile = Path.GetTempFileName() + ".bin";
        File.WriteAllBytes(tempFile, data);
        return tempFile;
    }
}
```

#### Cleanup

```csharp
public class TestFixture : IDisposable
{
    private readonly List<string> _tempFiles = new();

    public string CreateTempFile(byte[] data)
    {
        var path = Path.GetTempFileName() + ".bin";
        File.WriteAllBytes(path, data);
        _tempFiles.Add(path);
        return path;
    }

    public void Dispose()
    {
        foreach (var file in _tempFiles)
        {
            try { File.Delete(file); } catch { }
        }
    }
}
```

## Test Categories

### Unit Tests

#### FileSystemService Tests (8 tests)

- Directory enumeration
- File filtering
- Lazy loading
- Error handling

#### HexEditorViewModel Tests (10 tests)

- Hex formatting
- Line number calculation
- Selection handling
- ASCII display

#### PipeClientService Tests (15 tests)

- Connection management
- Request/response handling
- Error propagation
- Timeout handling

#### ErrorMapper Tests (6 tests)

- Exception creation
- Error code mapping
- Message formatting

#### AOB Search Tests (12 tests)

- Pattern matching
- Wildcard support
- SIMD acceleration
- Edge cases

#### Memory Map Tests (8 tests)

- File mapping
- RAII cleanup
- Error conditions
- Large file handling

#### Pipe Server Tests (10 tests)

- Connection handling
- Concurrent clients
- Message processing
- Error responses

#### Shared Memory Tests (8 tests)

- Buffer allocation
- Atomic operations
- Double buffering
- Cleanup

### Integration Tests

#### End-to-End Workflows (6 tests)

- File open to hex display
- Pattern search with results
- Error recovery
- Large file operations

#### IPC Communication (4 tests)

- Request/response cycles
- Error propagation
- Connection recovery
- Performance validation

### Performance Tests

#### Benchmark Tests

```csharp
[Fact]
public void PatternSearch_Benchmark_DoesNotRegress()
{
    // Arrange
    var data = GenerateTestData(100 * 1024 * 1024); // 100MB
    var pattern = new byte[] { 0x48, 0x8B, 0x00 };

    // Act
    var stopwatch = Stopwatch.StartNew();
    var result = SearchPattern(data, pattern);
    stopwatch.Stop();

    // Assert - ensure performance doesn't regress more than 10%
    var baseline = TimeSpan.FromMilliseconds(50); // Known good time
    Assert.True(stopwatch.Elapsed < baseline * 1.1);
}
```

#### Memory Tests

```csharp
[Fact]
public void MemoryMapping_DoesNotLeak()
{
    // Arrange
    var initialMemory = GC.GetTotalMemory(true);

    // Act - perform memory-intensive operations
    for (int i = 0; i < 100; i++)
    {
        using var mapper = new MemoryMap();
        mapper.Map(TestFilePath);
        // Operations...
    }

    GC.Collect();
    var finalMemory = GC.GetTotalMemory(true);

    // Assert - memory usage should not grow significantly
    var growth = finalMemory - initialMemory;
    Assert.True(growth < 10 * 1024 * 1024); // Less than 10MB growth
}
```

## Continuous Integration

### GitHub Actions Workflow

```yaml
# .github/workflows/ci.yml
name: CI

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  test:
    runs-on: windows-latest

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x

    - name: Setup CMake
      uses: actions/setup-cmake@v1
      with:
        cmake-version: 3.28.0

    - name: Build C++
      run: |
        cd Backend/DataEngine.DLL
        mkdir build
        cd build
        cmake ..
        cmake --build . --config Release

    - name: Build C#
      run: |
        cd Frontend/BinaryDataEngine.WPF
        dotnet build --configuration Release

    - name: Run C# Tests
      run: |
        cd Frontend/BinaryDataEngine.WPF
        dotnet test --configuration Release --collect:"XPlat Code Coverage"

    - name: Run C++ Tests
      run: |
        cd Backend/DataEngine.Test/build
        ctest --output-on-failure

    - name: Upload Coverage
      uses: codecov/codecov-action@v3
```

### Quality Gates

#### Code Coverage Requirements

- **C#**: Minimum 80% coverage
- **C++**: Minimum 70% coverage
- **IPC Layer**: Minimum 90% coverage

#### Performance Baselines

- Pattern search: < 100ms for 100MB files
- Memory usage: < 50MB baseline + file mapping overhead
- UI responsiveness: < 100ms for all operations

#### Static Analysis

```yaml
- name: Run Code Analysis
  run: |
    # C# analysis
    dotnet format --check
    dotnet build /p:RunCodeAnalysis=true

    # C++ analysis (if available)
    # cppcheck, clang-tidy, etc.
```

### Test Reporting

#### Coverage Reports

```xml
<!-- coverlet configuration -->
<PackageReference Include="coverlet.collector" Version="3.1.2">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
```

#### Test Results

```xml
<!-- xUnit test results -->
<ItemGroup>
  <Content Include="xunit.runner.visualstudio.testadapter.dll" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

### Automated Testing Schedule

- **Pull Requests**: Full test suite + coverage
- **Main Branch**: Extended integration tests
- **Nightly**: Performance regression tests
- **Release**: Full validation suite

This comprehensive testing strategy ensures BinaryDataEngine maintains high quality and performance across all components and use cases.