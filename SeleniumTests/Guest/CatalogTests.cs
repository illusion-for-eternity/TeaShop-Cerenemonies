using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTests.Guest
{
    public class CatalogTests
    {
        private IWebDriver _driver;

        private const string BaseUrl = "http://localhost:5022";

        private const string BrandCatalog = "http://localhost:5022/Brand/GetAll";

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        [Test]
        public void TeaCatalog_OpenPage_DisplaysTeaCards()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            var teaCards = _driver.FindElements(By.ClassName("tea-card"));

            Assert.That(teaCards.Count, Is.GreaterThan(0));
        }

        [Test]
        public void TeaDetails_ClickDetails_DisplaysExpectedTea()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            var teaCard = _driver.FindElement(By.ClassName("tea-card"));
            string expectedName = teaCard.FindElement(By.ClassName("tea-title")).Text;

            teaCard.FindElement(By.ClassName("details-link")).Click();
            string actualName = _driver.FindElement(By.CssSelector(".details-content h2")).Text;

            Assert.That(actualName, Is.EqualTo(expectedName));
        }

        [Test]
        public void BrandCatalog_OpenPage_DisplaysBrandCards()
        {
            _driver.Navigate().GoToUrl(BrandCatalog);

            var brandCards = _driver.FindElements(By.ClassName("brand-card"));

            Assert.That(brandCards.Count, Is.GreaterThan(0));
        }

        [Test]
        public void BrandDetails_ClickDetails_DisplaysExpectedBrand()
        {
            _driver.Navigate().GoToUrl(BrandCatalog);

            var brandCard = _driver.FindElement(By.ClassName("brand-card"));
            string expectedName = brandCard.FindElement(By.ClassName("brand-name")).Text;

            brandCard.FindElement(By.ClassName("details-link")).Click();
            string actualName = _driver.FindElement(By.CssSelector(".details-header h2")).Text;

            Assert.That(actualName, Is.EqualTo(expectedName));
        }

        [Test]
        public async Task TeaDetails_NonExistentTeaId_DisplaysNotFoundPage()
        {
            // Arrange
            Guid teaId = Guid.NewGuid();
            string url = $"{BaseUrl}/Tea/GetById/{teaId}";
            string expectedPageText = "404 — PAGE NOT FOUND";

            _driver.Navigate().GoToUrl(url);
            var errorCode = _driver.FindElement(By.ClassName("error-code"));
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(_driver.Url);

            Assert.That(errorCode.Text, Is.EqualTo(expectedPageText));
            Assert.That((int)response.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task BrandDetails_NonExistentBrandId_DisplaysNotFoundPage()
        {
            Guid brandId = Guid.NewGuid();
            string url = $"{BaseUrl}/Brand/GetById/{brandId}";
            string expectedPageText = "404 — PAGE NOT FOUND";

            _driver.Navigate().GoToUrl(url);
            var errorCode = _driver.FindElement(By.ClassName("error-code"));
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(_driver.Url);

            Assert.That(errorCode.Text, Is.EqualTo(expectedPageText));
            Assert.That((int)response.StatusCode, Is.EqualTo(404));
        }
    }
}