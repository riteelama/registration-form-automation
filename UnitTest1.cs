using NUnit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace selenium_automation
{
    public class Tests
    {
        private IWebDriver? driver;
        [SetUp]
        public void Setup()
        {
            driver = new FirefoxDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void Test1()
        {
            driver.Navigate().GoToUrl("https://admlucid.com");

            Assert.That(driver.Url, Is.EqualTo("https://admlucid.com/"));
            Assert.That(driver.Title, Is.EqualTo("Home Page - Admlucid"));
        }

        [Test]
        public void TextBox()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");
            driver.FindElement(By.Id("Test1")).Clear();
            driver.FindElement(By.Id("Test1")).SendKeys("adm123456");

        }

        [Test]
        public void TextArea()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");
            driver.FindElement(By.Name("TextArea2")).Clear();
            driver.FindElement(By.Name("TextArea2")).SendKeys("I am testing text area1");
        }

        [Test]
        public void Button()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");
            driver.FindElement(By.Id("Button1")).Click();
            Thread.Sleep(1000);
            driver.SwitchTo().Alert().Accept();
        }

        [Test]
        public void RadioButtonCheckbox()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");
            driver.FindElement(By.Id("Checkbox1")).Click();
            driver.FindElement(By.Name("Radio2")).Click();
        }

        [Test]
        public void FileUpload()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");
            driver.FindElement(By.CssSelector("#File4")).SendKeys(@"C:\Users\Er Rajan Lama\Downloads\selenium-certificate.jpg");
        }

        [Test]
        public void FormSubmit()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");
            driver.FindElement(By.Name("Name")).Clear();
            driver.FindElement(By.Name("Name")).SendKeys("John Doe");
            driver.FindElement(By.Name("EMail")).Clear();
            driver.FindElement(By.Name("EMail")).SendKeys("john.doe@gmail.com");
            driver.FindElement(By.Name("Telephone")).Clear();
            driver.FindElement(By.Name("Telephone")).SendKeys("1234567890");
            driver.FindElement(By.Name("Gender")).Click();

            var selectElement2 = driver.FindElement(By.Name("Service"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", selectElement2);
            Thread.Sleep(500);
            var select = new SelectElement(selectElement2);
            select.SelectByText("Child Care");


            driver.FindElement(By.Name("Submit")).Submit();
            Thread.Sleep(1000);
            driver.SwitchTo().Alert().Accept();
        }

        [Test]
        public void multipleWin()
        {
            string originalWindow = driver.CurrentWindowHandle;
            driver.Navigate().GoToUrl("https://www.alberta.ca/child-care-subsidy#jumolinks-4");
            driver.FindElement(By.LinkText("online subsidy estimator")).Click();
            int originalWindowCount = driver.WindowHandles.Count;
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.WindowHandles.Count > originalWindowCount);
            foreach (string windowHandle in driver.WindowHandles)
            {
                if (windowHandle != originalWindow)
                {
                    driver.SwitchTo().Window(windowHandle);
                    break;
                }

                By headingLocator = By.XPath("//h1[contains(text(), 'Child Care Subsidy Estimator')]");

                wait.Until(d => {
                    try
                    {
                        return d.FindElement(headingLocator).Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return false;
                    }
                });
                var heading = driver.FindElement(headingLocator);
                Assert.That(heading.Text, Is.EqualTo("Child Care Subsidy Estimator"));
            }
        }

        [Test]
        public void webElementText()
        {
            driver.Navigate().GoToUrl("https://admlucid.com/Home/WebElements");

            Assert.That(driver.FindElement(By.XPath("/html/body/div/main/h1")).Text, Is.EqualTo("Web Elements and Locators"));
            Assert.That(driver.FindElement(By.XPath("/html/body/div/main/h2[1]")).Text, Is.EqualTo("CHILD CARE REGISTRATION"));
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}