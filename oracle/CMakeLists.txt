cmake_minimum_required(VERSION 3.20)

# The modular C oracle: the reference toolchain built from per-module C files
# (split from upstream/src by oracle/split.cs) plus the Inform 6 sources.
# Compiler flags follow upstream's makefiles for the linux platform.
project(quiddity_oracle C)

set(UPSTREAM_SRC ${CMAKE_CURRENT_SOURCE_DIR}/../upstream/src)

set(ORACLE_DEFINITIONS _POSIX_C_SOURCE=200112L _DEFAULT_SOURCE PLATFORM_LINUX)
set(MANY_WARNINGS
  -Wall -Wextra -Wno-unknown-warning-option -Wno-declaration-after-statement
  -Wno-deprecated-non-prototype -Wno-unused-but-set-variable -Wno-unused-parameter)
set(FEWER_WARNINGS
  -Wno-constant-conversion -Wno-dangling-else -Wno-format -Wno-implicit-int -Wno-pointer-sign)

find_package(Threads REQUIRED)

# One executable per tool, from the module files in the tool's directory.
foreach(tool inform7 inter inbuild inblorb)
  file(GLOB sources CONFIGURE_DEPENDS ${CMAKE_CURRENT_SOURCE_DIR}/${tool}/*.c)
  add_executable(${tool} ${sources})
  target_include_directories(${tool} PRIVATE ${CMAKE_CURRENT_SOURCE_DIR}/${tool})
  target_compile_definitions(${tool} PRIVATE ${ORACLE_DEFINITIONS})
  target_compile_options(${tool} PRIVATE -std=c11 -g ${MANY_WARNINGS})
  target_link_libraries(${tool} PRIVATE m Threads::Threads)
endforeach()

# Inform 6 is plain C and is built directly from the snapshot.
file(GLOB inform6_sources CONFIGURE_DEPENDS ${UPSTREAM_SRC}/inform6/*.c)
add_executable(inform6 ${inform6_sources})
target_compile_definitions(inform6 PRIVATE ${ORACLE_DEFINITIONS} LINUX)
target_compile_options(inform6 PRIVATE -std=c99 -g ${FEWER_WARNINGS})
target_link_libraries(inform6 PRIVATE m Threads::Threads)
