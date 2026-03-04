// File: SearchResult.cs
// Description: Represents a single result from an AOB search.
// Dependencies: none
// Performance: Simple struct-like class.
namespace BinaryDataEngine.WPF.Models
{
    public class SearchResult
    {
        public long Offset { get; set; }
        public long ElapsedUs { get; set; }
    }
}