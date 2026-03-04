# Development Setup Guide

This guide covers setting up a development environment for BinaryDataEngine.

## Table of Contents

- [Prerequisites](#prerequisites)
- [Repository Setup](#repository-setup)
- [Build Environment](#build-environment)
- [Development Workflow](#development-workflow)
- [Testing Setup](#testing-setup)
- [Debugging](#debugging)
- [Contributing](#contributing)

## Prerequisites

### Required Software

#### Windows Development Tools

- **Operating System**: Windows 10 version 1903 or later (x64)
- **Visual Studio 2024**: Community, Professional, or Enterprise edition
  - Workloads: ".NET desktop development" and "Desktop development with C++"
  - Individual components: C++ CMake tools, Windows SDK 10.0.22621+

#### .NET Development

- **.NET 8.0 SDK**: Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Visual Studio Extension**: Ensure C# and XAML tools are installed

#### C++ Development

- **MSVC 17.0+**: Included with Visual Studio 2024
- **Windows SDK**: Latest version (10.0.22621+)
- **CMake 3.28+**: Download from [cmake.org](https://cmake.org/download/)

#### Version Control

- **Git**: Latest version from [git-scm.com](https://git-scm.com/)
- **GitHub Desktop** (optional): For GUI-based Git operations

### Hardware Requirements

- **RAM**: 8GB minimum, 16GB recommended
- **Disk Space**: 5GB free space for build artifacts and dependencies
- **CPU**: Multi-core processor (4+ cores recommended)

### Optional Tools

- **Visual Studio Code**: For editing configuration files
- **PowerShell 7+**: Enhanced scripting capabilities
- **Windows Terminal**: Improved command-line experience

## Repository Setup

### Clone the Repository

```bash
# Clone with HTTPS
git clone https://github.com/yourusername/BinaryDataEngine.git
cd BinaryDataEngine

# Or clone with SSH (if you have SSH keys set up)
git clone git@github.com:yourusername/BinaryDataEngine.git
cd BinaryDataEngine
```

### Initialize Submodules (if any)

```bash
# Initialize and update submodules
git submodule init
git submodule update
```

### Verify Repository Structure

After cloning, verify the directory structure:

```
BinaryDataEngine/
├── Frontend/
│   └── BinaryDataEngine.WPF/
├── Backend/
│   ├── DataEngine.DLL/
│   └── DataEngine.Test/
├── documentation/
├── Uranus.sln
└── README.md
```

## Build Environment

### Visual Studio Solution

1. **Open Solution**: Double-click `Uranus.sln` or open with Visual Studio
2. **Restore NuGet Packages**:
   - Right-click solution → "Restore NuGet Packages"
   - Or run: `dotnet restore` in the solution directory

3. **Build Configuration**:
   - Set active configuration to "Debug" for development
   - Set platform to "x64"

### Build from Command Line

#### C# Frontend Build

```bash
# Navigate to WPF project
cd Frontend/BinaryDataEngine.WPF

# Restore dependencies
dotnet restore

# Build in Debug mode
dotnet build --configuration Debug

# Or build in Release mode
dotnet build --configuration Release
```

#### C++ Backend Build

```bash
# Navigate to C++ project
cd Backend/DataEngine.DLL

# Create build directory
mkdir build
cd build

# Configure with CMake
cmake .. -DCMAKE_BUILD_TYPE=Debug

# Build the project
cmake --build . --config Debug

# Alternative: Build with Visual Studio generator
cmake .. -G "Visual Studio 17 2022" -A x64
cmake --build . --config Debug
```

### Verify Build Success

After building, check for these artifacts:

- **C#**: `Frontend/BinaryDataEngine.WPF/bin/Debug/net8.0-windows/BinaryDataEngine.WPF.dll`
- **C++**: `Backend/DataEngine.DLL/build/Debug/DataEngine.dll`

## Development Workflow

### Project Structure Overview

```
BinaryDataEngine/
├── Frontend/BinaryDataEngine.WPF/     # C# WPF Application
│   ├── Views/                         # XAML UI files
│   ├── ViewModels/                    # MVVM view models
│   ├── Models/                        # Data models
│   ├── Services/                      # Business logic
│   └── Tests/                         # Unit tests
├── Backend/DataEngine.DLL/           # C++ Backend
│   ├── src/                          # Source files
│   ├── includes/                     # Header files
│   └── build/                        # Build artifacts
└── Backend/DataEngine.Test/          # C++ Tests
```

### Running the Application

#### Debug Mode (with Visual Studio)

1. **Set Startup Project**:
   - Right-click `BinaryDataEngine.WPF` project
   - Select "Set as Startup Project"

2. **Start Debugging**:
   - Press F5 or click "Start Debugging"
   - Backend DLL must be in the output directory or PATH

#### Command Line Execution

```bash
# Run WPF application
cd Frontend/BinaryDataEngine.WPF/bin/Debug/net8.0-windows
./BinaryDataEngine.WPF.exe
```

### Development Tasks

#### Adding a New Feature

1. **Plan the Feature**:
   - Create a GitHub issue describing the feature
   - Discuss implementation approach in comments

2. **Create a Branch**:
   ```bash
   git checkout -b feature/your-feature-name
   ```

3. **Implement the Feature**:
   - Follow coding standards (see CONTRIBUTING.md)
   - Add appropriate tests
   - Update documentation

4. **Test Thoroughly**:
   - Run unit tests
   - Manual testing of new functionality
   - Performance testing if applicable

5. **Submit Pull Request**:
   - Push branch to GitHub
   - Create pull request with detailed description
   - Address review feedback

#### Fixing a Bug

1. **Reproduce the Issue**:
   - Create a minimal test case that reproduces the bug
   - Understand the root cause

2. **Create Test Case**:
   - Add a failing unit test that demonstrates the bug
   - Verify the test fails before fixing

3. **Implement Fix**:
   - Make the minimal change needed to fix the issue
   - Ensure the test now passes

4. **Regression Testing**:
   - Run all existing tests to ensure no regressions
   - Manual testing of related functionality

## Testing Setup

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

## Debugging

### Visual Studio Debugging

#### C# Debugging

1. **Set Breakpoints**: Click in the margin or press F9
2. **Debug Windows**:
   - Locals: View variable values
   - Watch: Monitor specific expressions
   - Call Stack: See function call hierarchy
   - Immediate Window: Execute code at runtime

3. **Exception Settings**: Debug → Windows → Exception Settings
   - Enable breaking on specific exception types

#### C++ Debugging

1. **Mixed-Mode Debugging**:
   - Enable "Enable native code debugging" in project properties
   - Set breakpoints in both C# and C++ code

2. **Memory Debugging**:
   - Use Visual Studio's memory diagnostic tools
   - Check for memory leaks with CRT debug heap

### Logging and Diagnostics

#### Enable Debug Logging

```csharp
// In PipeClientService
public bool EnableDebugLogging { get; set; } = true;

// In C++ backend
#define DEBUG_LOGGING
```

#### Debug Output

```csharp
// C# debug output
System.Diagnostics.Debug.WriteLine("Debug message");

// C++ debug output
OutputDebugStringA("Debug message");
```

### Common Debugging Issues

#### Pipe Connection Issues

- **Symptom**: "Pipe connection failed"
- **Check**:
  - Backend DLL is built and in correct location
  - Pipe name matches between client and server
  - Firewall is not blocking local pipe communication

#### Memory Mapping Failures

- **Symptom**: File mapping returns null
- **Check**:
  - File exists and is accessible
  - Sufficient permissions for file access
  - File is not locked by another process

#### Pattern Search Timeouts

- **Symptom**: Search operations hang or timeout
- **Check**:
  - Pattern and mask arrays are valid
  - File is properly mapped
  - Search parameters are within bounds

## Contributing

### Code Style Guidelines

#### C# Code Style

- Use C# 11 features and nullable reference types
- Follow Microsoft's C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Use async/await for asynchronous operations
- Implement proper exception handling

```csharp
// Good example
/// <summary>
/// Searches for a pattern in the binary data.
/// </summary>
public async Task<SearchResult> SearchPatternAsync(byte[] pattern, CancellationToken token)
{
    if (pattern == null || pattern.Length == 0)
        throw new ArgumentException("Pattern cannot be null or empty", nameof(pattern));

    // Implementation
}
```

#### C++ Code Style

- Use C++20 standard features
- Follow modern C++ best practices (RAII, smart pointers)
- Use meaningful names and consistent formatting
- Add Doxygen-style comments for APIs
- Use exceptions for error handling
- Prefer `const` correctness

```cpp
// Good example
/**
 * @brief Maps a file to memory for zero-copy access
 * @param path Path to the file to map
 * @return Unique pointer to MemoryMap object
 * @throws std::runtime_error if mapping fails
 */
std::unique_ptr<MemoryMap> MapFileToMemory(const std::filesystem::path& path) {
    if (!std::filesystem::exists(path)) {
        throw std::runtime_error("File does not exist: " + path.string());
    }
    // Implementation
}
```

### Commit Guidelines

- Use clear, descriptive commit messages
- Start with a verb (Add, Fix, Update, Remove)
- Reference issue numbers when applicable

```bash
# Good commit messages
git commit -m "feat: add SIMD acceleration for AOB search"
git commit -m "fix: handle null pattern arrays in search (#123)"
git commit -m "docs: update API documentation for new endpoints"
```

### Branch Names

Use descriptive names:
- `feature/add-simd-search`
- `fix/memory-leak-in-mapper`
- `docs/update-api-reference`

### Pull Request Process

1. **Fork and Clone**: Fork the repository and clone locally
2. **Create Branch**: Use descriptive branch names
3. **Make Changes**: Follow coding standards and add tests
4. **Test Thoroughly**: Ensure all tests pass
5. **Update Documentation**: Keep docs in sync with code
6. **Create PR**: Use the pull request template
7. **Address Feedback**: Respond to reviewer comments

### Issue Reporting

When reporting bugs or requesting features:

- **Bug Reports**: Include steps to reproduce, expected vs actual behavior
- **Feature Requests**: Describe the problem and proposed solution

## Advanced Development

### Performance Profiling

#### C# Profiling

- Use Visual Studio Performance Profiler
- Enable CPU Usage and Memory diagnostics
- Profile async operations and UI responsiveness

#### C++ Profiling

- Use Visual Studio Performance Profiler for native code
- Enable CPU sampling and memory analysis
- Profile SIMD operations and memory mapping

### Custom Build Configurations

#### Conditional Compilation

```csharp
// C# conditional compilation
#if DEBUG
    // Debug-only code
#endif

// C++ conditional compilation
#ifdef DEBUG_LOGGING
    // Debug logging code
#endif
```

#### Build Optimization

```xml
<!-- C# project file -->
<PropertyGroup Condition="'$(Configuration)'=='Release'">
  <Optimize>true</Optimize>
  <DebugType>portable</DebugType>
</PropertyGroup>
```

```cmake
# CMake configuration
if(CMAKE_BUILD_TYPE STREQUAL "Release")
    target_compile_options(DataEngine PRIVATE /O2 /arch:AVX2)
endif()
```

### Working with Large Files

For testing with large binary files:

1. **Create Test Files**:
   ```bash
   # Create a 1GB test file with random data
   dd if=/dev/urandom of=test_1gb.bin bs=1M count=1024
   ```

2. **Memory Considerations**:
   - Ensure sufficient RAM for memory mapping
   - Test with files larger than available RAM
   - Monitor memory usage during development

3. **Performance Testing**:
   - Time pattern searches on large files
   - Monitor CPU usage during SIMD operations
   - Test concurrent operations

This setup guide provides everything needed to start developing BinaryDataEngine. For additional help, check the [documentation](../) or create an issue on GitHub.