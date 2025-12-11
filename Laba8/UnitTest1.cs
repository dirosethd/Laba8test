using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using RsportRiaTests;
using System;

namespace Laba8
{
    public class MainPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public MainPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            _driver.Manage().Window.Maximize();
        }

        public void GoToUrl()
        {
            _driver.Navigate().GoToUrl("https://rsport.ria.ru/");
        }

        public string PageTitle => _driver.Title;

   
        public bool IsNavigationSectionVisible(string sectionName)
        {
            try
            {
     
                var locator = By.XPath($"//a[text()='{sectionName}']");
                return _wait.Until(d => d.FindElement(locator).Displayed);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

    
        public bool IsNewsFeedPresent()
        {
            try
            {
               
                var newsContainer = _driver.FindElement(By.CssSelector("div.news-feed, section.news-list, [data-type='news']"));
                var articles = newsContainer.FindElements(By.TagName("article"));
                return articles.Count > 5; 
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

       
        public void ClickFeedbackLink()
        {
           
            var feedbackLink = _wait.Until(d => d.FindElement(
                By.XPath("//a[contains(text(), 'Обратная связь') or contains(text(), 'Написать автору')]")
            ));
            feedbackLink.Click();
        }

       
        public bool IsFeedbackFormOpened()
        {
            
            return _wait.Until(d => d.Url.Contains("feedback") || d.FindElement(By.TagName("h1")).Text.Contains("Обратная связь"));
        }
    }
}
