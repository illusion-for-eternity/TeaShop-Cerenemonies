using DataModel;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTests.Guest;

public class RegistrationTests
{
    private IWebDriver _driver;

    private const string RegistrationUrl = "http://localhost:5022/Account/Register";

    private const string ValidPassword = "Password123!";

    private string _testEmail;

    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();
        _driver.Manage().Window.Maximize();

        _testEmail = $"test_{Guid.NewGuid()}@example.com";
    }

    [TearDown]
    public async Task TearDown()
    {
        try
        {
            _driver.Quit();
        }
        finally
        {
            _driver.Dispose();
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

    private void FillRegistrationForm(string personName, string email, string password, string confirmPassword, string phone)
    {
        _driver.FindElement(By.Id("PersonName")).SendKeys(personName);
        _driver.FindElement(By.Id("Email")).SendKeys(email);
        _driver.FindElement(By.Id("Password")).SendKeys(password);
        _driver.FindElement(By.Id("ConfirmPassword")).SendKeys(confirmPassword);
        _driver.FindElement(By.Id("Phone")).SendKeys(phone);
    }

    [Test]
    public void Register_ValidData_RegistersAndAuthenticatesUser()
    {
        _driver.Navigate().GoToUrl(RegistrationUrl);

        FillRegistrationForm("Test User", _testEmail, ValidPassword, ValidPassword, "0501234567");

        _driver.FindElement(By.ClassName("auth-submit")).Click();

        var userName = _driver.FindElement(By.ClassName("user-name"));
        Assert.That(userName.Text, Is.EqualTo(_testEmail));
    }

    [Test]
    public void Register_EmptyForm_DisplaysRequiredFieldErrors()
    {
        _driver.Navigate().GoToUrl(RegistrationUrl);

        string expectedNameError = "Name can't be blank";
        string expectedEmailError = "Email can't be blank";
        string expectedPasswordError = "Password can't be blank";
        string expectedConfirmPasswordError = "Confirm Password can't be blank";
        string expectedPhoneError = "Phone can't be blank";

        var submitButton = _driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();


        var nameError = _driver.FindElement(By.CssSelector("[data-valmsg-for='PersonName']"));
        Assert.That(nameError.Text, Is.EqualTo(expectedNameError));

        var emailError = _driver.FindElement(By.CssSelector("[data-valmsg-for='Email']"));
        Assert.That(emailError.Text, Is.EqualTo(expectedEmailError));

        var passwordError = _driver.FindElement(By.CssSelector("[data-valmsg-for='Password']"));
        Assert.That(passwordError.Text, Is.EqualTo(expectedPasswordError));

        var confirmPasswordError = _driver.FindElement(By.CssSelector("[data-valmsg-for='ConfirmPassword']"));
        Assert.That(confirmPasswordError.Text, Is.EqualTo(expectedConfirmPasswordError));

        var phoneError = _driver.FindElement(By.CssSelector("[data-valmsg-for='Phone']"));
        Assert.That(phoneError.Text, Is.EqualTo(expectedPhoneError));
    }

    [Test]
    public void Register_InvalidData_DisplaysValidationErrors()
    {
        _driver.Navigate().GoToUrl(RegistrationUrl);

        _testEmail = $"invalid-email-{Guid.NewGuid()}";

        string expectedPhoneError = "Phone number should contain numbers only";
        string expectedConfirmPasswordError = "Password and confirm password do no match";

        FillRegistrationForm("Test User", _testEmail, ValidPassword, "testtest123!", "1abc1");

        var submitButton = _driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var emailError = _driver.FindElement(By.CssSelector("[data-valmsg-for='Email']"));
        Assert.That(emailError.Text, Is.Not.Empty);

        var phoneError = _driver.FindElement(By.CssSelector("[data-valmsg-for='Phone']"));
        Assert.That(phoneError.Text, Is.EqualTo(expectedPhoneError));

        var confirmPasswordError = _driver.FindElement(By.CssSelector("[data-valmsg-for='ConfirmPassword']"));
        Assert.That(confirmPasswordError.Text, Is.EqualTo(expectedConfirmPasswordError));
    }

    [Test]
    public void Register_InvalidPassword_DisplaysValidationError()
    {
        _driver.Navigate().GoToUrl(RegistrationUrl);

        string invalidPassword = "abc";
        string expectedPasswordError = "Passwords must be at least 6 characters.";

        FillRegistrationForm("Test User", _testEmail, invalidPassword, invalidPassword, "0501234567");

        var submitButton = _driver.FindElement(By.ClassName("auth-submit"));
        submitButton.Click();

        var passwordError = _driver.FindElement(By.CssSelector("[data-valmsg-for='Password']"));
        Assert.That(passwordError.Text, Does.Contain(expectedPasswordError));
    }
}