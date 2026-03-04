// File: MemoryRegion.cs
// Description: Encapsulates a named memory buffer region.
// Dependencies: none
// Performance: Data holder; minimal logic.
namespace BinaryDataEngine.WPF.Models
{
    public class MemoryRegion
    {
        public string Name { get; set; } = string.Empty;
        public byte[] Buffer { get; set; } = Array.Empty<byte>();
    }
}