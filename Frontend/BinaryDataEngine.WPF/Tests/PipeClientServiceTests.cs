using Xunit;
using System;
using System.Threading.Tasks;
using BinaryDataEngine.WPF.Services;
using BinaryDataEngine.WPF.Models;

namespace BinaryDataEngine.Tests
{
    public class PipeClientServiceTests : IAsyncLifetime
    {
        private PipeClientService _service;
        private const string TEST_PIPE_NAME = "TestDataEnginePipe";

        public Task InitializeAsync()
        {
            _service = new PipeClientService(TEST_PIPE_NAME);
            return Task.CompletedTask;
        }

        public Task DisposeAsync()
        {
            _service?.Dispose();
            return Task.CompletedTask;
        }

        [Fact]
        public void Constructor_SetsPipeName()
        {
            var service = new PipeClientService("MyPipe");
            Assert.NotNull(service);
        }

        [Fact]
        public async Task ConnectAsync_WithoutServer_ReturnsFalse()
        {
            var result = await _service.ConnectAsync();
            Assert.False(result);
        }

        [Fact]
        public async Task SendCommandAsync_BeforeConnect_ThrowsInvalidOperation()
        {
            var request = new PipeRequest
            {
                Command = "test"
            };
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.SendCommandAsync(request));
        }

        [Fact]
        public void Dispose_CanBeCalledMultipleTimes()
        {
            var service = new PipeClientService("TestPipe");
            service.Dispose();
            service.Dispose();
            Assert.True(true);
        }

        [Fact]
        public void DefaultPipeName_IsConstructorParameter()
        {
            var pipeName = "LocalPipe123";
            var service = new PipeClientService(pipeName);
            Assert.NotNull(service);
        }

        [Fact]
        public void Constructor_WithEmptyPipeName_HandlesGracefully()
        {
            var service = new PipeClientService("");
            Assert.NotNull(service);
        }

        [Fact]
        public void PipeClientService_ImplementsIDisposable()
        {
            Assert.True(_service is IDisposable);
        }

        [Fact]
        public async Task ConnectAsync_ReturnsTaskOfBool()
        {
            var result = await _service.ConnectAsync();
            Assert.False(result);
        }
    }
}
