using CollectionVhs.Api.Identity;
using CollectionVhs.Api.Pages.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages.Account;

public sealed class LoginModelTests
{
    [Fact]
    public async Task Successful_login_redirects_to_page1()
    {
        var signInManager = CreateSignInManager();
        signInManager
            .Setup(manager => manager.PasswordSignInAsync(
                "person@example.com",
                "ValidPass123!",
                false,
                true))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

        var model = new LoginModel(signInManager.Object)
        {
            Input = new LoginModel.InputModel
            {
                Email = "person@example.com",
                Password = "ValidPass123!"
            },
            Url = Mock.Of<IUrlHelper>(url => url.Content("~/Page1") == "/Page1")
        };

        var result = await model.OnPostAsync();

        var redirect = Assert.IsType<LocalRedirectResult>(result);
        Assert.Equal("/Page1", redirect.Url);
    }

    [Theory]
    [InlineData("/Page3", true, "/Page3")]
    [InlineData("https://example.com", false, "/Page1")]
    public async Task Login_only_honors_local_return_urls(string returnUrl, bool isLocal, string expected)
    {
        var signInManager = CreateSignInManager();
        signInManager.Setup(manager => manager.PasswordSignInAsync(
                "person@example.com", "ValidPass123!", false, true))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        var url = new Mock<IUrlHelper>();
        url.Setup(helper => helper.IsLocalUrl(returnUrl)).Returns(isLocal);
        url.Setup(helper => helper.Content("~/Page1")).Returns("/Page1");
        var model = new LoginModel(signInManager.Object)
        {
            Input = new LoginModel.InputModel { Email = "person@example.com", Password = "ValidPass123!" },
            ReturnUrl = returnUrl,
            Url = url.Object
        };

        var redirect = Assert.IsType<LocalRedirectResult>(await model.OnPostAsync());
        Assert.Equal(expected, redirect.Url);
    }

    private static Mock<SignInManager<ApplicationUser>> CreateSignInManager()
    {
        var userStore = new Mock<IUserStore<ApplicationUser>>();
        var userManager = new Mock<UserManager<ApplicationUser>>(
            userStore.Object,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());

        return new Mock<SignInManager<ApplicationUser>>(
            userManager.Object,
            Mock.Of<IHttpContextAccessor>(),
            Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            Mock.Of<ILogger<SignInManager<ApplicationUser>>>(),
            Mock.Of<IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>());
    }
}
