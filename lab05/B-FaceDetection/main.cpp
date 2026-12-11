#include <iostream>
#include <string>
#include <vector>

#include <opencv2/highgui.hpp>
#include <opencv2/imgcodecs.hpp>
#include <opencv2/imgproc.hpp>
#include <opencv2/objdetect.hpp>

int main(int argc, char* argv[]) {
    const bool show = argc == 5 && std::string(argv[4]) == "--show";
    if (argc != 4 && !show) {
        std::cerr << "Usage: face_detection photo cascade.xml result.png [--show]\n";
        return 2;
    }

    try {
        const auto original = cv::imread(argv[1]);
        if (original.empty()) {
            std::cerr << "Cannot read photo: " << argv[1] << '\n';
            return 1;
        }
        cv::CascadeClassifier classifier;
        if (!classifier.load(argv[2])) {
            std::cerr << "Cannot load cascade: " << argv[2] << '\n';
            return 1;
        }

        cv::Mat gray;
        cv::cvtColor(original, gray, cv::COLOR_BGR2GRAY);
        cv::equalizeHist(gray, gray);
        std::vector<cv::Rect> faces;
        classifier.detectMultiScale(gray, faces, 1.1, 5, 0, cv::Size(40, 40));

        auto result = original.clone();
        for (const auto& face : faces) {
            cv::rectangle(result, face, cv::Scalar(0, 255, 0), 3);
            std::cout << "Face: x=" << face.x << ", y=" << face.y
                      << ", width=" << face.width << ", height=" << face.height << '\n';
        }
        if (!cv::imwrite(argv[3], result)) {
            std::cerr << "Cannot save result: " << argv[3] << '\n';
            return 1;
        }
        std::cout << "OpenCV " << CV_VERSION << " | Faces detected: " << faces.size()
                  << "\nSaved: " << argv[3] << std::endl;

        if (show) {
            cv::Mat comparison;
            cv::hconcat(original, result, comparison);
            cv::imshow("Before (left) and after (right) - press any key", comparison);
            cv::waitKey(0);
        }
    } catch (const cv::Exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
    return 0;
}
