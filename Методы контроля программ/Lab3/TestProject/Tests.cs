using Lab3;

namespace TestProject {
    [TestClass]
    public class StackTests {
        private IStack? _stack;

        [TestInitialize]
        public void SetUp() {
            _stack = new Stack(3);
        }

        [TestCleanup]
        public void TearDown() {
            _stack = null;
        }

        [TestMethod]
        public void NewStack_IsEmpty() {
            Assert.IsTrue(_stack.Empty());
            Assert.AreEqual(0, _stack.Size());
        }

        [TestMethod]
        public void Push_IncreasesSize() {
            _stack.Push(10);
            _stack.Push(20);
            Assert.AreEqual(2, _stack.Size());
            Assert.AreEqual(20, _stack.Top());
        }

        [TestMethod]
        public void Pop_ReturnsLastPushed() {
            _stack.Push(1);
            _stack.Push(2);
            int value = _stack.Pop();
            Assert.AreEqual(2, value);
            Assert.AreEqual(1, _stack.Size());
        }

        [TestMethod]
        public void Push_Overflow_Throws() {
            _stack.Push(1);
            _stack.Push(2);
            _stack.Push(3);
            Assert.ThrowsExactly<OverflowException>(() => _stack.Push(4));
        }

        [TestMethod]
        public void Pop_Empty_Throws() {
            Assert.ThrowsExactly<InvalidOperationException>(() => _stack.Pop());
        }

        [TestMethod]
        public void Ctor_ZeroCapacity_Throws() {
            Assert.ThrowsExactly<ArgumentException>(() => new Stack(0));
        }
    }

    [TestClass]
    public class CalculatorTests {
        private ICalculator? _calc;

        [TestInitialize]
        public void SetUp() {
            _calc = new Calculator();
        }

        [TestCleanup]
        public void TearDown() {
            _calc = null;
        }

        [TestMethod]
        public void Add_Works() {
            Assert.AreEqual(5.0, _calc.Add(2, 3), 1e-9);
        }

        [TestMethod]
        public void Sub_Works() {
            Assert.AreEqual(-1.0, _calc.Sub(2, 3), 1e-9);
        }

        [TestMethod]
        public void Mul_Works() {
            Assert.AreEqual(6.0, _calc.Mul(2, 3), 1e-9);
        }

        [TestMethod]
        public void Div_Works() {
            Assert.AreEqual(2.0, _calc.Div(6, 3), 1e-9);
        }

        [TestMethod]
        public void Div_ByZero_Throws() {
            Assert.ThrowsExactly<ArgumentException>(() => _calc.Div(1, 0));
        }

        [TestMethod]
        public void Factorial_Works() {
            Assert.AreEqual(120L, _calc.Factorial(5));
        }

        [TestMethod]
        public void Factorial_Negative_Throws() {
            Assert.ThrowsExactly<ArgumentException>(() => _calc.Factorial(-1));
        }
    }
}
