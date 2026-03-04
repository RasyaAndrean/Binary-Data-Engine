// File: MemoryMapService.cs
// Description: Helper to open and manage read-only memory mapped files in managed code.
// Dependencies: System.IO.MemoryMappedFiles
// Performance: Low overhead; maps directly to OS page cache.
using System;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace BinaryDataEngine.WPF.Services
{
    public class MemoryMapService
    {
        public MemoryMappedViewAccessor? Accessor { get; private set; }
        public MemoryMappedFile? File { get; private set; }

        // native handle when using DataEngine.dll path
        private IntPtr _nativeHandle;
        private IntPtr _nativePtr;
        private UIntPtr _nativeSize;

        public bool Map(string path)
        {
            try
            {
                File = MemoryMappedFile.CreateFromFile(path, System.IO.FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
                Accessor = File.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool MapNative(string path)
        {
            return DataEngineInterop.MapFileToMemory(path, out _nativeHandle, out _nativePtr, out _nativeSize);
        }

        public void Release()
        {
            Accessor?.Dispose();
            File?.Dispose();
            Accessor = null;
            File = null;
            if (_nativeHandle != IntPtr.Zero)
            {
                DataEngineInterop.ReleaseMemoryMap(_nativeHandle, _nativePtr);
                _nativeHandle = IntPtr.Zero;
                _nativePtr = IntPtr.Zero;
                _nativeSize = UIntPtr.Zero;
            }
        }
    }
}