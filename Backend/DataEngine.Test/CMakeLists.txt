cmake_minimum_required(VERSION 3.20)
project(DataEngineTest LANGUAGES CXX)
set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

include(FetchContent)
FetchContent_Declare(
    googletest
    GIT_REPOSITORY https://github.com/google/googletest.git
    GIT_TAG v1.14.0
)
set(gtest_force_shared_crt ON CACHE BOOL "" FORCE)
FetchContent_MakeAvailable(googletest)

include_directories(../DataEngine.DLL/exports)
include_directories(../DataEngine.DLL/src)

add_subdirectory(../DataEngine.DLL ${CMAKE_CURRENT_BINARY_DIR}/DataEngine)

add_executable(DataEngineTest
    test_aob_search.cpp
    test_memory_map.cpp
    test_memory_mapping.cpp
    test_error_handler.cpp
    test_pipe_server.cpp
)

if(MSVC)
    target_compile_options(DataEngineTest PRIVATE /W4 $<$<CONFIG:Release>:/O2>)
else()
    target_compile_options(DataEngineTest PRIVATE -Wall -Wextra $<$<CONFIG:Release>:-O2>)
endif()

target_link_libraries(DataEngineTest PRIVATE DataEngine GTest::gtest_main)

include(GoogleTest)
gtest_discover_tests(DataEngineTest)
