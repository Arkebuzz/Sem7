#include <iostream>
#include "Calculator.h"
#include "Stack.h"

int main() {
    Calculator c;
    std::cout << "2 + 3 = " << c.add(2, 3) << "\n";
    std::cout << "5!    = " << c.factorial(5) << "\n";

    Stack s(3);
    s.push(10);
    s.push(20);
    s.push(30);
    std::cout << "top = " << s.top() << ", size = " << s.size() << "\n";
    std::cout << "pop = " << s.pop() << "\n";
    std::cout << "pop = " << s.pop() << "\n";
    std::cout << "pop = " << s.pop() << "\n";
    std::cout << "empty = " << (s.empty() ? "true" : "false") << "\n";
    return 0;
}
