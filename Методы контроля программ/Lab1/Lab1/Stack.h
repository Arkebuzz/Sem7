#pragma once
#include <cstddef>
#include <stdexcept>

class Stack {
public:
    explicit Stack(std::size_t capacity)
        : data_(nullptr), capacity_(capacity), size_(0) {
        if (capacity == 0)
            throw std::invalid_argument("Stack capacity must be positive");
        data_ = new int[capacity_];
    }

    ~Stack() {
        delete[] data_;
    }

    void push(int value) {
        if (size_ >= capacity_)
            throw std::overflow_error("Stack overflow");
        data_[size_++] = value;
    }

    int pop() {
        if (size_ == 0)
            throw std::underflow_error("Stack is empty");
        return data_[--size_];
    }

    int top() const {
        if (size_ == 0)
            throw std::underflow_error("Stack is empty");
        return data_[size_ - 1];
    }

    bool        empty()    const { return size_ == 0; }
    std::size_t size()     const { return size_; }
    std::size_t capacity() const { return capacity_; }

private:
    int* data_;
    std::size_t capacity_;
    std::size_t size_;
};