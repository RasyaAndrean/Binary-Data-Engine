# Contributing to BinaryDataEngine

Thank you for your interest in contributing to BinaryDataEngine! We welcome contributions from the community. This document provides guidelines and information for contributors.

## Table of Contents

- [Code of Conduct](#code-of-conduct)
- [Getting Started](#getting-started)
- [Development Setup](#development-setup)
- [How to Contribute](#how-to-contribute)
- [Development Workflow](#development-workflow)
- [Coding Standards](#coding-standards)
- [Testing](#testing)
- [Documentation](#documentation)
- [Submitting Changes](#submitting-changes)
- [Community](#community)

## Code of Conduct

This project adheres to the Contributor Covenant Code of Conduct. By participating, you are expected to uphold this code. Please report unacceptable behavior to contributors@binarydataengine.dev.

## Getting Started

### Prerequisites

Before you begin, ensure you have:

- **Windows 10 or later** (x64)
- **Visual Studio 2024** with C++ development tools
- **.NET 8.0 SDK**
- **CMake 3.28+**
- **Git**

### Fork and Clone

1. Fork the repository on GitHub
2. Clone your fork locally:
   ```bash
   git clone https://github.com/yourusername/BinaryDataEngine.git
   cd BinaryDataEngine
   ```
3. Add the upstream remote:
   ```bash
   git remote add upstream https://github.com/original/BinaryDataEngine.git
   ```

## Development Setup

See [Development Setup Guide](documentation/development/SETUP.md) for detailed instructions.

### Quick Setup

```bash
# Build C# Frontend
cd Frontend/BinaryDataEngine.WPF
dotnet build --configuration Debug

# Build C++ Backend
cd ../../Backend/DataEngine.DLL
mkdir build && cd build
cmake ..
cmake --build . --config Debug

# Run tests
cd ../../../Frontend/BinaryDataEngine.WPF
dotnet test --configuration Debug
```

## How to Contribute

### Types of Contributions

We welcome various types of contributions:

- **Bug fixes**: Fix issues in the codebase
- **Features**: Add new functionality
- **Documentation**: Improve documentation and guides
- **Tests**: Add or improve test coverage
- **Performance**: Optimize existing code
- **Security**: Address security concerns

### Finding Issues

- Check the [issue tracker](../../issues) for open issues
- Look for issues labeled `good first issue` or `help wanted`
- Comment on an issue to indicate you're working on it

## Development Workflow

### 1. Choose an Issue

- Select an issue from the tracker or create a new one
- Comment on the issue to indicate you're working on it
- Wait for maintainer approval if it's a significant change

### 2. Create a Branch

```bash
# Create and switch to a feature branch
git checkout -b feature/your-feature-name
# or for bug fixes
git checkout -b fix/issue-number-description
```

### 3. Make Changes

- Write clear, focused commits
- Follow the coding standards below
- Add tests for new functionality
- Update documentation as needed

### 4. Test Your Changes

```bash
# Run C# tests
cd Frontend/BinaryDataEngine.WPF
dotnet test --configuration Debug

# Build C++ backend
cd ../../Backend/DataEngine.DLL/build
cmake --build . --config Debug

# Run integration tests (if available)
```

### 5. Submit a Pull Request

- Push your branch to your fork
- Create a pull request against the main branch
- Fill out the pull request template
- Wait for review and address feedback

## Coding Standards

### C# Code Style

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

### C++ Code Style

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

### General Guidelines

- **Commits**: Write clear commit messages
  ```
  feat: add SIMD acceleration for AOB search

  - Implement SSE4.2 optimized pattern matching
  - Add benchmark tests for performance validation
  - Update documentation with performance notes
  ```
- **Branch Names**: Use descriptive names
  - `feature/add-simd-search`
  - `fix/memory-leak-in-mapper`
  - `docs/update-api-reference`

## Testing

### Test Coverage Requirements

- **C# Code**: Aim for 80%+ code coverage
- **C++ Code**: Aim for 70%+ code coverage
- **Integration Tests**: Cover IPC communication paths

### Running Tests

```bash
# C# Unit Tests
cd Frontend/BinaryDataEngine.WPF
dotnet test

# C++ Unit Tests (when available)
cd ../../Backend/DataEngine.Test/build
ctest --output-on-failure
```

### Writing Tests

- Use descriptive test names
- Test both success and failure cases
- Mock external dependencies
- Include edge cases and boundary conditions

```csharp
[Fact]
public async Task SearchPatternAsync_ValidPattern_ReturnsResults()
{
    // Arrange
    var service = new PipeClientService();
    var pattern = new byte[] { 0x48, 0x8B, 0x00 };

    // Act
    var result = await service.SearchPatternAsync(pattern);

    // Assert
    Assert.NotNull(result);
    Assert.True(result.Offset >= 0);
}
```

## Documentation

### Documentation Standards

- Use Markdown for all documentation
- Include code examples where helpful
- Keep documentation up-to-date with code changes
- Use consistent formatting and structure

### Documentation Files

- **README.md**: Project overview and quick start
- **API Documentation**: Detailed API reference
- **Architecture Docs**: System design and component interaction
- **Guides**: Tutorials and how-to articles

## Submitting Changes

### Pull Request Process

1. **Create PR**: Use the pull request template
2. **Description**: Clearly describe what changes and why
3. **Tests**: Ensure all tests pass
4. **Documentation**: Update docs if needed
5. **Review**: Address reviewer feedback

### PR Template

```
## Description
Brief description of the changes made in this pull request.

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Documentation update
- [ ] Performance improvement
- [ ] Security enhancement

## Changes Made
### Files Modified
- List the files that were changed and why

### Key Changes
- Describe the main changes and their impact

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests pass
- [ ] Manual testing completed

## Checklist
- [ ] Code follows style guidelines
- [ ] Documentation updated
- [ ] Tests pass
- [ ] No breaking changes
```

## Community

### Communication Channels

- **GitHub Issues**: Bug reports and feature requests
- **GitHub Discussions**: General questions and ideas
- **Email**: contributors@binarydataengine.dev for private matters

### Getting Help

- Check existing documentation first
- Search GitHub issues for similar problems
- Ask questions in GitHub Discussions
- Join our community chat (if available)

### Recognition

Contributors are recognized in:
- Release notes
- Contributors file
- GitHub's contributor insights

Thank you for contributing to BinaryDataEngine! 🚀