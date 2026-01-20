using Microsoft.Playwright;
using Reqnroll;


namespace UIAutomationFramework.Pages;

public class AdminPage : BasePage
{
    public AdminPage(IPage page) : base(page)
    {
    }
    
    private ILocator userNameTextBox => Page.GetByRole(AriaRole.Textbox, new() { Name = "Username" });
    private ILocator passwordTextBox => Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" });
    private ILocator loginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    
    public async Task<bool> IsUsernameTextBoxVisible()
    {
        await userNameTextBox.WaitForAsync();
        return await IsElementVisible(userNameTextBox);   
    }
    
    public async Task<bool> IsPasswordTextBoxVisible()
    {
        await userNameTextBox.WaitForAsync();
        return await IsElementVisible(passwordTextBox);
    }
    
    public async Task<bool> IsLoginButtonVisible()
    {
        await userNameTextBox.WaitForAsync();
        return await IsElementVisible(loginButton);   
    }
    


}