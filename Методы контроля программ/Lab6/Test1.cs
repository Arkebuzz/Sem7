using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace SettingsTests {
    [TestClass]
    public class SettingsTests {
        private AndroidDriver _driver;

        [TestInitialize]
        public void Setup() {
            var options = new AppiumOptions();
            options.PlatformName = "Android";
            options.AutomationName = "UiAutomator2";
            options.DeviceName = "emulator-5554";

            options.AddAdditionalAppiumOption("appPackage", "com.android.settings");
            options.AddAdditionalAppiumOption("appActivity", ".Settings");

            _driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [TestMethod]
        public void BatterySaver_Navigation_ShouldWork() {
            var step1 = _driver.FindElement(MobileBy.AndroidUIAutomator(
                "new UiSelector().resourceId(\"com.android.settings:id/dashboard_tile\").instance(3)"));
            step1.Click();

            var batteryHeader = _driver.FindElement(By.XPath("//*[@text='Battery']"));
            Assert.IsTrue(batteryHeader.Displayed, "Экран Battery не открылся");

            var step3 = _driver.FindElement(MobileBy.AccessibilityId("Battery saver"));
            step3.Click();

            var saverHeader = _driver.FindElement(By.XPath("//*[contains(@text, 'Battery saver')]"));
            Assert.IsTrue(saverHeader.Displayed, "Экран Battery saver не открылся");

            var step4 = _driver.FindElement(MobileBy.AccessibilityId("Navigate up"));
            step4.Click();

            var batteryHeaderBack = _driver.FindElement(By.XPath("//*[@text='Battery']"));
            Assert.IsTrue(batteryHeaderBack.Displayed, "Не вернулись на экран Battery");

            var step5 = _driver.FindElement(MobileBy.AndroidUIAutomator(
                "new UiSelector().resourceId(\"com.android.settings:id/dashboard_tile\").instance(3)"));
            step5.Click();

            var step6 = _driver.FindElement(MobileBy.AccessibilityId("Battery saver"));
            step6.Click();

            var step7 = _driver.FindElement(MobileBy.AccessibilityId("Navigate up"));
            step7.Click();
        }

        [TestCleanup]
        public void TearDown() {
            _driver?.Quit();
        }
    }
}