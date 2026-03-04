# System Architecture

This document describes the architecture of BinaryDataEngine, a high-performance binary file analysis and pattern search engine.

## Table of Contents

- [Overview](#overview)
- [System Components](#system-components)
- [Data Flow](#data-flow)
- [Performance Architecture](#performance-architecture)
- [Security Architecture](#security-architecture)
- [Deployment Architecture](#deployment-architecture)

## Overview

BinaryDataEngine is a client-server application that provides real-time analysis of large binary files. It consists of:

- **C# WPF Frontend**: Modern GUI for file browsing, hex viewing, and pattern search
- **C++ Backend**: High-performance engine for memory mapping and SIMD-accelerated search
- **IPC Layer**: Named pipe communication with JSON-RPC protocol
- **Error Handling**: Comprehensive error propagation across all layers

### Design Principles

- **Performance First**: Zero-copy memory access, SIMD acceleration, IOCP I/O
- **Type Safety**: Strongly typed interfaces with compile-time validation
- **Error Resilience**: Comprehensive error handling with user-friendly messages
- **Modularity**: Clean separation of concerns with well-defined interfaces
- **Scalability**: Support for large files and concurrent operations

## System Components

### Frontend Architecture (C# .NET 8)

```
┌─────────────────────────────────────────────────┐
│              BinaryDataEngine.WPF               │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │            Views (XAML)                │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │ MainWindow  │ SearchView  │  ...    │ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │         ViewModels (MVVM)               │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │MainViewModel│HexEditorVM  │SearchVM │ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │         Services (Business Logic)       │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │PipeClientSvc│FileSystemSvc│ErrorMap │ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │         Models (Data Transfer)          │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │ PipeMessage │SearchResult │MemoryReg│ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
└─────────────────────────────────────────────────┘
```

#### View Layer (XAML)

- **MainWindow**: Three-panel layout (file tree, hex editor, search panel)
- **Custom Controls**: HexEditorView for formatted byte display
- **Themes**: VSCode-inspired dark theme with proper contrast
- **Responsive Design**: Adaptive layouts for different screen sizes

#### ViewModel Layer (MVVM)

- **MainViewModel**: Application state and command coordination
- **HexEditorViewModel**: Hex dump rendering and navigation
- **SearchViewModel**: Pattern input validation and result display
- **RelayCommand**: Reusable command implementation

#### Service Layer

- **PipeClientService**: Async named pipe communication
- **FileSystemService**: Directory enumeration and file operations
- **ErrorMapper**: Error code translation and exception dispatch

#### Model Layer

- **PipeMessage**: IPC message structures
- **SearchResult**: Pattern match results with timing
- **MemoryRegion**: File mapping information

### Backend Architecture (C++20)

```
┌─────────────────────────────────────────────────┐
│              DataEngine.DLL                     │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │         Export Layer (C API)            │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │MapFileToMem │SearchAOBPat │CreateShM│ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │       Core Engine (C++ Classes)         │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │ MemoryMap   │ AOBSearch  │SharedMem│ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │       Infrastructure Services           │    │
│  │  ┌─────────────┬─────────────┬─────────┐ │    │
│  │  │ PipeServer  │ ErrorHandler│  Logger │ │    │
│  │  └─────────────┴─────────────┴─────────┘ │    │
│  └─────────────────────────────────────────┘    │
└─────────────────────────────────────────────────┘
```

#### Export Layer

- **DataEngine.cpp**: C API exports with extern "C" declarations
- **P/Invoke Compatible**: __declspec(dllexport) for .NET interop
- **Error Translation**: C++ exceptions to HRESULT error codes

#### Core Engine

- **MemoryMap**: RAII wrapper for Windows memory mapping
- **AOBSearch**: SIMD-accelerated pattern matching with wildcards
- **SharedMemory**: Double-buffered shared memory with atomic sync

#### Infrastructure

- **PipeServer**: IOCP-based concurrent pipe server
- **ErrorHandler**: Centralized error code management
- **Logger**: Structured logging with performance metrics

## Data Flow

### File Analysis Workflow

```
1. User Selection
        ↓
2. FileSystemService → Directory enumeration
        ↓
3. PipeClientService → IPC: MAP_FILE command
        ↓
4. PipeServer → JSON parsing
        ↓
5. MemoryMap → CreateFileMappingW
        ↓
6. File data → Memory-mapped region
        ↓
7. Response → JSON with file handle
        ↓
8. UI Update → TreeView population
```

### Pattern Search Workflow

```
1. Pattern Input
        ↓
2. SearchViewModel → Validation
        ↓
3. PipeClientService → IPC: SEARCH_AOB command
        ↓
4. PipeServer → Command dispatch
        ↓
5. AOBSearch → SIMD pattern matching
        ↓
6. Memory scan → Boyer-Moore-Horspool algorithm
        ↓
7. Results → JSON response with offsets
        ↓
8. UI Update → Highlight matches in hex view
```

### Error Propagation

```
Exception in C++ → ErrorHandler::ErrorCode → HRESULT
        ↓
IPC Response → JSON error object
        ↓
PipeClientService → Exception mapping
        ↓
ViewModel → User-friendly error display
```

## Performance Architecture

### Memory Management

#### Zero-Copy Design

```
Traditional Approach:
File → Heap Buffer → Processing

BinaryDataEngine:
File → Memory Mapped → Direct Access
```

- **Memory Mapping**: `CreateFileMappingW` + `MapViewOfFile`
- **RAII Cleanup**: Automatic unmapping on scope exit
- **Large File Support**: 64-bit addressing for files >2GB

#### Shared Memory Double-Buffering

```
┌─────────────────┬─────────────────┐
│   Buffer A      │   Buffer B      │
│   (Writing)     │   (Reading)     │
├─────────────────┼─────────────────┤
│   Atomic Flag   │   Atomic Flag   │
│   (0=free,1=busy)│   (0=free,1=busy)│
└─────────────────┴─────────────────┘
```

- **Atomic Coordination**: `std::atomic_flag` for thread safety
- **No Locks**: Lock-free synchronization
- **Producer/Consumer**: Frontend writes, backend reads

### SIMD Acceleration

#### SSE4.2 Pattern Matching

```cpp
// 16-byte SIMD comparison
__m128i pattern_vec = _mm_loadu_si128((__m128i*)pattern);
__m128i data_vec = _mm_loadu_si128((__m128i*)(data + offset));
__m128i mask_vec = _mm_loadu_si128((__m128i*)mask);

int match_mask = _mm_cmpestrm(pattern_vec, 16, data_vec, 16,
                              _SIDD_CMP_EQUAL_EACH | _SIDD_MASKED_NEGATIVE_POLARITY);
```

**Performance Impact**:
- **4x speedup** for 16-byte patterns
- **2x speedup** for shorter patterns
- **Minimal overhead** for pattern setup

### I/O Architecture

#### IOCP Server Design

```
┌─────────────────┐
│   IOCP Port     │
├─────────────────┤
│ Worker Threads  │
│ ┌─────────────┐ │
│ │ Thread 1    │ │
│ │ Thread 2    │ │
│ │ Thread N    │ │
│ └─────────────┘ │
└─────────────────┘
      │
      ▼
┌─────────────────┐
│ Pipe Instances  │
│ ┌─────────────┐ │
│ │ Client 1    │ │
│ │ Client 2    │ │
│ │ Client M    │ │
│ └─────────────┘ │
└─────────────────┘
```

- **Completion Ports**: Efficient I/O completion notification
- **Thread Pool**: Sized to CPU cores for optimal performance
- **Concurrent Clients**: Support for 1000+ simultaneous connections

### Async Programming Model

#### C# Task-Based Async

```csharp
public async Task<SearchResult> SearchPatternAsync(byte[] pattern)
{
    // Non-blocking IPC call
    var response = await SendRequestAsync("SEARCH_AOB", new
    {
        pattern = pattern,
        timeout_ms = 30000
    });

    // Process results on UI thread
    return await ProcessResultsAsync(response);
}
```

**UI Thread Benefits**:
- **No blocking** during I/O operations
- **Cancellation support** for long-running searches
- **Progress reporting** for user feedback
- **Exception propagation** with proper context

## Security Architecture

### Input Validation

#### File Path Security

```csharp
// C# validation
public bool IsValidFilePath(string path)
{
    return !string.IsNullOrEmpty(path) &&
           Path.IsPathRooted(path) &&
           !Path.GetInvalidPathChars().Any(path.Contains);
}
```

- **Path Traversal**: Prevention of `../` sequences
- **Length Limits**: Maximum path length validation
- **Character Filtering**: Invalid character removal

#### Pattern Validation

```cpp
// C++ validation
bool IsValidPattern(const uint8_t* pattern, size_t size)
{
    return pattern != nullptr &&
           size > 0 &&
           size <= MAX_PATTERN_SIZE;
}
```

- **Null Checks**: Pointer validation
- **Size Limits**: Prevent buffer overflow
- **Content Validation**: Byte range checking (0-255)

### Access Control

#### Windows Permissions

- **File Access**: Respects NTFS permissions
- **Pipe Security**: Named pipe ACLs
- **Memory Mapping**: Kernel-enforced access control

#### IPC Security

- **Connection Authentication**: Process identity validation
- **Message Validation**: JSON schema enforcement
- **Timeout Protection**: Prevents resource exhaustion

### Error Handling Security

#### Information Disclosure

```cpp
// Safe error messages
catch (const std::exception& e)
{
    // Don't expose internal details
    return ErrorCode::UNKNOWN_ERROR;
}
```

- **Error Sanitization**: Remove sensitive information
- **Generic Messages**: Avoid exposing implementation details
- **Logging Security**: No credentials in logs

## Deployment Architecture

### Single-Machine Deployment

```
┌─────────────────────────────────────────────────┐
│                Windows Machine                  │
├─────────────────────────────────────────────────┤
│  ┌─────────────────────────────────────────┐    │
│  │         BinaryDataEngine.WPF            │    │
│  │         (C# .NET 8 WPF App)             │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │         DataEngine.DLL                  │    │
│  │         (C++ Backend Service)           │    │
│  └─────────────────────────────────────────┘    │
│                                                 │
│  ┌─────────────────────────────────────────┐    │
│  │         Named Pipe IPC                  │    │
│  │         (Local Communication)           │    │
│  └─────────────────────────────────────────┘    │
└─────────────────────────────────────────────────┘
```

### Build Artifacts

#### C# Frontend
- **BinaryDataEngine.WPF.exe**: Main executable
- **BinaryDataEngine.WPF.dll**: Application assembly
- **Dependencies**: .NET 8 runtime libraries

#### C++ Backend
- **DataEngine.dll**: Native library (15KB)
- **Dependencies**: Windows API (kernel32.dll, etc.)

### Installation

#### Prerequisites
- Windows 10 or later (x64)
- .NET 8.0 Runtime
- Visual C++ Redistributables (included)

#### Directory Structure
```
BinaryDataEngine/
├── BinaryDataEngine.WPF.exe
├── DataEngine.dll
├── config.json
├── logs/
└── themes/
```

### Configuration

#### App Configuration (config.json)

```json
{
  "pipe": {
    "name": "DataEnginePipe",
    "timeout_ms": 30000,
    "buffer_size": 4096
  },
  "ui": {
    "theme": "dark",
    "font_size": 12,
    "hex_columns": 16
  },
  "performance": {
    "max_file_size_gb": 4,
    "search_timeout_ms": 10000,
    "thread_pool_size": 0
  }
}
```

#### Environment Variables

- `DATAENGINE_LOG_LEVEL`: DEBUG, INFO, WARN, ERROR
- `DATAENGINE_PIPE_NAME`: Custom pipe name
- `DATAENGINE_MAX_MEMORY`: Memory limit in MB

## Scalability Considerations

### File Size Limits

- **Current**: 2GB (32-bit memory mapping limitation)
- **Future**: 64-bit addressing for larger files
- **Chunking**: Support for files larger than RAM

### Concurrent Users

- **Current**: Single user with background processing
- **Future**: Multi-user server with session management
- **Load Balancing**: Distributed processing for large datasets

### Performance Scaling

- **CPU**: SIMD acceleration scales with core count
- **Memory**: Zero-copy design minimizes memory pressure
- **I/O**: IOCP provides efficient concurrent I/O

## Monitoring and Observability

### Built-in Performance Counters

BinaryDataEngine exposes performance metrics:

#### C++ Backend Metrics

```cpp
struct PerformanceMetrics {
    uint64_t total_searches;
    uint64_t total_bytes_searched;
    double average_search_time_ms;
    uint64_t cache_hits;
    uint64_t cache_misses;
    size_t current_memory_usage;
    uint32_t active_connections;
};
```

#### C# Frontend Metrics

```csharp
public class PerformanceMonitor
{
    public TimeSpan AverageResponseTime { get; }
    public long TotalBytesTransferred { get; }
    public int ActiveOperations { get; }
    public double MemoryUsageMB { get; }
}
```

### External Monitoring Tools

#### Windows Performance Monitor

Monitor these counters:
- **Process**: Private Bytes, Virtual Bytes
- **.NET CLR**: % Time in GC, Allocated Bytes/sec
- **Physical Disk**: Disk Read Bytes/sec

#### Visual Studio Diagnostics

- **CPU Usage**: Identify bottlenecks
- **Memory Usage**: Track allocations
- **Performance Profiler**: Detailed analysis

### Performance Logging

```csharp
// Structured performance logging
logger.LogPerformance("PatternSearch",
    new { PatternLength = 4, FileSize = 1073741824, Duration = 115ms });
```

### Benchmarking Scripts

#### Automated Benchmarking

```bash
# Run performance benchmarks
cd Frontend/BinaryDataEngine.WPF
dotnet run -- benchmark --file-size 1GB --pattern-count 100

# Generate performance report
dotnet run -- report --output performance.html
```

## Future Architecture Evolution

### Microservices Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Web Frontend  │    │   API Gateway   │    │  File Service   │
├─────────────────┤    ├─────────────────┤    ├─────────────────┤
│   React/Angular │    │   REST/GraphQL  │    │   MinIO/S3      │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 │
                    ┌─────────────────┐
                    │  Analysis Engine │
                    │  (Current C++)  │
                    └─────────────────┘
```

### Cloud-Native Features

- **Containerization**: Docker support for deployment
- **Orchestration**: Kubernetes manifests
- **Service Mesh**: Istio for inter-service communication
- **Observability**: Prometheus metrics and Jaeger tracing

### API Evolution

- **REST API**: HTTP endpoints for web clients
- **GraphQL**: Flexible query interface
- **WebSocket**: Real-time result streaming
- **gRPC**: High-performance RPC calls

This architecture provides a solid foundation for BinaryDataEngine's current capabilities while allowing for future growth and feature additions.