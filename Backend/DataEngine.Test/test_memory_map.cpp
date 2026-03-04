// File: test_memory_map.cpp
// Description: Unit tests for MemoryMap helper class.
// Dependencies: gtest, memory_map.hpp, <fstream>
// Performance: simple file creation and mapping.
#include <gtest/gtest.h>
#include "../DataEngine.DLL/src/memory_map.hpp"
#include <fstream>

TEST(MemoryMap, MapAndRead)
{
    const wchar_t* tmp = L"temp_test.bin";
    std::ofstream ofs("temp_test.bin", std::ios::binary);
    ofs << "hello";
    ofs.close();
    MemoryMap m;
    ASSERT_NO_THROW(m.open(tmp));
    EXPECT_NE(m.data(), nullptr);
    m.close();
    remove("temp_test.bin");
}