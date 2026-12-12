using DataModel;
using Microsoft.EntityFrameworkCore;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumTests.Guest;

public class RegistrationTests
{
    private IWebDriver driver;

    private const string _registrationUrl = "http://localhost:5022/Account/Register";

    private const string _validPassword = "Password123!";

    private string _testEmail;

    [SetUp]
    public void SetUp()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();

        _testEmail = $"test_{Guid.NewGuid()}@example.com";
    }

    #region PositiveTets

    [Test]
    public void Register_ValidData_RegistersAndAuthenticatesUser()
    {
        driver.Navigate().GoToUrl(_registrationUrl);

        FillRegistrationForm("Test User", _testEmail, _validPassword, _validPassword, "0501234567");

        driver.FindElement(By.ClassName("auth-submit")).Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.ClassName("user-name")).Text));

        var userName = driver.FindElement(By.ClassName("user-name"));
        Assert.That(userName.Text, Is.EqualTo(_testEmail));
    }

    #endregion

    #region NegativeTests

    [Test]
    public void Register_EmptyForm_DisplaysRequiredFieldErrors()
    {
        driver.Navigate().GoToUrl(_registrationUrl);

        string expectedNameError = "Name can't be blank";
        string expectedEmailError = "Email can't be blank";
        string expectedPasswordError = "Password can't be blank";
        string expectedConfirmPasswordError = "Confirm Password can't be blank";
        string expectedPhoneError = "Phone can't be blank";

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d =>
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='PersonName']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Email']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Password']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='ConfirmPassword']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Phone']")).Text));

        var nameError = driver.FindElement(By.CssSelector("[data-valmsg-for='PersonName']"));
        Assert.That(nameError.Text, Is.EqualTo(expectedNameError));

        var emailError = driver.FindElement(By.CssSelector("[data-valmsg-for='Email']"));
        Assert.That(emailError.Text, Is.EqualTo(expectedEmailError));

        var passwordError = driver.FindElement(By.CssSelector("[data-valmsg-for='Password']"));
        Assert.That(passwordError.Text, Is.EqualTo(expectedPasswordError));

        var confirmPasswordError = driver.FindElement(By.CssSelector("[data-valmsg-for='ConfirmPassword']"));
        Assert.That(confirmPasswordError.Text, Is.EqualTo(expectedConfirmPasswordError));

        var phoneError = driver.FindElement(By.CssSelector("[data-valmsg-for='Phone']"));
        Assert.That(phoneError.Text, Is.EqualTo(expectedPhoneError));
    }

    [Test]
    public void Register_InvalidData_DisplaysValidationErrors()
    {
        driver.Navigate().GoToUrl(_registrationUrl);

        _testEmail = $"invalid-email-{Guid.NewGuid()}";

        string expectedPhoneError = "Phone number should contain numbers only";
        string expectedConfirmPasswordError = "Password and confirm password do no match";

        FillRegistrationForm("Test User", _testEmail, _validPassword, "testtest123!", "1abc1");

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d =>
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Email']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Phone']")).Text) &&
            !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='ConfirmPassword']")).Text));

        var emailError = driver.FindElement(By.CssSelector("[data-valmsg-for='Email']"));
        Assert.That(emailError.Text, Is.Not.Empty);

        var phoneError = driver.FindElement(By.CssSelector("[data-valmsg-for='Phone']"));
        Assert.That(phoneError.Text, Is.EqualTo(expectedPhoneError));

        var confirmPasswordError = driver.FindElement(By.CssSelector("[data-valmsg-for='ConfirmPassword']"));
        Assert.That(confirmPasswordError.Text, Is.EqualTo(expectedConfirmPasswordError));
    }

    [Test]
    public void Register_InvalidPassword_DisplaysValidationError()
    {
        driver.Navigate().GoToUrl(_registrationUrl);

        string invalidPassword = "abc";
        string expectedPasswordError = "Passwords must be at least 6 characters.";

        FillRegistrationForm("Test User", _testEmail, invalidPassword, invalidPassword, "0501234567");

        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Password']")).Text));

        var passwordError = driver.FindElement(By.CssSelector("[data-valmsg-for='Password']"));
        Assert.That(passwordError.Text, Does.Contain(expectedPasswordError));
    }

    [Test]
    public void Register_DuplicateEmail_DisplaysValidationError()
    {
        driver.Navigate().GoToUrl(_registrationUrl);
        string expectedEmailError = "A user with this email already exists";

        FillRegistrationForm("Test User", _testEmail, _validPassword, _validPassword, "0501234567");
        var submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.ClassName("user-name")).Text));

        driver.FindElement(By.LinkText("Logout")).Click();

        wait.Until(d => d.FindElement(By.LinkText("Login")).Displayed);

        driver.Navigate().GoToUrl(_registrationUrl);
        FillRegistrationForm("Test User", _testEmail, _validPassword, _validPassword, "0501234567");
        submitButton = driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(By.CssSelector("[data-valmsg-for='Email']")).Text));

        var emailError = driver.FindElement(By.CssSelector("[data-valmsg-for='Email']"));
        Assert.That(emailError.Text, Does.Contain(expectedEmailError));
    }

    #endregion

    private void FillRegistrationForm(string personName, string email, string password, string confirmPassword, string phone)
    {
        driver.FindElement(By.Id("PersonName")).SendKeys(personName);
        driver.FindElement(By.Id("Email")).SendKeys(email);
        driver.FindElement(By.Id("Password")).SendKeys(password);
        driver.FindElement(By.Id("ConfirmPassword")).SendKeys(confirmPassword);
        driver.FindElement(By.Id("Phone")).SendKeys(phone);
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