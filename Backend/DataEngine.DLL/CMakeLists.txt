cmake_minimum_required(VERSION 3.20)
project(DataEngine LANGUAGES CXX)
set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_POSITION_INDEPENDENT_CODE ON)

add_library(DataEngine SHARED
    src/DataEngine.cpp
    src/memory_map.cpp
    src/aob_search.cpp
    src/pipe_server.cpp
    src/shared_memory.cpp
    src/ErrorHandler.cpp
    exports/DataEngine.h
)

if(MSVC)
    target_compile_options(DataEngine PRIVATE /W4 $<$<CONFIG:Release>:/O2>)
else()
    target_compile_options(DataEngine PRIVATE -Wall -Wextra $<$<CONFIG:Release>:-O2>)
endif()

target_include_directories(DataEngine
    PUBLIC ${CMAKE_CURRENT_SOURCE_DIR}/exports
    PRIVATE ${CMAKE_CURRENT_SOURCE_DIR}/src
)
