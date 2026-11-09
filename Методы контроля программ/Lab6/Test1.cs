using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace CalculatorTests {
    [TestClass]
    [DoNotParallelize]
    public class CalculatorTests {
        private AndroidDriver driver;

        [TestInitialize]
        public void Setup() {
            var options = new AppiumOptions();
            options.PlatformName = "Android";
            options.AutomationName = "UiAutomator2";
            options.DeviceName = "emulator-5554";

            options.AddAdditionalAppiumOption("appPackage", "com.android.calculator2");
            options.AddAdditionalAppiumOption("appActivity", "com.android.calculator2.Calculator");

            driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [TestMethod]
        public void Add() {
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_3")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/op_add")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/eq")).Click();

            var result = driver.FindElement(MobileBy.Id("com.android.calculator2:id/result"));
            Assert.AreEqual("25", result.Text, $"Результат сложения неверный: ожидалось '25', получено: '{result.Text}'!");
        }

        [TestMethod]
        public void Mult() {
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_5")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/op_mul")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/eq")).Click();

            var result = driver.FindElement(MobileBy.Id("com.android.calculator2:id/result"));
            Assert.AreEqual("50", result.Text, $"Результат сложения неверный: ожидалось '50', получено: '{result.Text}'!");
        }

        [TestMethod]
        public void Div() {
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_0")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/op_div")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/eq")).Click();

            var result = driver.FindElement(MobileBy.Id("com.android.calculator2:id/result"));
            Assert.AreEqual("10", result.Text, $"Результат сложения неверный: ожидалось '10', получено: '{result.Text}'!");
        }


        [TestMethod]
        public void Smart() {
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/op_add")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/op_mul")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/digit_2")).Click();
            driver.FindElement(MobileBy.Id("com.android.calculator2:id/eq")).Click();

            var result = driver.FindElement(MobileBy.Id("com.android.calculator2:id/result"));
            Assert.AreEqual("6", result.Text, $"Результат сложения неверный: ожидалось '6', получено: '{result.Text}'!");
        }

        [TestCleanup]
        public void TearDown() {
            driver?.Quit();
        }
    }
}