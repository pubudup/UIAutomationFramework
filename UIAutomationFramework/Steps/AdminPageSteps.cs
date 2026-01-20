using UIAutomationFramework.Pages;
using Reqnroll;

namespace UIAutomationFramework.Steps;

[Binding]
public class AdminPageSteps
{
    
    private readonly AdminPage _adminPage;
    private readonly HomePage _homePage;
    
    public AdminPageSteps(AdminPage adminPage)
    {
        this._adminPage = adminPage;
    }

    [Then("username field should be visible")]
    public async Task ThenUsernameFieldShouldBeVisible()
    {
        Assert.True(await _adminPage.IsUsernameTextBoxVisible());
    }

    [Then("password field should be visible")]
    public async Task ThenPasswordFieldShouldBeVisible()
    {
        Assert.True(await _adminPage.IsPasswordTextBoxVisible());
    }

    [Then("login button should be visible")]
    public async Task ThenLoginButtonShouldBeVisible()
    {
        Assert.True(await _adminPage.IsLoginButtonVisible());
    }
}