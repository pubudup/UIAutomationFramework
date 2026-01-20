using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

namespace UIAutomationFramework.Hooks;

[Binding]
public class Hooks
{
    private readonly IObjectContainer _objectContainer;
    
    public Hooks(IObjectContainer objectContainer) {
        _objectContainer = objectContainer;
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        var baseUrl = config["TestSettings:BaseUrl"]
                      ?? throw new InvalidOperationException("BaseUrl not configured");
 
        IPlaywright playwright = await Playwright.CreateAsync();
        IBrowser browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
        IBrowserContext browserContext = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = baseUrl
        });
        
        IPage page = await browserContext.NewPageAsync();
        _objectContainer.RegisterInstanceAs(playwright);
        _objectContainer.RegisterInstanceAs(browser);
        _objectContainer.RegisterInstanceAs(browserContext);
        _objectContainer.RegisterInstanceAs(page);
        
    }



    [AfterScenario]
    public async Task AfterScenario(IPlaywright playwright, IBrowser browser, IBrowserContext browserContext, IPage page)
    {
        await page.CloseAsync();
        await browserContext.CloseAsync();
        await browser.CloseAsync();
        playwright.Dispose();
    }
}