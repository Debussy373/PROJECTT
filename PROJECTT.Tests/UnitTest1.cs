using System.ComponentModel.DataAnnotations;
using PROJECTT.ViewModels;

namespace PROJECTT.Tests;

public class UnitTest1
{
    [Fact]
    public void Register_ValidData_IsValid()
    {
        var model = new RegisterViewModel
        {
            FullName = "Иван Иванов",
            Email = "ivan@mail.ru",
            Password = "123456",
            ConfirmPassword = "123456"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            true);

        Assert.True(isValid);
    }

    [Fact]
    public void Register_InvalidEmail_IsNotValid()
    {
        var model = new RegisterViewModel
        {
            FullName = "Иван Иванов",
            Email = "wrong-email",
            Password = "123456",
            ConfirmPassword = "123456"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            true);

        Assert.False(isValid);
    }

    [Fact]
    public void Register_ShortPassword_IsNotValid()
    {
        var model = new RegisterViewModel
        {
            FullName = "Иван Иванов",
            Email = "ivan@mail.ru",
            Password = "123",
            ConfirmPassword = "123"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            true);

        Assert.False(isValid);
    }

    [Fact]
    public void Register_DifferentPasswords_IsNotValid()
    {
        var model = new RegisterViewModel
        {
            FullName = "Иван Иванов",
            Email = "ivan@mail.ru",
            Password = "123456",
            ConfirmPassword = "654321"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            true);

        Assert.False(isValid);
    }
}