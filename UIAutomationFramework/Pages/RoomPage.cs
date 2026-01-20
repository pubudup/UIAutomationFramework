using Microsoft.Playwright;
using Reqnroll;


namespace UIAutomationFramework.Pages;

public class RoomPage: BasePage
{
    public RoomPage(IPage page) : base(page) {}
    private ILocator roomTitle => Page.GetByRole(AriaRole.Heading, new() { Name = "Single Room" });
    private ILocator roomPrice => Page.GetByText("£").First;
    private ILocator roomDescription => Page.Locator("#root-container > div > div.container.my-5 > div > div.col-lg-8.mb-4.mb-lg-0 > div:nth-child(3) > p").First;

    private ILocator reserveFirstName => Page.GetByRole(AriaRole.Textbox, new() { Name = "Firstname" });
    private ILocator reserveLastName => Page.GetByRole(AriaRole.Textbox, new() { Name = "Lastname" });
    private ILocator reserveEmail => Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" });
    private ILocator reservePhone => Page.GetByRole(AriaRole.Textbox, new() { Name = "Phone" });
    private ILocator reserveNowButton => Page.GetByRole(AriaRole.Button, new() { Name = "Reserve Now" });
    private ILocator bookingConfirmHeader => Page.GetByRole(AriaRole.Heading, new() { Name = "Booking Confirmed" });
    private ILocator bookingConfirmMessage => Page.GetByText("Your booking has been");
    private ILocator returnHomeButton => Page.GetByRole(AriaRole.Link, new() { Name = "Return home" });
    
    public async Task<bool> IsRoomTitleVisible()
    {
        await roomTitle.WaitForAsync();
        return await IsElementVisible(roomTitle);   
    }
    
    public async Task<bool> IsRoomPriceVisible()
    {
        await roomPrice.WaitForAsync();
        return await IsElementVisible(roomPrice);   
    }

    public async Task<double> GetRoomPrice()
    {   var price = (await roomPrice.InnerTextAsync()).Replace("£", "");
        return double.Parse(price);
    }

    public async Task<bool> IsRoomDescriptionVisible()
    {
        await roomDescription.WaitForAsync();
        var desc = await roomDescription.InnerTextAsync();
        Console.WriteLine("Description:::"+ desc);
        return await IsElementVisible(roomDescription);
    }

    public async Task<bool> IsReserveNowButtonVisible()
    {
        await reserveNowButton.WaitForAsync();
        return await IsElementVisible(reserveNowButton);
    }

    public async Task ClickReserveNowButton()
    {
        reserveNowButton.ClickAsync();
    }

    public async Task ReserveRoom(Table table)
    {
        var row = table.Rows[0];
        var firstName = row["firstname"].ToString();
        var lastName = row["lastname"].ToString();
        var email = row["email"].ToString();
        var phone = row["phone"].ToString();
        
        await reserveFirstName.FillAsync(firstName);
        await reserveLastName.FillAsync(lastName);
        await reserveEmail.FillAsync(email);
        await reservePhone.FillAsync(phone);
        await ClickReserveNowButton();
    }

    public async Task<bool> BookingConfirmation()
    {
        Thread.Sleep(5000);
        var confirmHeaderDisplayed = await bookingConfirmHeader.IsVisibleAsync();
        var  confirmMessageDisplayed = await bookingConfirmMessage.IsVisibleAsync();
        var returnToHomeButtonDisplayed = await returnHomeButton.IsVisibleAsync();
        if (confirmHeaderDisplayed == true && confirmMessageDisplayed == true  && returnToHomeButtonDisplayed == true)
            return true;
        return false;
    }
}