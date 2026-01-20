using Microsoft.Playwright;
using UIAutomationFramework.Pages;
using Reqnroll;

namespace UIAutomationFramework.Steps;

[Binding]
public class HomePageSteps
{
    
    private readonly HomePage _homePage;

    public HomePageSteps(HomePage homePage)
    {
        this._homePage = homePage;
    }
    
    [When("I nagivate to Admin Page")]
    public async Task WhenINagivateToAdminPage()
    {
        await _homePage.GotoAdminPage();
    }
    
    [Given("I open the homepage")]
    public async Task GivenIOpenTheHomepage()
    {
        await _homePage.GoToHomePage();
        
    }

    [Then("the home page should be displayed")]
    public async Task ThenTheHomePageShouldBeDisplayed()
    {
        await _homePage.PageLoadState();
    }

    [Then("I should see the Rooms section")]
    public async Task ThenIShouldSeeTheRoomsSection()
    {
        Assert.IsTrue(await _homePage.IsRoomsSectionVisible());
    }

    [Then("I should see at least one room listed")]
    public async Task ThenIShouldSeeAtLeastOneRoomListed()
    {
        Assert.IsTrue(await _homePage.IsRoomsThumbnailVisible());
    }

    [When("I open the first available room")]
    public async Task WhenIOpenTheFirstAvailableRoom()
    {
        await _homePage.ClickFirstBookNowButton();
    }

    [When("I navigate to the Contact section")]
    public async Task WhenINavigateToTheContactSection()
    {
        await _homePage.ClickContactMenuLink();
    }

    [When("I submit a contact message with:")]
    public async Task WhenISubmitAContactMessageWith(Reqnroll.Table table)
    {
        await _homePage.SubmitContactForm(table);
    }
    
    [When("I click Book Now button")]
    public async Task WhenIClickBookNowButton()
    {
        await _homePage.ClickBookNowButton();
    }

    [Then("I should see a contact submission success message")]
    public async Task ThenIShouldSeeAContactSubmissionSuccessMessage()
    {
        var message = await _homePage.ContactFormSubmitMessage();
        Assert.That(message.Contains("Thanks for getting in touch"));
    }

    [Then("I should see {string} validation error message")]
    public async Task ThenIShouldSeeValidationErrorMessage(string errorMessage)
    {
        var message = await _homePage.ContactFormSubmitError();
        Assert.That(message.Contains(errorMessage));
    }
    

    [Then("I should be scrolled to booking section")]
    public async Task ThenIShouldBeScrolledToBookingSection()
    {
        var url = await _homePage.GetCurrentUrl();
        Assert.That(url.Contains("#booking"));
    }

    [When("I fill availability for a valid date range")]
    public async Task WhenIFillAvailabilityForAValidDateRange()
    {
        var checkinDate = DateTime.Today.AddDays(7).ToString("dd/MM/yyyy");
        var checkoutDate = DateTime.Today.AddDays(14).ToString("dd/MM/yyyy");
        await _homePage.FillCheckinDateRange(checkinDate, checkoutDate);
    }

    [When("I click Check Availability Button")]
    public async Task WhenIClickCheckAvailabilityButton()
    {
        await _homePage.ClickCheckAvailabilityButton();
    }

    [Then("I should see available rooms displayed")]
    public async Task ThenIShouldSeeAvailableRoomsDisplayed()
    {
        var url = await _homePage.GetCurrentUrl();
        Assert.That(url.Contains("#booking"));
    }

    [When("I click the {string} header link")]
    public async Task WhenIClickTheHeaderLink(string link)
    {
        await _homePage.ClickHeaderLink(link);
    }

    [Then("I should be navigated to the {string} section")]
    public async Task ThenIShouldBeNavigatedToTheSection(string section)
    {
        var urlPath = section;
        var url = await _homePage.GetCurrentUrl();

        switch (urlPath)
        {
            case "Rooms":
                Assert.That(url.Contains("#rooms"));
                break;
            case "Booking":
                Assert.That(url.Contains("#booking"));
                break;
            case "Amenities":
                Assert.That(url.Contains("#amenities"));
                break;
            case "Location":
                Assert.That(url.Contains("#location"));
                break;
            case "Contact":
                Assert.That(url.Contains("#contact"));
                break;
            case "Admin":
                Assert.That(url.Contains("/admin"));
                break;
            default:
                throw new ArgumentException($"Unknown header menu item: {urlPath}");
        }
    }
}