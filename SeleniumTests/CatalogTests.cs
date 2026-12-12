using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTests.Guest
{
    public class CatalogTests
    {
        private IWebDriver driver;

        private const string _baseUrl = "http://localhost:5022";

        private const string _brandCatalog = "http://localhost:5022/Brand/GetAll";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        #region PositiveTests

        [Test]
        public void TeaCatalog_OpenPage_DisplaysTeaCards()
        {
            driver.Navigate().GoToUrl(_baseUrl);

            var teaCards = driver.FindElements(By.ClassName("tea-card"));

            Assert.That(teaCards.Count, Is.GreaterThan(0));
        }

        [Test]
        public void TeaDetails_ClickDetails_DisplaysExpectedTea()
        {
            driver.Navigate().GoToUrl(_baseUrl);
            var teaCard = driver.FindElement(By.ClassName("tea-card"));
            string expectedName = teaCard.FindElement(By.ClassName("tea-title")).Text;

            teaCard.FindElement(By.ClassName("details-link")).Click();
            string actualName = driver.FindElement(By.CssSelector(".details-content h2")).Text;

            Assert.That(actualName, Is.EqualTo(expectedName));
        }

        [Test]
        public void BrandCatalog_OpenPage_DisplaysBrandCards()
        {
            driver.Navigate().GoToUrl(_brandCatalog);

            var brandCards = driver.FindElements(By.ClassName("brand-card"));

            Assert.That(brandCards.Count, Is.GreaterThan(0));
        }

        [Test]
        public void BrandDetails_ClickDetails_DisplaysExpectedBrand()
        {
            driver.Navigate().GoToUrl(_brandCatalog);

            var brandCard = driver.FindElement(By.ClassName("brand-card"));
            string expectedName = brandCard.FindElement(By.ClassName("brand-name")).Text;

            brandCard.FindElement(By.ClassName("details-link")).Click();
            string actualName = driver.FindElement(By.CssSelector(".details-header h2")).Text;

            Assert.That(actualName, Is.EqualTo(expectedName));
        }

        #endregion

        #region NegativeTests

        [Test]
        public async Task TeaDetails_NonExistentTeaId_DisplaysNotFoundPage()
        {
            // Arrange
            Guid teaId = Guid.NewGuid();
            string url = $"{_baseUrl}/Tea/GetById/{teaId}";
            string expectedPageText = "404 — PAGE NOT FOUND";

            driver.Navigate().GoToUrl(url);
            var errorCode = driver.FindElement(By.ClassName("error-code"));
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(driver.Url);

            Assert.That(errorCode.Text, Is.EqualTo(expectedPageText));
            Assert.That((int)response.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task BrandDetails_NonExistentBrandId_DisplaysNotFoundPage()
        {
            Guid brandId = Guid.NewGuid();
            string url = $"{_baseUrl}/Brand/GetById/{brandId}";
            string expectedPageText = "404 — PAGE NOT FOUND";

            driver.Navigate().GoToUrl(url);
            var errorCode = driver.FindElement(By.ClassName("error-code"));
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(driver.Url);

            Assert.That(errorCode.Text, Is.EqualTo(expectedPageText));
            Assert.That((int)response.StatusCode, Is.EqualTo(404));
        }

        #endregion

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}