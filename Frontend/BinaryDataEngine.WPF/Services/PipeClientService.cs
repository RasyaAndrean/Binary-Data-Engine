// File: PipeClientService.cs
// Description: Asynchronous named pipe client wrapper with error code handling.
// Dependencies: System.IO.Pipes, System.Text.Json, System.Threading.Channels, System.IO
// Performance: Uses asynchronous I/O to avoid blocking UI threads.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using BinaryDataEngine.WPF.Models;
using BinaryDataEngine.WPF.Exceptions;

namespace BinaryDataEngine.WPF.Services
{
    /// <summary>
    /// Client for communicating with DataEngine DLL via named pipes.
    /// Handles JSON serialization/deserialization and error code mapping.
    /// </summary>
    public class PipeClientService : IDisposable
    {
        private readonly string _pipeName;
        private NamedPipeClientStream? _pipe;
        private readonly Channel<PipeResponse> _responses = Channel.CreateUnbounded<PipeResponse>();
        private bool _connected = false;
        private int _nextCommandId = 1;

        public PipeClientService(string pipeName)
        {
            _pipeName = pipeName;
        }

        /// <summary>
        /// Connects to the named pipe server.
        /// </summary>
        public async Task<bool> ConnectAsync(int timeoutMs = 1000)
        {
            try
            {
                _pipe = new NamedPipeClientStream(".", _pipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
                _pipe.ConnectAsync(timeoutMs).Wait(timeoutMs);
                _connected = true;
                _ = ReadLoopAsync();
                return true;
            }
            catch
            {
                _connected = false;
                return false;
            }
        }

        /// <summary>
        /// Sends a command to the DataEngine and waits for response.
        /// Throws DataEngineException if error code is returned.
        /// </summary>
        public async Task<PipeResponse> SendCommandAsync(PipeRequest request)
        {
            if (!_connected || _pipe == null)
            {
                throw new InvalidOperationException("Pipe not connected");
            }

            request.CommandId = _nextCommandId++;

            try
            {
                var json = JsonSerializer.Serialize(request);
                var buffer = Encoding.UTF8.GetBytes(json + "\n");
                await _pipe.WriteAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                await _pipe.FlushAsync().ConfigureAwait(false);

                // Wait for response with matching command ID
                return await WaitForResponseAsync(request.CommandId).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new DataEnginePipeException($"Failed to send command: {ex.Message}", 0x80000006);
            }
        }

        /// <summary>
        /// Waits for a response with the specified command ID.
        /// Throws DataEngineException if error code is present in response.
        /// </summary>
        private async Task<PipeResponse> WaitForResponseAsync(int commandId, int timeoutMs = 5000)
        {
            var startTime = DateTime.UtcNow;
            await foreach (var response in _responses.Reader.ReadAllAsync().ConfigureAwait(false))
            {
                if (response.CommandId == commandId)
                {
                    // Check for errors and throw appropriate exception
                    if (response.IsError)
                    {
                        ErrorMapper.ThrowIfError(response.ErrorCode);
                    }

                    return response;
                }

                // Timeout check
                if ((DateTime.UtcNow - startTime).TotalMilliseconds > timeoutMs)
                {
                    throw new DataEnginePipeException("Response timeout", 0x80000006);
                }
            }

            throw new DataEnginePipeException("Response stream ended", 0x80000006);
        }

        /// <summary>
        /// Background loop that reads responses from the pipe.
        /// </summary>
        private async Task ReadLoopAsync()
        {
            try
            {
                using var reader = new StreamReader(_pipe);
                string? line;
                while ((line = await reader.ReadLineAsync().ConfigureAwait(false)) != null)
                {
                    try
                    {
                        var response = JsonSerializer.Deserialize<PipeResponse>(line);
                        if (response != null)
                        {
                            await _responses.Writer.WriteAsync(response).ConfigureAwait(false);
                        }
                    }
                    catch
                    {
                        // Log parse errors silently
                    }
                }
            }
            catch
            {
                // Connection closed by server
            }
            finally
            {
                _responses.Writer.TryComplete();
            }
        }

        public void Dispose()
        {
            _pipe?.Dispose();
            _responses.Writer.TryComplete();
            _connected = false;
        }
    }
}
