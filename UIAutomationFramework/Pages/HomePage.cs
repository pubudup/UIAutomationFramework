using Microsoft.Playwright;
using Reqnroll;


namespace UIAutomationFramework.Pages;

public class HomePage: BasePage
{
    public HomePage(IPage page) : base(page) {}
    private ILocator headerTitle => Page.GetByRole(AriaRole.Link, new() { Name = "Shady Meadows B&B" });
    private ILocator roomsTitle => Page.GetByRole(AriaRole.Heading, new() { Name = "Our Rooms" });
    private ILocator firstRoomThumbnail => Page.GetByRole(AriaRole.Img, new() { Name = "Single Room" }).First;
    private ILocator firstRoomBookNowButton => Page.GetByRole(AriaRole.Link, new() { Name = "Book now" }).Nth(1);
    private ILocator contactMenuLink => Page.Locator("#navbarNav").GetByRole(AriaRole.Link, new() { Name = "Contact" });
    private ILocator contactFormNameText => Page.GetByTestId("ContactName");
    private ILocator contactFormEmailText => Page.GetByTestId("ContactEmail");
    private ILocator contactFormPhoneText => Page.GetByTestId("ContactPhone");
    private ILocator contactFormSubjectText => Page.GetByTestId("ContactSubject");
    private ILocator contactFormMessageText => Page.GetByTestId("ContactDescription");
    private ILocator contactFormSubmitButton => Page.GetByRole(AriaRole.Button, new() { Name = "Submit" });
    private ILocator contactFormSubmitError => Page.Locator("div.alert.alert-danger");
    private ILocator bookNowButton => Page.GetByRole(AriaRole.Link, new() { Name = "Book Now", Exact = true });
    private ILocator checkInDateText => Page.GetByRole(AriaRole.Textbox).First;
    private ILocator checkOutDateText => Page.GetByRole(AriaRole.Textbox).Nth(1);
    private ILocator checkAvailabilityButton => Page.GetByRole(AriaRole.Button, new() { Name = "Check Availability" });
    private ILocator contactFormSuccessMessage =>
        Page.GetByRole(AriaRole.Heading, new() { Name = "Thanks for getting in touch" });

    private ILocator headerRooms => Page.Locator("#navbarNav").GetByRole(AriaRole.Link, new() { Name = "Rooms" });
    private ILocator headerBooking => Page.Locator("#navbarNav").GetByRole(AriaRole.Link, new() { Name = "Booking" });
    private ILocator headerAmenties => Page.GetByRole(AriaRole.Link, new() { Name = "Amenities" });
    private ILocator headerLocation => Page.GetByRole(AriaRole.Link, new() { Name = "Location" });
    private ILocator headerContact => Page.Locator("#navbarNav").GetByRole(AriaRole.Link, new() { Name = "Contact" });
    private ILocator headerAdmin => Page.GetByRole(AriaRole.Link, new() { Name = "Admin", Exact = true });
    
    
    
    public async Task GoToHomePage()
    {
        await Page.GotoAsync("/");
    }

    public async Task PageLoadState()
    {
        await headerTitle.WaitForAsync();
    }

    public async Task<bool> IsRoomsSectionVisible()
    {
        await headerTitle.WaitForAsync();
        return await IsElementVisible(roomsTitle);   
    }
    
    public async Task<bool> IsRoomsThumbnailVisible()
    {
        await firstRoomThumbnail.WaitForAsync();
        return await IsElementVisible(firstRoomThumbnail);   
    }
    
    public async Task ClickFirstRoomThumbnail()
    {
        await firstRoomThumbnail.ClickAsync();
    }

    public async Task ClickFirstBookNowButton()
    {
        await firstRoomBookNowButton.ClickAsync();
    }

    public async Task ClickContactMenuLink()
    {
        await contactMenuLink.ClickAsync();
    }

    public async Task SubmitContactForm(Table table)
    {
        var row = table.Rows[0];
        var name = row["name"].ToString();
        var email = row["email"].ToString();
        var phone = row["phone"].ToString();
        var address = row["subject"].ToString();
        var city = row["message"].ToString();

        await contactFormNameText.FillAsync(name);
        await contactFormEmailText.FillAsync(email);
        await contactFormPhoneText.FillAsync(phone);
        await contactFormSubjectText.FillAsync(address);
        await contactFormMessageText.FillAsync(city);
        await contactFormSubmitButton.ClickAsync();
    }

    public async Task<string> ContactFormSubmitMessage()
    {
        return await contactFormSuccessMessage.InnerTextAsync();
    }

    public async Task<string> ContactFormSubmitError()
    {
        Console.WriteLine("ERROR:::"+ await contactFormSubmitError.InnerTextAsync());
        return await contactFormSubmitError.InnerTextAsync();
    }

    public async Task GotoAdminPage()
    {
        await headerAdmin.ClickAsync();
    }


    public async Task ClickBookNowButton()
    {
        await bookNowButton.ClickAsync();
    }

    public async Task FillCheckinDateRange(string checkinDate, string checkoutDate)
    {
        await checkInDateText.FillAsync(checkinDate);
        await checkOutDateText.FillAsync(checkoutDate);
    }

    public async Task ClickCheckAvailabilityButton()
    {
        await checkAvailabilityButton.ClickAsync();
    }

    public async Task ClickHeaderLink(string link)
    {
        string headerMenuItem = link;

        switch (headerMenuItem)
        {
            case "Rooms":
                await headerRooms.ClickAsync();
                break;
            case "Booking":
                await headerBooking.ClickAsync();
                break;
            case "Amenities":
                await headerAmenties.ClickAsync();
                break;
            case "Location":
                await headerLocation.ClickAsync();
                break;
            case "Contact":
                await headerContact.ClickAsync();
                break;
            case "Admin":
                await headerAdmin.ClickAsync();
                break;
            default:
                throw new ArgumentException($"Unknown header menu item: {headerMenuItem}");
                
        }
    }
}