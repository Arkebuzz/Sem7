using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;

namespace Lab5 {
    [TestClass]
    [DoNotParallelize]
    public class CalculatorTests {
        private Application app;
        private UIA3Automation automation;
        private Window window;

        [TestInitialize]
        public void Setup() {
            app = Application.Launch(@"C:\Windows\System32\win32calc.exe");
            automation = new UIA3Automation();
            window = app.GetMainWindow(automation);
            app.WaitWhileBusy();
        }

        [TestCleanup]
        public void Cleanup() {
            automation?.Dispose();
            app?.Close();
        }

        private Button GetButton(string name) {
            var element = window.FindFirstDescendant(cf => cf.ByName(name));
            return element.AsButton();
        }

        private string GetResultText() {
            var element = window.FindFirstDescendant(cf => cf.ByName("Результат"));
            return element.AsTextBox().Text.Replace(" ", ""); ;
        }

        [TestMethod]
        public void TestAdd() {
            GetButton("1").Invoke();
            GetButton("2").Invoke();
            GetButton("3").Invoke();
            GetButton("Сложение").Invoke();
            GetButton("4").Invoke();
            GetButton("0").Invoke();
            GetButton("5").Invoke();
            GetButton("7").Invoke();
            GetButton("Равно").Invoke();

            var result = GetResultText();
            Assert.AreEqual(result, "4180", $"Ожидалось 4180, получено: {result}");
        }

        [TestMethod]
        public void TestSub() {
            GetButton("1").Invoke();
            GetButton("2").Invoke();
            GetButton("0").Invoke();
            GetButton("Вычитание").Invoke();
            GetButton("2").Invoke();
            GetButton("0").Invoke();
            GetButton("Равно").Invoke();

            var result = GetResultText();
            Assert.AreEqual(result, "100", $"Ожидалось 100, получено: {result}");
        }

        [TestMethod]
        public void TestDiv() {
            GetButton("1").Invoke();
            GetButton("2").Invoke();
            GetButton("0").Invoke();
            GetButton("Деление").Invoke();
            GetButton("2").Invoke();
            GetButton("0").Invoke();
            GetButton("Равно").Invoke();

            var result = GetResultText();
            Assert.AreEqual(result, "6", $"Ожидалось 6, получено: {result}");
        }

        [TestMethod]
        public void TestDivZero() {
            GetButton("1").Invoke();
            GetButton("2").Invoke();
            GetButton("0").Invoke();
            GetButton("Деление").Invoke();
            GetButton("0").Invoke();
            GetButton("Равно").Invoke();

            var result = GetResultText();
            string res = "Деление на ноль невозможно".Replace(" ", "");
            Assert.AreEqual(result, res, $"Ожидалось \"{res}\", получено: {result}");
        }

        [TestMethod]
        public void TestMul() {
            GetButton("1").Invoke();
            GetButton("0").Invoke();
            GetButton("0").Invoke();
            GetButton("Умножение").Invoke();
            GetButton("2").Invoke();
            GetButton("Равно").Invoke();

            var result = GetResultText();
            Assert.AreEqual(result, "200", $"Ожидалось 200, получено: {result}");
        }

        [TestMethod]
        public void TestKeyboardInput() {
            window.Focus();
            Keyboard.Type("99-4+5");
            Keyboard.Type(VirtualKeyShort.RETURN);

            var result = GetResultText();
            Assert.AreEqual(result, "100", $"Ожидалось 100, получено: {result}");
        }
    }
}
