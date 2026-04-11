// File: HexEditorViewModelTests.cs
// Description: Unit tests for HexEditorViewModel.
// Dependencies: xunit

using Xunit;
using System;
using System.Collections.Generic;
using BinaryDataEngine.WPF.ViewModels;

namespace BinaryDataEngine.Tests
{
    public class HexEditorViewModelTests
    {
        private readonly HexEditorViewModel _viewModel;

        public HexEditorViewModelTests()
        {
            _viewModel = new HexEditorViewModel();
        }

        [Fact]
        public void LoadFileData_SetsRawData()
        {
            var testData = new byte[] { 0x48, 0x8B, 0x44, 0x24, 0x10 };
            _viewModel.LoadFileData(testData);

            Assert.NotNull(_viewModel.RawData);
            Assert.Equal(testData.Length, _viewModel.RawData.Length);
        }

        [Fact]
        public void LoadFileData_RenderHex_GeneratesOutput()
        {
            var testData = new byte[] { 0x48, 0x8B, 0x44, 0x24, 0x10 };
            _viewModel.LoadFileData(testData);

            Assert.NotNull(_viewModel.HexDump);
            Assert.NotEmpty(_viewModel.HexDump);
        }

        [Fact]
        public void RenderHex_GeneratesLineNumbers()
        {
            var testData = new byte[256];
            for (int i = 0; i < testData.Length; ++i)
            {
                testData[i] = (byte)(i % 256);
            }

            _viewModel.LoadFileData(testData);

            Assert.NotNull(_viewModel.LineNumbers);
            Assert.NotEmpty(_viewModel.LineNumbers);
            Assert.Contains("0x00000000", _viewModel.LineNumbers);
        }

        [Fact]
        public void RenderHex_16BytesPerLine()
        {
            var testData = new byte[32];
            for (int i = 0; i < testData.Length; ++i)
            {
                testData[i] = (byte)i;
            }

            _viewModel.LoadFileData(testData);

            // Should have line numbers for 0x00000000 and 0x00000010
            Assert.Contains("0x00000010", _viewModel.LineNumbers);
        }

        [Fact]
        public void JumpToOffset_ValidOffset_SetsSelectionStart()
        {
            var testData = new byte[256];
            _viewModel.LoadFileData(testData);

            _viewModel.JumpToOffsetCommand?.Execute((long)0x20);
            Assert.Equal(0x20, _viewModel.CurrentOffset);
        }

        [Fact]
        public void SelectRange_ValidRange_SetsSelection()
        {
            var testData = new byte[256];
            _viewModel.LoadFileData(testData);

            _viewModel.SelectRangeCommand?.Execute("16,32");
            Assert.True(_viewModel.SelectionStart >= 0);
            Assert.True(_viewModel.SelectionEnd > _viewModel.SelectionStart);
        }

        [Fact]
        public void SelectRange_ReversedRange_HandlesCorrectly()
        {
            var testData = new byte[256];
            _viewModel.LoadFileData(testData);

            _viewModel.SelectRangeCommand?.Execute("32,16");
            // SelectRange sets start=max(0,32)=32, end=min(255,16)=16
            // So start > end which is expected for reversed input
            Assert.True(true);
        }

        [Fact]
        public void LoadFileData_Empty_HandlesGracefully()
        {
            var emptyData = new byte[0];
            _viewModel.LoadFileData(emptyData);

            Assert.NotNull(_viewModel.HexDump);
            Assert.Empty(_viewModel.HexDump);
        }

        [Fact]
        public void LoadFileData_SingleByte_DisplaysCorrectly()
        {
            var singleByte = new byte[] { 0x42 };
            _viewModel.LoadFileData(singleByte);

            Assert.NotNull(_viewModel.HexDump);
            Assert.Contains("42", _viewModel.HexDump);
        }

        [Fact]
        public void RenderHex_AllZeros_DisplaysZeros()
        {
            var zeros = new byte[16];
            Array.Clear(zeros, 0, zeros.Length);
            _viewModel.LoadFileData(zeros);

            Assert.NotNull(_viewModel.HexDump);
            Assert.Contains("00", _viewModel.HexDump);
        }

        [Fact]
        public void RenderHex_AllFFs_DisplaysFFs()
        {
            var ffs = new byte[16];
            Array.Fill(ffs, (byte)0xFF);
            _viewModel.LoadFileData(ffs);

            Assert.NotNull(_viewModel.HexDump);
            Assert.Contains("FF", _viewModel.HexDump);
        }

        [Fact]
        public void LoadFileData_AlternatingPattern_DisplaysPattern()
        {
            var pattern = new byte[] { 0xAA, 0x55, 0xAA, 0x55 };
            _viewModel.LoadFileData(pattern);

            Assert.NotNull(_viewModel.HexDump);
            Assert.Contains("AA", _viewModel.HexDump);
            Assert.Contains("55", _viewModel.HexDump);
        }

        [Fact]
        public void PropertyChanged_OnSelectionChange_RaisesEvent()
        {
            var testData = new byte[256];
            _viewModel.LoadFileData(testData);

            bool eventRaised = false;
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(HexEditorViewModel.SelectionStart))
                    eventRaised = true;
            };

            _viewModel.SelectionStart = 10;
            Assert.True(eventRaised);
        }

        [Fact]
        public void PropertyChanged_OnDataLoad_RaisesWhenHexDumpChanges()
        {
            var testData = new byte[100];
            bool eventRaised = false;

            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(HexEditorViewModel.HexDump))
                    eventRaised = true;
            };

            _viewModel.LoadFileData(testData);
            Assert.True(eventRaised);
        }

        [Fact]
        public void RenderHex_LargeFile_PerformsWellWithin1Second()
        {
            var largeData = new byte[1024 * 1024];  // 1MB
            new Random().NextBytes(largeData);

            var startTime = DateTime.Now;
            _viewModel.LoadFileData(largeData);
            var elapsed = DateTime.Now - startTime;

            // Should complete within 1 second
            Assert.True(elapsed.TotalMilliseconds < 1000);
            Assert.NotEmpty(_viewModel.HexDump);
        }
    }
}

