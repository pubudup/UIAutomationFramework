using Microsoft.Playwright;

namespace UIAutomationFramework.Pages;

public class BasePage
{
    protected readonly IPage Page;
    public IPage page => Page;

    public BasePage(IPage page)
    {
        Page = page;
    }

    public async Task<string> GetCurrentUrl()
    {
        return Page.Url;
    }
    
    public async Task<bool> IsElementVisible(ILocator locator)
    {
        return await locator.IsVisibleAsync();
    }
    
    
}