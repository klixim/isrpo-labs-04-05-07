cmake_minimum_required(VERSION 3.20)
project(FaceDetection LANGUAGES CXX)

find_package(OpenCV 4 REQUIRED COMPONENTS core imgproc imgcodecs objdetect highgui)
add_executable(face_detection main.cpp)
target_compile_features(face_detection PRIVATE cxx_std_17)
target_link_libraries(face_detection PRIVATE ${OpenCV_LIBS})
