using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

public class Tests
{
    [Test]
    public async Task LoginTest()
    {
        IPlaywright playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        IBrowser browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });

        IPage page = await browser.NewPageAsync();

        await page.GotoAsync("https://www.saucedemo.com/");
        

        await page.FillAsync("#user-name", "standard_user");
        await page.FillAsync("#password", "secret_sauce");

        await page.ClickAsync("#login-button");
        await page.WaitForTimeoutAsync(10000);

        //await page.WaitForTimeoutAsync(5000);
    }
}