using UIAutomationFramework.Pages;
using Reqnroll;

namespace UIAutomationFramework.Steps;

[Binding]
public class RoomPageSteps
{
    private readonly RoomPage _roomPage;

    public RoomPageSteps(RoomPage roomPage)
    {
        this._roomPage = roomPage;
    }
    
    [Then("I should see the room name")]
    public async Task ThenIShouldSeeTheRoomName()
    {
        Assert.IsTrue(await _roomPage.IsRoomTitleVisible());
    }

    [Then("I should see the room price")]
    public async Task ThenIShouldSeeTheRoomPrice()
    {
    
        Assert.IsTrue(await _roomPage.IsRoomPriceVisible());
        Assert.That(100, Is.EqualTo(await _roomPage.GetRoomPrice()));
    }

    [Then("I should see the room description")]
    public async Task ThenIShouldSeeTheRoomDescription()
    {
        Assert.IsTrue(await _roomPage.IsRoomDescriptionVisible());
        
    }

    [Then("I should see a Reserve Now button")]
    public async Task ThenIShouldSeeAReserveNowButton()
    {
        Assert.IsTrue(await _roomPage.IsReserveNowButtonVisible());
    }
    
    [When("I click Reserve Now button")]
    public async Task WhenIClickReserveNowButton()
    {
        await _roomPage.ClickReserveNowButton();
    }

    [When("I fill contact details with:")]
    public async Task WhenIFillContactDetailsWith(Reqnroll.Table table)
    {
        await _roomPage.ReserveRoom(table);
    }

    [Then("I should see booking confirmation message")]
    public async Task ThenIShouldSeeBookingConfirmationMessage()
    {
        Assert.IsTrue(await _roomPage.BookingConfirmation());
    }
}