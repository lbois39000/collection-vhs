using System.ComponentModel.DataAnnotations;
using CollectionVhs.Api.Identity;
using CollectionVhs.Api.Pages.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages.Account;

public sealed class RegisterModelTests
{
    [Fact]
    public async Task Valid_email_is_sent_to_the_user_manager()
    {
        var (model, userManager) = CreateModel();
        model.Input = ValidInput();
        Assert.Empty(ValidateInput(model));

        var result = await model.OnPostAsync();

        Assert.IsType<PageResult>(result);
        userManager.Verify(
            manager => manager.CreateAsync(
                It.Is<ApplicationUser>(user => user.Email == "person@example.com"),
                "ValidPass123!"),
            Times.Once);
    }

    [Fact]
    public async Task Invalid_email_is_rejected_before_account_creation()
    {
        var (model, userManager) = CreateModel();
        model.Input = ValidInput(email: "person.example.com");
        Assert.NotEmpty(ValidateInput(model));

        var result = await model.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.False(model.ModelState.IsValid);
        userManager.Verify(
            manager => manager.CreateAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Matching_passwords_allow_registration()
    {
        var (model, userManager) = CreateModel();
        model.Input = ValidInput();
        Assert.Empty(ValidateInput(model));

        await model.OnPostAsync();

        userManager.Verify(
            manager => manager.CreateAsync(
                It.IsAny<ApplicationUser>(),
                "ValidPass123!"),
            Times.Once);
    }

    [Fact]
    public async Task Different_passwords_are_rejected_before_account_creation()
    {
        var (model, userManager) = CreateModel();
        model.Input = ValidInput(confirmPassword: "DifferentPass123!");
        Assert.NotEmpty(ValidateInput(model));

        var result = await model.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.False(model.ModelState.IsValid);
        userManager.Verify(
            manager => manager.CreateAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()),
            Times.Never);
    }

    private static RegisterModel.InputModel ValidInput(
        string email = "person@example.com",
        string password = "ValidPass123!",
        string? confirmPassword = null) =>
        new()
        {
            Name = "Test User",
            Email = email,
            Password = password,
            ConfirmPassword = confirmPassword ?? password
        };

    private static List<ValidationResult> ValidateInput(RegisterModel model)
    {
        var validationResults = new List<ValidationResult>();
        Validator.TryValidateObject(
            model.Input,
            new ValidationContext(model.Input),
            validationResults,
            validateAllProperties: true);

        foreach (var validationResult in validationResults)
        {
            foreach (var memberName in validationResult.MemberNames)
            {
                model.ModelState.AddModelError(memberName, validationResult.ErrorMessage!);
            }
        }

        return validationResults;
    }

    private static (RegisterModel Model, Mock<UserManager<ApplicationUser>> UserManager) CreateModel()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        var userManager = new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());

        userManager
            .Setup(manager => manager.CreateAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError
            {
                Description = "Registration is not persisted in a unit test."
            }));

        var signInManager = new Mock<SignInManager<ApplicationUser>>(
            userManager.Object,
            Mock.Of<IHttpContextAccessor>(),
            Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            Mock.Of<ILogger<SignInManager<ApplicationUser>>>(),
            Mock.Of<IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>());

        return (new RegisterModel(userManager.Object, signInManager.Object), userManager);
    }
}
