#include "complex.hpp"

#include <algorithm>
#include <cmath>
#include <stdexcept>

namespace lab5 {
Complex operator+(Complex lhs, Complex rhs) {
    return {lhs.real + rhs.real, lhs.imag + rhs.imag};
}

Complex operator-(Complex lhs, Complex rhs) {
    return {lhs.real - rhs.real, lhs.imag - rhs.imag};
}

Complex operator*(Complex lhs, Complex rhs) {
    return {lhs.real * rhs.real - lhs.imag * rhs.imag,
            lhs.real * rhs.imag + lhs.imag * rhs.real};
}

Complex operator/(Complex lhs, Complex rhs) {
    const auto scale = std::max(std::abs(rhs.real), std::abs(rhs.imag));
    if (scale == 0.0) {
        throw std::domain_error("Division by zero");
    }
    const auto c = rhs.real / scale;
    const auto d = rhs.imag / scale;
    const auto a = lhs.real / scale;
    const auto b = lhs.imag / scale;
    const auto denominator = c * c + d * d;
    return {(a * c + b * d) / denominator, (b * c - a * d) / denominator};
}
}
