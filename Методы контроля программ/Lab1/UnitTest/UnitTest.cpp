#include "pch.h"
#include "CppUnitTest.h"

#include "../Lab1/Calculator.h"
#include "../Lab1/Stack.h"

#include <stdexcept>

using namespace Microsoft::VisualStudio::CppUnitTestFramework;


namespace UnitTest
{
    TEST_CLASS(CalculatorTests)
    {
        Calculator* calc;

    public:

		TEST_CLASS_INITIALIZE(ClassInitialize) {
			Logger::WriteMessage("CalculatorTests: TEST_CLASS_INITIALIZE");
		}

        TEST_CLASS_CLEANUP(ClassCleanup) {
            Logger::WriteMessage("CalculatorTests: TEST_CLASS_CLEANUP");
        }

        TEST_METHOD_INITIALIZE(MethodInitialize) { 
            calc = new Calculator(); 
        }
        TEST_METHOD_CLEANUP(MethodCleanup) { 
            delete calc; calc = nullptr; 
        }

        TEST_METHOD(Add_TwoPositive_ReturnsSum) {
            Assert::AreEqual(5.0, calc->add(2.0, 3.0), 1e-9);
        }

        TEST_METHOD(Sub_GivesNegative) {
            Assert::AreEqual(-3.0, calc->sub(2.0, 5.0), 1e-9);
        }

        TEST_METHOD(Mul_ByZero_ReturnsZero) {
            Assert::AreEqual(0.0, calc->mul(123.0, 0.0), 1e-9);
        }

        TEST_METHOD(Div_Normal) {
            Assert::AreEqual(4.0, calc->div(12.0, 3.0), 1e-9);
        }

        TEST_METHOD(Div_ByZero_Throws) {
            auto fn = [this]() { calc->div(1.0, 0.0); };
            Assert::ExpectException<std::invalid_argument>(fn);
        }

        TEST_METHOD(Factorial_Basic) {
            Assert::AreEqual(1LL, calc->factorial(0));
            Assert::AreEqual(1LL, calc->factorial(1));
            Assert::AreEqual(120LL, calc->factorial(5));
        }

        TEST_METHOD(Factorial_Negative_Throws) {
            auto fn = [this]() { calc->factorial(-1); };
            Assert::ExpectException<std::invalid_argument>(fn);
        }
    };


    TEST_CLASS(StackTests)
    {
        Stack* s;

    public:
        TEST_CLASS_INITIALIZE(ClassInitialize) {
            Logger::WriteMessage("StackTests: TEST_CLASS_INITIALIZE");
        }

        TEST_CLASS_CLEANUP(ClassCleanup) {
            Logger::WriteMessage("StackTests: TEST_CLASS_CLEANUP");
        }

        TEST_METHOD_INITIALIZE(MethodInitialize) { 
            s = new Stack(3); 
        }
        
        TEST_METHOD_CLEANUP(MethodCleanup) { 
            delete s; s = nullptr; 
        }

        TEST_METHOD(Ctor_ZeroCapacity_Throws) {
            bool exceptionThrown = false;
            try {
                Stack bad(0);                    
            }
            catch (const std::invalid_argument&) {
                exceptionThrown = true;          
            }

            Assert::IsTrue(exceptionThrown);
        }

        TEST_METHOD(NewStack_IsEmpty) {
            Assert::IsTrue(s->empty());
            Assert::AreEqual((size_t)0, s->size());
        }

        TEST_METHOD(Push_IncreasesSize) {
            s->push(1);
            s->push(2);
            Assert::AreEqual((size_t)2, s->size());
            Assert::IsFalse(s->empty());
        }

        TEST_METHOD(Top_ReturnsLast) {
            s->push(10);
            s->push(20);
            s->push(30);
            Assert::AreEqual(30, s->top());
        }

        TEST_METHOD(Pop_ReturnsLifo) {
            s->push(10);
            s->push(20);
            s->push(30);
            Assert::AreEqual(30, s->pop());
            Assert::AreEqual(20, s->pop());
            Assert::AreEqual(10, s->pop());
            Assert::IsTrue(s->empty());
        }

        TEST_METHOD(Pop_Empty_Throws) {
            auto fn = [this]() { s->pop(); };
            Assert::ExpectException<std::underflow_error>(fn);
        }

        TEST_METHOD(Top_Empty_Throws) {
            auto fn = [this]() { s->top(); };
            Assert::ExpectException<std::underflow_error>(fn);
        }

        TEST_METHOD(Push_Full_Throws) {
            s->push(1);
            s->push(2);
            s->push(3);
            auto fn = [this]() { s->push(4); };
            Assert::ExpectException<std::overflow_error>(fn);
        }
    };
}