// File: FileSystemServiceTests.cs
// Description: Unit tests for FileSystemService.
// Dependencies: xunit, Moq


using Xunit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using BinaryDataEngine.WPF.Services;
using BinaryDataEngine.WPF.ViewModels;

namespace BinaryDataEngine.Tests
{
    public class FileSystemServiceTests : IDisposable
    {
        private readonly FileSystemService _service;
        private readonly string _testDirectory;

        public FileSystemServiceTests()
        {
            _service = new FileSystemService();
            _testDirectory = Path.Combine(Path.GetTempPath(), "FileSystemServiceTests_" + Guid.NewGuid().ToString());
            Directory.CreateDirectory(_testDirectory);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }

        [Fact]
        public async Task EnumerateDrivesAsync_ReturnsDrives()
        {
            var drives = await _service.EnumerateDrivesAsync();
            Assert.NotNull(drives);
            Assert.NotEmpty(drives);
        }

        [Fact]
        public async Task PopulateDirectoryAsync_ValidPath_ReturnsSubdirectories()
        {
            // Create test subdirectories
            Directory.CreateDirectory(Path.Combine(_testDirectory, "SubDir1"));
            Directory.CreateDirectory(Path.Combine(_testDirectory, "SubDir2"));

            var root = new FileViewModel
            {
                Path = _testDirectory,
                IsDirectory = true
            };

            await _service.PopulateDirectoryAsync(root);

            Assert.NotNull(root.Children);
            Assert.Equal(2, root.Children.Count);
        }

        [Fact]
        public async Task PopulateDirectoryAsync_EmptyDirectory_ReturnsEmpty()
        {
            var emptyDir = Path.Combine(_testDirectory, "Empty");
            Directory.CreateDirectory(emptyDir);

            var root = new FileViewModel
            {
                Path = emptyDir,
                IsDirectory = true
            };

            await _service.PopulateDirectoryAsync(root);

            Assert.NotNull(root.Children);
            Assert.Empty(root.Children);
        }

        [Fact]
        public async Task PopulateDirectoryAsync_DirectoryDoesNotExist_Handles()
        {
            var nonExistent = Path.Combine(_testDirectory, "NonExistent");

            var root = new FileViewModel
            {
                Path = nonExistent,
                IsDirectory = true
            };

            // Should not throw
            await _service.PopulateDirectoryAsync(root);
        }

        [Fact]
        public async Task PopulateDirectoryAsync_WithFiles_ReturnsBoth()
        {
            // Create subdirectories
            Directory.CreateDirectory(Path.Combine(_testDirectory, "SubDir1"));
            
            // Create files
            File.WriteAllText(Path.Combine(_testDirectory, "File1.txt"), "content");
            File.WriteAllText(Path.Combine(_testDirectory, "File2.bin"), "content");

            var root = new FileViewModel
            {
                Path = _testDirectory,
                IsDirectory = true
            };

            await _service.PopulateDirectoryAsync(root);

            Assert.NotNull(root.Children);
            Assert.True(root.Children.Count >= 3);  // At least 1 dir + 2 files
        }

        [Fact]
        public async Task PopulateDirectoryAsync_NestedStructure_CreatesHierarchy()
        {
            // Create nested structure
            Directory.CreateDirectory(Path.Combine(_testDirectory, "Parent", "Child"));
            Directory.CreateDirectory(Path.Combine(_testDirectory, "Parent", "Child", "GrandChild"));

            var root = new FileViewModel
            {
                Path = Path.Combine(_testDirectory, "Parent"),
                IsDirectory = true
            };

            await _service.PopulateDirectoryAsync(root);

            Assert.NotNull(root.Children);
            Assert.Single(root.Children);  // One "Child" directory
            Assert.True(root.Children[0].IsDirectory);
        }

        [Fact]
        public async Task PopulateDirectoryAsync_PathAccessDenied_Handles()
        {
            // Try accessing a system-protected directory (if available)
            var systemPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers", "etc");

            var root = new FileViewModel
            {
                Path = systemPath,
                IsDirectory = true
            };

            // Should not throw
            await _service.PopulateDirectoryAsync(root);
        }

        [Fact]
        public async Task EnumerateDrivesAsync_CountMatches_SystemDrives()
        {
            var drives = await _service.EnumerateDrivesAsync();
            var systemDrives = DriveInfo.GetDrives();

            Assert.Equal(systemDrives.Length, drives.Count);
        }
    }
}

