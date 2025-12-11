using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace RsportRiaTests.Tests
{
    [TestFixture]
    public class MainPageTests
    {
        private IWebDriver _driver;
        private const string BaseUrl = "https://rsport.ria.ru/";

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void TC_MAIN_01_PageLoadsSuccessfully()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Assert.That(_driver.Url, Does.Contain("rsport.ria.ru"),
                "Страница не загрузилась или загрузилась не на правильный URL");
            Console.WriteLine($"Страница успешно загружена. URL: {_driver.Url}");
        }

        [Test]
        public void TC_MAIN_02_PageTitleIsCorrect()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(2000);

            string title = _driver.Title;
            Console.WriteLine($"Заголовок страницы: {title}");

            Assert.That(title, Contains.Substring("РИА Новости Спорт"),
                "Заголовок страницы не соответствует ожидаемому");
        }

        [Test]
        public void TC_MAIN_03_NavigationSectionsAreVisible()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(2000);

            string[] sectionsToCheck = { "Футбол", "Хоккей", "РПЛ" };

            foreach (var section in sectionsToCheck)
            {
                try
                {
                    var sectionElement = _driver.FindElement(
                        By.XPath($"//a[contains(text(), '{section}')]")
                    );

                    // ИСПРАВЛЕНО: используем Assert.That вместо Assert.IsTrue
                    Assert.That(sectionElement.Displayed, Is.True,
                        $"Раздел навигации '{section}' не виден на странице.");

                    Console.WriteLine($"Раздел '{section}' найден и видим.");
                }
                catch (NoSuchElementException)
                {
                    Assert.Fail($"Раздел навигации '{section}' не найден на странице.");
                }
            }
        }

        [Test]
        public void TC_MAIN_04_NewsFeedIsDisplayed()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(2000);

            try
            {
                var articles = _driver.FindElements(
                    By.CssSelector("article, .news-item, .article, [data-news], .item")
                );

                Console.WriteLine($"Найдено новостных элементов: {articles.Count}");

                // ИСПРАВЛЕНО: используем Assert.That
                Assert.That(articles.Count, Is.GreaterThan(3),
                    "Слишком мало новостных элементов на странице (меньше 3)");

                bool anyVisible = false;
                foreach (var article in articles)
                {
                    if (article.Displayed)
                    {
                        anyVisible = true;
                        break;
                    }
                }

                // ИСПРАВЛЕНО: используем Assert.That
                Assert.That(anyVisible, Is.True,
                    "Ни один новостной элемент не является видимым");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ошибка при поиске ленты новостей: {ex.Message}");
            }
        }

        [Test]
        public void TC_MAIN_05_FeedbackLinkIsAccessible()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(2000);

            try
            {
                var feedbackSelectors = new[]
                {
                    By.XPath("//a[contains(text(), 'Обратная связь')]"),
                    By.XPath("//a[contains(text(), 'Написать автору')]"),
                    By.XPath("//a[contains(@href, 'feedback')]"),
                    By.XPath("//a[contains(@href, 'contact')]")
                };

                IWebElement feedbackLink = null;

                foreach (var selector in feedbackSelectors)
                {
                    try
                    {
                        var elements = _driver.FindElements(selector);
                        if (elements.Count > 0 && elements[0].Displayed)
                        {
                            feedbackLink = elements[0];
                            break;
                        }
                    }
                    catch
                    {
                        // Продолжаем поиск со следующим селектором
                    }
                }

                if (feedbackLink == null)
                {
                    Assert.Inconclusive("Ссылка обратной связи не найдена на странице");
                    return;
                }

                Console.WriteLine($"Найдена ссылка обратной связи. Текст: {feedbackLink.Text}");

                string href = feedbackLink.GetAttribute("href");
                Assert.That(href, Is.Not.Null.And.Not.Empty,
                    "У ссылки обратной связи отсутствует атрибут href");

                Console.WriteLine($"Ссылка ведет на: {href}");

                string originalUrl = _driver.Url;
                feedbackLink.Click();
                Thread.Sleep(300);

                Assert.That(_driver.Url, Is.Not.EqualTo(originalUrl),
                    "Клик по ссылке не привел к переходу на другую страницу");

                Console.WriteLine($"Переход выполнен успешно. Новый URL: {_driver.Url}");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ошибка при проверке обратной связи: {ex.Message}");
            }
        }

        [TearDown]
        public void TearDown()
        {
            Thread.Sleep(100);

            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }
    }
}