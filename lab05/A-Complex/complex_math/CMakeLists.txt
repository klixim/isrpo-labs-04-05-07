add_library(complex_math STATIC complex.cpp complex.hpp)
target_include_directories(complex_math PUBLIC "${CMAKE_CURRENT_SOURCE_DIR}")
target_compile_features(complex_math PUBLIC cxx_std_17)
