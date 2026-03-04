cmake_minimum_required(VERSION 3.28)
project(DataEngineTest LANGUAGES CXX)
set(CMAKE_CXX_STANDARD 20)

find_package(GTest REQUIRED)
include_directories(${GTEST_INCLUDE_DIRS})
include_directories(../DataEngine.DLL/exports)
include_directories(../DataEngine.DLL/includes)

# build the DataEngine library as part of tests
add_subdirectory(../DataEngine.DLL ${CMAKE_CURRENT_BINARY_DIR}/DataEngine)

add_executable(DataEngineTest
    test_aob_search.cpp
    test_memory_mapping.cpp
    test_error_handler.cpp
    test_pipe_server.cpp
)

target_compile_options(DataEngineTest PRIVATE /O2 /arch:AVX2)
target_link_libraries(DataEngineTest PRIVATE DataEngine GTest::GTest GTest::Main)
