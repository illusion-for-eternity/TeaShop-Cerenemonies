using DataModel;
using Microsoft.EntityFrameworkCore;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumTests.Guest;

public class LoginTests
{
    private IWebDriver driver;

    private const string _logoutUrl = "http://localhost:5022/Account/Logout";

    private const string _loginUrl = "http://localhost:5022/Account/Login";

    private const string _registrationUrl = "http://localhost:5022/Account/Register";

    private const string _validPassword = "Test123!";

    private string _testEmail;

    [SetUp]
    public void SetUp()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();

        _testEmail = $"test_{Guid.NewGuid():N}@example.com";
    }

    #region PositiveTests

    [Test]
    public void Login_ValidCredentials_AuthenticatesUser()
    {
        RegisterTestUser();

        driver.Navigate().GoToUrl(_loginUrl);

        FillLoginForm(_testEmail, _validPassword);

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d =>
                !string.IsNullOrWhiteSpace(d.FindElement(By.ClassName("user-name")).Text) &&
                d.FindElement(By.LinkText("Cart")).Displayed && d.FindElement(By.LinkText("Logout")).Displayed);

        var userName = driver.FindElement(By.ClassName("user-name"));
        var cartLink = driver.FindElement(By.LinkText("Cart"));
        var logoutLink = driver.FindElement(By.LinkText("Logout"));

        Assert.That(userName.Text, Is.EqualTo(_testEmail));
        Assert.That(cartLink.Displayed, Is.True);
        Assert.That(logoutLink.Displayed, Is.True);
    }

    #endregion

    #region NegativeTests

    [Test]
    public void Login_InvalidPassword_DisplaysError()
    {
        RegisterTestUser();

        driver.Navigate().GoToUrl(_loginUrl);

        string invalidPassword = "Abcd!234";
        string expectedError = "Invalid email or password";

        FillLoginForm(_testEmail, invalidPassword);

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.Id("loginError")).Text));

        var loginError = driver.FindElement(By.Id("loginError"));

        Assert.That(loginError.Text, Is.EqualTo(expectedError));
    }

    [Test]
    public void Login_NonExistentEmail_DisplaysError()
    {
        driver.Navigate().GoToUrl(_loginUrl);
        string expectedError = "Invalid email or password";

        FillLoginForm(_testEmail, _validPassword);

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.Id("loginError")).Text));

        var loginError = driver.FindElement(By.Id("loginError"));

        Assert.That(loginError.Text, Is.EqualTo(expectedError));
    }

    [Test]
    public void Login_EmptyForm_DisplaysRequiredFieldErrors()
    {
        driver.Navigate().GoToUrl(_loginUrl);

        string expectedEmailError = "Email can't be blank";
        string expectedPasswordError = "Password can't be blank";

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d =>
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Email']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Password']")).Text));

        var emailError = driver.FindElement(By.CssSelector("[data-valmsg-for='Email']"));
        Assert.That(emailError.Text, Is.EqualTo(expectedEmailError));

        var passwordError = driver.FindElement(By.CssSelector("[data-valmsg-for='Password']"));
        Assert.That(passwordError.Text, Is.EqualTo(expectedPasswordError));
    }

    #endregion

    private void RegisterTestUser()
    {
        driver.Navigate().GoToUrl(_registrationUrl);

        driver.FindElement(By.Id("PersonName")).SendKeys("Test User");
        driver.FindElement(By.Id("Email")).SendKeys(_testEmail);
        driver.FindElement(By.Id("Password")).SendKeys(_validPassword); ;
        driver.FindElement(By.Id("ConfirmPassword")).SendKeys(_validPassword); ;
        driver.FindElement(By.Id("Phone")).SendKeys("0501234567"); ;

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.ClassName("user-name")).Text));

        var userName = driver.FindElement(By.ClassName("user-name"));

        Assert.That(userName.Text, Is.EqualTo(_testEmail));
        driver.Navigate().GoToUrl(_logoutUrl);
    }
    private void FillLoginForm(string email, string password)
    {
        driver.FindElement(By.Id("Email")).SendKeys(email);
        driver.FindElement(By.Id("Password")).SendKeys(password);
    }

    [TearDown]
    public async Task TearDown()
    {
        try
        {
            driver.Quit();
        }
        finally
        {
            driver.Dispose();
            var options = new DbContextOptionsBuilder<DataModelContext>()
                .UseSqlServer("Server=localhost,1433;Database=TeaShopDB;User Id=sa;Password=fowwiV-jymfyr-xemcy4;TrustServerCertificate=True;")
                .Options;

            await using var context = new DataModelContext(options);
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == _testEmail);

            if (user != null)
            {
                context.Users.Remove(user);
                await context.SaveChangesAsync();
            }
        }
    }
}