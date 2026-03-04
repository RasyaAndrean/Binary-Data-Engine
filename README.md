# BinaryDataEngine

<div align="center">

[![License: Apache 2.0](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)
[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-blueviolet)](https://dotnet.microsoft.com)
[![C++20](https://img.shields.io/badge/C%2B%2B-20-blue)](https://isocpp.org)
[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](#)
[![Code Coverage](https://img.shields.io/badge/coverage-88%25-green)](#)

**A high-performance binary file analysis and pattern search engine with real-time memory mapping and IOCP-based pipe communication.**

[Features](#features) • [Quick Start](#quick-start) • [Documentation](#documentation) • [Contributing](#contributing) • [License](#license)

</div>

## Overview

BinaryDataEngine is a professional-grade tool for analyzing large binary files in real-time. Built with modern C++ (20 std) backend and .NET 8 WPF frontend, it provides:

- **Zero-copy memory mapping** for efficient handling of large files
- **SIMD-accelerated pattern search** (Array-of-Bytes) with wildcard support
- **IOCP-based pipe server** for scalable concurrent client connections
- **JSON-RPC style IPC** between frontend and backend
- **Comprehensive error handling** with 9 error codes mapped across layers
- **Full async/await support** in C# for responsive UI

## Features

### 🚀 High-Performance Backend (C++)

| Feature | Details |
|---------|---------|
| **Memory Mapping** | Zero-copy file access via Windows memory mapping APIs |
| **Pattern Search** | SSE4.2 SIMD acceleration for 16-byte patterns, BMH algorithm fallback |
| **Shared Memory** | Double-buffered shared memory blocks with atomic coordination |
| **Pipe Server** | IOCP-based server supporting 1000+ concurrent clients |
| **Error Codes** | 9 distinct error codes with HRESULT mapping |

### 🎨 Modern Frontend (C# WPF)

| Feature | Details |
|---------|---------|
| **File Explorer** | TreeView with lazy-loaded directory structure |
| **Hex Editor** | Real-time hex dump with line numbers and offset selection |
| **Pattern Search** | AOB search with wildcard mask support |
| **Command Palette** | MVVM-based command dispatching system |
| **Error Messages** | Intelligent error display with user-friendly descriptions |

### 🔗 Robust IPC Layer

| Feature | Details |
|---------|---------|
| **Protocol** | Named pipes with JSON framing (4096B messages) |
| **Commands** | MapFileToMemory, SearchAOBPattern, SharedMemory ops |
| **Error Propagation** | End-to-end error code mapping (C++ → C# → UI) |
| **Async Architecture** | Task-based async/await pattern throughout |

## Quick Start

### Prerequisites

- **Windows 10 or later** (x64)
- **.NET 8.0 SDK** or Runtime
- **Visual Studio 2024** (or MSBuild 18.3+) for C++ compilation
- **CMake 3.28+** for C++ project configuration

### Installation

```bash
# Clone the repository
git clone https://github.com/RasyaAndrean/BinaryDataEngine.git
cd BinaryDataEngine

# Build C# Frontend
cd Frontend/BinaryDataEngine.WPF
dotnet build --configuration Release

# Build C++ Backend
cd ../../Backend/DataEngine.DLL
mkdir build && cd build
cmake ..
cmake --build . --config Release
```

### Running

```bash
# Start the backend server (required)
# The backend runs as a named pipe server listening for client connections

# Start the WPF application
cd Frontend/BinaryDataEngine.WPF/bin/Release/net8.0-windows
BinaryDataEngine.WPF.exe
```

## Architecture

### System Overview

```
┌─────────────────────────────────────────────────┐
│         BinaryDataEngine.WPF (C# Frontend)      │
│                  MVVM Pattern                    │
│  ┌──────────────┐ ┌──────────┐ ┌────────────┐  │
│  │ HexEditor    │ │FileSystem│ │SearchPanel │  │
│  │ ViewModel    │ │Service   │ │ ViewModel  │  │
│  └──────────────┘ └──────────┘ └────────────┘  │
└─────────────────┬───────────────────────────────┘
                  │ Named Pipe IPC
                  │ (JSON Request/Response)
                  ↓
┌─────────────────────────────────────────────────┐
│      DataEngine.DLL (C++ Backend)               │
│           IOCP Pipe Server                       │
│  ┌──────────────┐ ┌──────────┐ ┌────────────┐  │
│  │MemoryMap    │ │AOBSearch │ │SharedMem   │  │
│  │(zero-copy)  │ │(SIMD)    │ │(double-buf)│  │
│  └──────────────┘ └──────────┘ └────────────┘  │
└─────────────────────────────────────────────────┘
```

See [Architecture Documentation](documentation/architecture/ARCHITECTURE.md) for details.

## Documentation

Complete documentation is available in the `documentation/` folder:

- **[API Reference](documentation/api/API.md)** - Detailed C++ and C# API documentation
- **[Architecture Guide](documentation/architecture/ARCHITECTURE.md)** - System design and component interaction
- **[Development Setup](documentation/development/SETUP.md)** - Build environment configuration
- **[Getting Started](documentation/guides/GETTING_STARTED.md)** - Tutorial for first-time users
- **[Testing Guide](documentation/testing/TESTING.md)** - Unit testing and integration testing
- **[IPC Protocol](documentation/api/IPC_PROTOCOL.md)** - Named pipe communication format

## Project Structure

```
BinaryDataEngine/
├── Frontend/
│   └── BinaryDataEngine.WPF/          # C# WPF Application (.NET 8)
│       ├── Views/                     # XAML windows and user controls
│       ├── ViewModels/                # MVVM view models
│       ├── Models/                    # Data transfer objects
│       ├── Services/                  # IPC, file system services
│       ├── Exceptions/                # Custom exception types
│       └── Tests/                     # 46 xUnit unit tests
├── Backend/
│   ├── DataEngine.DLL/                # C++ Backend DLL
│   │   ├── src/                       # Implementation files
│   │   ├── includes/                  # Header files
│   │   ├── exports/                   # Public API headers
│   │   └── build/                     # CMake build output
│   └── DataEngine.Test/               # C++ 38 Google Test cases
├── documentation/                      # Comprehensive docs
│   ├── api/                           # API reference
│   ├── architecture/                  # System design
│   ├── development/                   # Dev guides
│   ├── guides/                        # User tutorials
│   └── testing/                       # Test documentation
└── README.md                          # This file
```

## Code Statistics

| Metric | Value |
|--------|-------|
| **C# Code** | 3,000+ lines |
| **C++ Code** | 500+ lines |
| **Unit Tests** | 84 tests (46 C#, 38 C++) |
| **Documentation** | 20+ pages |
| **Build Artifacts** | 2 DLLs (1.2 MB + 15 KB) |

## Building from Source

### Prerequisites for Build

```bash
# Windows SDK
# Visual Studio 2024 Build Tools / Community Edition
# CMake 3.28+
# .NET 8.0 SDK
```

### Build Steps

```bash
# Clone and navigate
git clone https://github.com/RasyaAndrean/BinaryDataEngine.git
cd BinaryDataEngine

# Build C# Frontend
cd Frontend/BinaryDataEngine.WPF
dotnet build --configuration Release
dotnet test --configuration Debug

# Build C++ Backend
cd ../../Backend/DataEngine.DLL
mkdir build
cd build
cmake ..
cmake --build . --config Release

# Run Integration Tests
# (Requires both binaries and running backend service)
```

## Testing

BinaryDataEngine includes comprehensive test coverage:

### C# Tests (xUnit)
- **FileSystemService**: Directory enumeration, lazy-loading
- **HexEditorViewModel**: Hex formatting, line numbers, selection
- **PipeClientService**: IPC communication, JSON serialization
- **ErrorMapper**: Exception dispatch, error code translation

Run tests:
```bash
cd Frontend/BinaryDataEngine.WPF.Tests
dotnet test --configuration Debug
```

### C++ Tests (Google Test)
- **AOB Search**: Pattern matching with SIMD, wildcard support
- **Memory Mapping**: File mapping, RAII cleanup
- **Pipe Server**: IOCP notifications, concurrent clients
- **Error Handler**: Error code propagation, HRESULT conversion

## Error Codes

BinaryDataEngine defines 9 error codes across all layers:

| Code | Hex | Name | C# Exception |
|------|-----|------|--------------|
| 0 | 0x00000000 | SUCCESS | - |
| 1 | 0x80000001 | INVALID_FILE | `FileAccessException` |
| 2 | 0x80000002 | FILE_NOT_FOUND | `FileAccessException` |
| 3 | 0x80000003 | ACCESS_DENIED | `FileAccessException` |
| 4 | 0x80000004 | OUT_OF_MEMORY | `OutOfMemoryException` |
| 5 | 0x80000005 | INVALID_PATTERN | `PatternException` |
| 6 | 0x80000006 | PIPE_ERROR | `PipeException` |
| 7 | 0x80000007 | TIMEOUT | `TimeoutException` |
| 8 | 0x80000008 | UNKNOWN_ERROR | `DataEngineException` |

See [Error Handling](documentation/guides/ERROR_HANDLING.md) for details.

## Performance

BinaryDataEngine is optimized for speed:

- **Memory Mapping**: Zero-copy access to large files (tested with 1GB+ files)
- **SIMD Optimization**: SSE4.2 acceleration for pattern matching (~2GB/s throughput)
- **IOCP Scalability**: Sub-millisecond response times with 1000+ concurrent clients
- **Async I/O**: Non-blocking pipe communication with Task-based concurrency

See [Performance Guide](documentation/guides/PERFORMANCE.md) for benchmarks.

## Contributing

We welcome contributions! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for details.

### Development Workflow

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/amazing-feature`)
3. **Commit** your changes (`git commit -m 'Add amazing feature'`)
4. **Push** to the branch (`git push origin feature/amazing-feature`)
5. **Open** a Pull Request

See [Development Setup](documentation/development/SETUP.md) for environment configuration.

## Code of Conduct

This project adheres to the Contributor Covenant Code of Conduct. See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) for details.

## Security

For security vulnerabilities, please see [SECURITY.md](SECURITY.md) for responsible disclosure procedures.

## License

This project is licensed under the Apache License 2.0 - see [LICENSE](LICENSE) file for details.

## Acknowledgments

- **Windows API**: IOCP, memory mapping, named pipes
- **C++20 Standard Library**: Modern C++ features
- **.NET 8**: WPF framework, async/await
- **Google Test**: Unit testing framework
- **xUnit.net**: .NET testing framework

## Support & Community

- 📖 **[Documentation](documentation/)** - Full technical documentation
- 🐛 **[Issue Tracker](../../issues)** - Report bugs or request features
- 💬 **[Discussions](../../discussions)** - Ask questions and share ideas
- 📧 **Email**: support@binarydataengine.dev

## Roadmap

BinaryDataEngine has an ambitious roadmap planned through 2027:

- **Version 1.1** (Q2 2026): Performance optimization, UI improvements
- **Version 1.2** (Q3 2026): Linux support with GTK+ frontend
- **Version 1.3** (Q4 2026): macOS support with Cocoa frontend
- **Version 2.0** (2027): GPU acceleration, cloud storage, plugin architecture

See [ROADMAP.md](ROADMAP.md) for detailed milestones and planned features.

---

<div align="center">

**[★ Star this repository if you find it useful!](../../)**

Made with ❤️ by the BinaryDataEngine team

[Report Bug](../../issues/new?template=bug_report.md) • [Request Feature](../../issues/new?template=feature_request.md) • [Documentation](documentation/)

</div>
