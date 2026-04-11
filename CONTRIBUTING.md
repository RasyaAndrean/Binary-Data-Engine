# Contributing to BinaryDataEngine

Contributions are welcome. This document explains how to get started.

## Prerequisites

- **Windows 10 or later** (x64)
- **Visual Studio 2022** with C++ desktop development workload
- **.NET 8.0 SDK**
- **CMake 3.28+**
- **Git**

## Setup

```bash
# Fork, then clone your fork
git clone https://github.com/<your-username>/Binary-Data-Engine.git
cd Binary-Data-Engine

# Build frontend
dotnet build Frontend/BinaryDataEngine.WPF/BinaryDataEngine.WPF.csproj -c Debug

# Build backend
cd Backend/DataEngine.DLL
cmake -B build
cmake --build build --config Debug

# Run tests
cd ../..
dotnet test Frontend/BinaryDataEngine.WPF.Tests/BinaryDataEngine.WPF.Tests.csproj
```

## Workflow

1. Create a branch from `main`:
   ```
   git checkout -b feature/your-feature
   ```
2. Make your changes.
3. Run the tests and make sure they pass.
4. Commit with a clear message.
5. Push and open a pull request against `main`.

## Branch Naming

- `feature/<description>` for new features
- `fix/<description>` for bug fixes
- `docs/<description>` for documentation changes

## Coding Standards

### C#

- Target .NET 8, enable nullable reference types
- Follow Microsoft's C# coding conventions
- Use `async`/`await` for asynchronous operations
- Add XML doc comments for public APIs

### C++

- Use C++20 features
- Follow RAII for resource management
- Use `const` correctness
- Add Doxygen-style comments for exported functions

## Testing

- Place C# tests in `Frontend/BinaryDataEngine.WPF/Tests/`
- Use xUnit `[Fact]` and `[Theory]` attributes
- Name tests `MethodName_Scenario_ExpectedResult`
- Test both success and failure paths

```bash
# Run C# tests
dotnet test Frontend/BinaryDataEngine.WPF.Tests/BinaryDataEngine.WPF.Tests.csproj

# Run C++ tests
cd Backend/DataEngine.Test
cmake -B build && cmake --build build --config Release
cd build && ctest --output-on-failure -C Release
```

## Pull Request Guidelines

- Keep PRs focused on a single concern
- Fill out the PR description with a summary and test plan
- All CI checks must pass before merging
- At least one review approval is required

## Code of Conduct

This project follows the [Contributor Covenant Code of Conduct](CODE_OF_CONDUCT.md). Please report unacceptable behavior via GitHub Issues.
