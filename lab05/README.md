# Лабораторная № 5

Исходники трёх проектов: библиотека комплексных чисел (A-Complex), обнаружение лица (B-FaceDetection) и пакет NuGet (C-NuGet).

- CMake: `cmake -S A-Complex -B build/A`, затем `cmake --build build/A --config Release`.
- OpenCV: собрать OpenCV 4.x с модулями core, imgproc, imgcodecs, objdetect, highgui. Указать установленный OpenCVConfig.cmake в OpenCV_DIR при генерации B-FaceDetection. Приложение принимает путь к изображению, каскаду и выходному PNG.
- NuGet: `dotnet pack C-NuGet/StudyLog -c Release -o build/feed`, затем `dotnet restore C-NuGet/Demo --source build/feed` и `dotnet run --project C-NuGet/Demo --no-restore`.

Тестовый снимок NASA Эйлин Коллинз взят из [scikit-image](https://scikit-image.org/docs/stable/api/skimage.data.html#skimage.data.astronaut). Каскад Haar входит в OpenCV, его условия распространения приведены в самом XML.
