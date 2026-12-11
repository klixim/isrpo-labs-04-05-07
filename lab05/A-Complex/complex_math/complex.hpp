#pragma once

namespace lab5 {
struct Complex {
    double real;
    double imag;
};

Complex operator+(Complex lhs, Complex rhs);
Complex operator-(Complex lhs, Complex rhs);
Complex operator*(Complex lhs, Complex rhs);
Complex operator/(Complex lhs, Complex rhs);
}
