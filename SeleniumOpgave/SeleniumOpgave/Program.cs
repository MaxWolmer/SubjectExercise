using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V156.Input;
using OpenQA.Selenium.Support.UI;

IWebDriver iWebDriver = new ChromeDriver();

try
{
    iWebDriver.Navigate().GoToUrl("https://www.selenium.dev/selenium/web/web-form.html");
    Console.WriteLine(iWebDriver.Title);
    iWebDriver.FindElement(By.Id("my-text-id")).SendKeys("Martin");
    iWebDriver.FindElement(By.Name("my-password")).SendKeys("123");
    iWebDriver.FindElement(By.CssSelector("button")).Click();
    WebDriverWait wait = new WebDriverWait(iWebDriver, TimeSpan.FromSeconds(10));
    if (iWebDriver.FindElement(By.Id("message")).Text == "Received!")
    {
        Console.WriteLine("TEST BESTÅET");
    }

}
finally
{
    iWebDriver.Quit();
}