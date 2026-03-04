# API Reference

This document provides comprehensive API documentation for BinaryDataEngine.

## Table of Contents

- [C++ Backend API](#c-backend-api)
  - [DataEngine Exports](#dataengine-exports)
  - [Error Codes](#error-codes)
- [C# Frontend API](#c-frontend-api)
  - [PipeClientService](#pipeclientservice)
  - [ViewModels](#viewmodels)
- [IPC Protocol](#ipc-protocol)
  - [Message Format](#message-format)
  - [Commands](#commands)

## C++ Backend API

### DataEngine Exports

The C++ backend exposes the following functions through `DataEngine.dll`:

#### Memory Operations

```cpp
/**
 * @brief Maps a file to memory for zero-copy access
 * @param filePath Null-terminated UTF-8 string path to file
 * @return Memory map handle (void*) or nullptr on failure
 */
extern "C" __declspec(dllexport) void* MapFileToMemory(const char* filePath);

/**
 * @brief Releases a memory mapping
 * @param handle Memory map handle returned by MapFileToMemory
 */
extern "C" __declspec(dllexport) void ReleaseMemoryMap(void* handle);

/**
 * @brief Gets the size of a memory mapping
 * @param handle Memory map handle
 * @return Size in bytes, or 0 on error
 */
extern "C" __declspec(dllexport) size_t GetMemoryMapSize(void* handle);

/**
 * @brief Gets pointer to memory mapping data
 * @param handle Memory map handle
 * @return Pointer to data, or nullptr on error
 */
extern "C" __declspec(dllexport) const unsigned char* GetMemoryMapData(void* handle);
```

#### Shared Memory Operations

```cpp
/**
 * @brief Creates a shared memory block
 * @param name Null-terminated UTF-8 string name for shared memory
 * @param size Size of shared memory block in bytes
 * @return Shared memory handle (void*) or nullptr on failure
 */
extern "C" __declspec(dllexport) void* CreateSharedMemory(const char* name, size_t size);

/**
 * @brief Opens an existing shared memory block
 * @param name Null-terminated UTF-8 string name for shared memory
 * @return Shared memory handle (void*) or nullptr on failure
 */
extern "C" __declspec(dllexport) void* OpenSharedMemory(const char* name);

/**
 * @brief Closes a shared memory handle
 * @param handle Shared memory handle
 */
extern "C" __declspec(dllexport) void CloseSharedMemory(void* handle);

/**
 * @brief Gets pointer to shared memory data
 * @param handle Shared memory handle
 * @return Pointer to data, or nullptr on error
 */
extern "C" __declspec(dllexport) unsigned char* GetSharedMemoryData(void* handle);
```

#### Pattern Search Operations

```cpp
/**
 * @brief Searches for an array-of-bytes pattern in memory
 * @param data Pointer to data to search in
 * @param dataSize Size of data in bytes
 * @param pattern Pointer to pattern bytes
 * @param patternSize Size of pattern in bytes
 * @param mask Pointer to mask bytes (0 = wildcard, non-zero = must match)
 * @param maskSize Size of mask (must equal patternSize)
 * @return Offset of first match, or -1 if not found
 */
extern "C" __declspec(dllexport) long long SearchAOBPattern(
    const unsigned char* data, size_t dataSize,
    const unsigned char* pattern, size_t patternSize,
    const unsigned char* mask, size_t maskSize);
```

### Error Codes

All functions return error codes through the IPC layer. The following error codes are defined:

| Code | Name | Description |
|------|------|-------------|
| 0x00000000 | SUCCESS | Operation completed successfully |
| 0x80000001 | INVALID_FILE | File path is invalid or inaccessible |
| 0x80000002 | FILE_NOT_FOUND | Specified file does not exist |
| 0x80000003 | ACCESS_DENIED | Insufficient permissions to access file |
| 0x80000004 | OUT_OF_MEMORY | Memory allocation failed |
| 0x80000005 | INVALID_PATTERN | Pattern or mask is invalid |
| 0x80000006 | PIPE_ERROR | IPC pipe communication error |
| 0x80000007 | TIMEOUT | Operation timed out |
| 0x80000008 | UNKNOWN_ERROR | Unexpected error occurred |

## C# Frontend API

### PipeClientService

The main service for communicating with the C++ backend.

```csharp
public class PipeClientService : IDisposable
{
    /// <summary>
    /// Initializes a new instance of PipeClientService
    /// </summary>
    public PipeClientService();

    /// <summary>
    /// Connects to the backend pipe server
    /// </summary>
    public Task ConnectAsync();

    /// <summary>
    /// Disconnects from the backend
    /// </summary>
    public Task DisconnectAsync();

    /// <summary>
    /// Searches for a pattern in the currently mapped file
    /// </summary>
    /// <param name="pattern">Pattern bytes to search for</param>
    /// <param name="mask">Mask bytes (null = no wildcards)</param>
    /// <returns>Search result with offset and timing</returns>
    public Task<SearchResult> SearchPatternAsync(byte[] pattern, byte[] mask = null);

    /// <summary>
    /// Maps a file to memory
    /// </summary>
    /// <param name="filePath">Path to file to map</param>
    /// <returns>True if successful</returns>
    public Task<bool> MapFileAsync(string filePath);

    /// <summary>
    /// Gets the size of the currently mapped file
    /// </summary>
    public long MappedFileSize { get; }

    /// <summary>
    /// Event raised when connection status changes
    /// </summary>
    public event EventHandler<bool> ConnectionStatusChanged;

    /// <summary>
    /// Event raised when an error occurs
    /// </summary>
    public event EventHandler<Exception> ErrorOccurred;
}
```

### ViewModels

#### MainViewModel

```csharp
public class MainViewModel : INotifyPropertyChanged
{
    /// <summary>
    /// Command to open a file for analysis
    /// </summary>
    public ICommand OpenFileCommand { get; }

    /// <summary>
    /// Command to perform pattern search
    /// </summary>
    public ICommand SearchCommand { get; }

    /// <summary>
    /// Currently selected file path
    /// </summary>
    public string SelectedFilePath { get; set; }

    /// <summary>
    /// Search pattern as hex string
    /// </summary>
    public string SearchPattern { get; set; }

    /// <summary>
    /// Search mask as hex string (optional)
    /// </summary>
    public string SearchMask { get; set; }

    /// <summary>
    /// Current status message
    /// </summary>
    public string StatusMessage { get; set; }

    /// <summary>
    /// Is operation in progress
    /// </summary>
    public bool IsBusy { get; set; }
}
```

#### HexEditorViewModel

```csharp
public class HexEditorViewModel : INotifyPropertyChanged
{
    /// <summary>
    /// Hex dump lines for display
    /// </summary>
    public ObservableCollection<HexLine> HexLines { get; }

    /// <summary>
    /// Currently selected offset
    /// </summary>
    public long SelectedOffset { get; set; }

    /// <summary>
    /// Loads data for hex display
    /// </summary>
    /// <param name="data">Data to display</param>
    /// <param name="offset">Starting offset</param>
    public void LoadData(byte[] data, long offset);

    /// <summary>
    /// Highlights a pattern match
    /// </summary>
    /// <param name="offset">Match offset</param>
    /// <param name="length">Match length</param>
    public void HighlightMatch(long offset, int length);
}
```

## IPC Protocol

### Message Format

All IPC communication uses JSON with the following structure:

```json
{
  "id": "unique-request-id",
  "cmd": "COMMAND_NAME",
  "params": {
    "param1": "value1",
    "param2": 42
  }
}
```

Response format:

```json
{
  "id": "matching-request-id",
  "status": "OK",
  "result": {
    "data": "result data"
  }
}
```

### Commands

#### MAP_FILE

Maps a file to memory for analysis.

**Request:**
```json
{
  "id": "req-001",
  "cmd": "MAP_FILE",
  "params": {
    "path": "C:\\data\\file.bin"
  }
}
```

**Response:**
```json
{
  "id": "req-001",
  "status": "OK",
  "result": {
    "size": 1048576,
    "handle": "file_handle_123"
  }
}
```

#### SEARCH_AOB

Searches for an Array-of-Bytes pattern.

**Request:**
```json
{
  "id": "req-002",
  "cmd": "SEARCH_AOB",
  "params": {
    "pattern": [72, 139, 0, 0, 0, 0],
    "mask": [255, 255, 0, 0, 0, 0]
  }
}
```

**Response:**
```json
{
  "id": "req-002",
  "status": "OK",
  "result": {
    "matches": [
      {
        "offset": 139264,
        "length": 6
      }
    ],
    "elapsed_us": 847
  }
}
```

## Error Handling

### Exception Types

The C# frontend defines specific exception types:

```csharp
/// <summary>
/// Base exception for DataEngine operations
/// </summary>
public class DataEngineException : Exception
{
    public int ErrorCode { get; }
}

/// <summary>
/// File access related exceptions
/// </summary>
public class FileAccessException : DataEngineException { }

/// <summary>
/// Pattern search related exceptions
/// </summary>
public class PatternException : DataEngineException { }

/// <summary>
/// IPC pipe communication exceptions
/// </summary>
public class PipeException : DataEngineException { }

/// <summary>
/// Timeout exceptions
/// </summary>
public class TimeoutException : DataEngineException { }

/// <summary>
/// Out of memory exceptions
/// </summary>
public class OutOfMemoryException : DataEngineException { }
```

### Error Code Mapping

Error codes are mapped from C++ HRESULT values to C# exceptions:

| HRESULT | C# Exception | Description |
|---------|--------------|-------------|
| 0x80000001 | FileAccessException | Invalid file access |
| 0x80000002 | FileAccessException | File not found |
| 0x80000003 | FileAccessException | Access denied |
| 0x80000004 | OutOfMemoryException | Memory allocation failed |
| 0x80000005 | PatternException | Invalid pattern |
| 0x80000006 | PipeException | Pipe communication error |
| 0x80000007 | TimeoutException | Operation timeout |
| 0x80000008 | DataEngineException | Unknown error |

## Performance Considerations

### Memory Usage

- Memory mapping uses zero-copy access
- Shared memory blocks are double-buffered
- File data is not loaded into managed memory

### Threading

- All IPC operations are asynchronous
- UI thread is never blocked
- Background processing uses Task-based concurrency

### Scalability

- IOCP server supports 1000+ concurrent clients
- Memory mapping scales to 2GB+ files
- SIMD acceleration for pattern matching

## Examples

### Basic File Mapping and Search

```csharp
using var client = new PipeClientService();
await client.ConnectAsync();

// Map a file
await client.MapFileAsync(@"C:\data\large_file.bin");

// Search for a pattern
var pattern = new byte[] { 0x48, 0x8B, 0x00 }; // mov rax, [rax]
var result = await client.SearchPatternAsync(pattern);

if (result.Offset >= 0)
{
    Console.WriteLine($"Pattern found at offset: 0x{result.Offset:X}");
}
```

### Advanced Pattern Search with Wildcards

```csharp
// Search for mov rax, [register] with wildcard
var pattern = new byte[] { 0x48, 0x8B, 0x00 }; // mov rax, [rax]
var mask = new byte[] { 0xFF, 0xFF, 0x00 };    // ?? means wildcard

var result = await client.SearchPatternAsync(pattern, mask);
```

See [IPC Protocol](IPC_PROTOCOL.md) for detailed message formats and [Error Handling](../../guides/ERROR_HANDLING.md) for comprehensive error management.