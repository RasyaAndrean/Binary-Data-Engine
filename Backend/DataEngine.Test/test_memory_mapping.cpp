// File: test_memory_mapping.cpp
// Description: Unit tests for file memory mapping functionality.
// Dependencies: gtest, DataEngine.h
#include <gtest/gtest.h>
#include <fstream>
#include <filesystem>
#include "../DataEngine.DLL/exports/DataEngine.h"

namespace fs = std::filesystem;

class MemoryMappingTest : public ::testing::Test
{
protected:
    void SetUp() override
    {
        // Create test file
        test_file = "test_file_mapping.bin";
        std::ofstream ofs(test_file, std::ios::binary);
        for (int i = 0; i < 1024; ++i)
        {
            uint8_t byte = static_cast<uint8_t>(i % 256);
            ofs.write(reinterpret_cast<char*>(&byte), 1);
        }
        ofs.close();
    }

    void TearDown() override
    {
        if (fs::exists(test_file))
        {
            fs::remove(test_file);
        }
    }

    std::string test_file;
};

TEST_F(MemoryMappingTest, MapFileBasic)
{
    HANDLE mapping_handle;
    BYTE* ptr;
    size_t size;

    std::wstring wide_path(test_file.begin(), test_file.end());
    BOOL result = MapFileToMemory(wide_path.c_str(), &mapping_handle, &ptr, &size);

    EXPECT_TRUE(result);
    EXPECT_NE(ptr, nullptr);
    EXPECT_EQ(size, 1024);

    // Verify content
    EXPECT_EQ(ptr[0], 0);
    EXPECT_EQ(ptr[1], 1);
    EXPECT_EQ(ptr[255], 255);

    ReleaseMemoryMap(mapping_handle, ptr);
}

TEST_F(MemoryMappingTest, MapFileNonExistent)
{
    HANDLE mapping_handle;
    BYTE* ptr;
    size_t size;

    BOOL result = MapFileToMemory(L"nonexistent_file_xyz.bin", &mapping_handle, &ptr, &size);
    EXPECT_FALSE(result);
}

TEST_F(MemoryMappingTest, MapFileEmptyFile)
{
    std::string empty_file = "empty_test_file.bin";
    std::ofstream ofs(empty_file, std::ios::binary);
    ofs.close();

    HANDLE mapping_handle;
    BYTE* ptr;
    size_t size;

    std::wstring wide_path(empty_file.begin(), empty_file.end());
    BOOL result = MapFileToMemory(wide_path.c_str(), &mapping_handle, &ptr, &size);

    // Empty file should fail or return 0 size
    if (result)
    {
        EXPECT_EQ(size, 0);
        if (ptr)
        {
            ReleaseMemoryMap(mapping_handle, ptr);
        }
    }

    fs::remove(empty_file);
}

TEST_F(MemoryMappingTest, ReleaseMemoryMapAfterMapping)
{
    HANDLE mapping_handle;
    BYTE* ptr;
    size_t size;

    std::wstring wide_path(test_file.begin(), test_file.end());
    MapFileToMemory(wide_path.c_str(), &mapping_handle, &ptr, &size);

    // Should not throw or crash
    ReleaseMemoryMap(mapping_handle, ptr);

    // File should remain intact
    EXPECT_TRUE(fs::exists(test_file));
}

TEST_F(MemoryMappingTest, MapMultipleFiles)
{
    std::string file1 = "test_file1.bin";
    std::string file2 = "test_file2.bin";

    // Create file1
    std::ofstream ofs1(file1, std::ios::binary);
    ofs1.write("file1", 5);
    ofs1.close();

    // Create file2
    std::ofstream ofs2(file2, std::ios::binary);
    ofs2.write("file2", 5);
    ofs2.close();

    HANDLE h1, h2;
    BYTE *ptr1, *ptr2;
    size_t size1, size2;

    std::wstring wide1(file1.begin(), file1.end());
    std::wstring wide2(file2.begin(), file2.end());

    MapFileToMemory(wide1.c_str(), &h1, &ptr1, &size1);
    MapFileToMemory(wide2.c_str(), &h2, &ptr2, &size2);

    EXPECT_EQ(size1, 5);
    EXPECT_EQ(size2, 5);
    EXPECT_EQ(std::string(reinterpret_cast<char*>(ptr1), 5), "file1");
    EXPECT_EQ(std::string(reinterpret_cast<char*>(ptr2), 5), "file2");

    ReleaseMemoryMap(h1, ptr1);
    ReleaseMemoryMap(h2, ptr2);

    fs::remove(file1);
    fs::remove(file2);
}

TEST_F(MemoryMappingTest, LargeFileMapping)
{
    std::string large_file = "large_test_file.bin";

    // Create a 10MB file
    {
        std::ofstream ofs(large_file, std::ios::binary);
        for (size_t i = 0; i < 10 * 1024 * 1024; ++i)
        {
            uint8_t byte = static_cast<uint8_t>(i % 256);
            ofs.write(reinterpret_cast<char*>(&byte), 1);
        }
        ofs.close();
    }

    HANDLE mapping_handle;
    BYTE* ptr;
    size_t size;

    std::wstring wide_path(large_file.begin(), large_file.end());
    BOOL result = MapFileToMemory(wide_path.c_str(), &mapping_handle, &ptr, &size);

    EXPECT_TRUE(result);
    EXPECT_EQ(size, 10 * 1024 * 1024);

    // Verify scattered locations
    EXPECT_EQ(ptr[0], 0);
    EXPECT_EQ(ptr[256], 0);
    EXPECT_EQ(ptr[1024 * 100], 0);  // 100KB offset

    ReleaseMemoryMap(mapping_handle, ptr);
    fs::remove(large_file);
}
