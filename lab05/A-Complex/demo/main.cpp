#include "complex.hpp"

#include <cmath>
#include <iostream>
#include <stdexcept>

namespace {
bool check(const char* label, lab5::Complex actual, lab5::Complex expected) {
    const auto passed = std::abs(actual.real - expected.real) < 1e-10
        && std::abs(actual.imag - expected.imag) < 1e-10;
    std::cout << label << " = " << actual.real
              << (actual.imag < 0 ? " - " : " + ") << std::abs(actual.imag)
              << "i [" << (passed ? "OK" : "FAIL") << "]\n";
    return passed;
}
}

int main() {
    const lab5::Complex a{3, 4};
    const lab5::Complex b{1, -2};
    std::cout << "a = 3 + 4i, b = 1 - 2i\n";
    const bool sum = check("a + b", a + b, {4, 2});
    const bool difference = check("a - b", a - b, {2, 6});
    const bool product = check("a * b", a * b, {11, -2});
    const bool quotient = check("a / b", a / b, {-1, 2});
    try {
        static_cast<void>(a / lab5::Complex{0, 0});
        std::cerr << "Division by zero was accepted [FAIL]\n";
        return 1;
    } catch (const std::domain_error& error) {
        std::cout << error.what() << " [OK]\n";
    }
    return sum && difference && product && quotient ? 0 : 1;
}
