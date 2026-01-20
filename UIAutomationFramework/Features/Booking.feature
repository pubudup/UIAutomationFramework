Feature: Room Reservation UI Tests
    
    Background:
        Given I open the homepage
        
    @happy_path
    Scenario: Complete a booking successfully
        When I open the first available room
        And I click Reserve Now button
        And I fill contact details with:
          | firstname | lastname | email               | phone       |
          | Pubudu    | Tester   | pubudu@testmail.com | 07123456789 | 
        And I click Reserve Now button
        Then I should see booking confirmation message

    @smoke
    Scenario: Clicking book now button
        When I click Book Now button
        Then I should be scrolled to booking section
        
    @smoke
    Scenario Outline: User can navigate using header links
        When I click the "<link>" header link
        Then I should be navigated to the "<section>" section
        Examples:
          | link      | section   |
          | Rooms     | Rooms     |
          | Booking   | Booking   |
          | Amenities | Amenities |
          | Location  | Location  |
          | Contact   | Contact   |
          | Admin     | Admin     |
            
    @smoke @ui
    Scenario: Home page loads and shows rooms
        Then the home page should be displayed
        And I should see the Rooms section
        And I should see at least one room listed

    @smoke @ui
    Scenario: Room details page shows essential information
        When I open the first available room
        Then I should see the room name
        And I should see the room price
        And I should see the room description
        And I should see a Reserve Now button 
    
    @smoke   
    Scenario: Submit a valid contact message successfully
        When I navigate to the Contact section
        And I submit a contact message with:
          | name          | email               | phone       | subject         | message                         |
          | Pubudu Tester | pubudu@testmail.com | 07123456789 | Booking enquiry | Hi, I have a question about room reservation in London next month |
        Then I should see a contact submission success message
        
    @negative    
    Scenario Outline: Contact form shows validation errors for invalid inputs
      When I navigate to the Contact section
      And I submit a contact message with:
        | name   | email   | phone   | subject   | message   |
        | <name> | <email> | <phone> | <subject> | <message> |
      Then I should see "<error>" validation error message
        Examples:
          | case            | name          | email               | phone                    | subject         | message                         | error                                      |
          | Phone too short | Pubudu Tester | pubudu@testmail.com | 07123                    | Booking enquiry | Hi, I have a question about ... | Phone must be between 11 and 21 characters |
          | Phone too long  | Pubudu Tester | pubudu@testmail.com | 071234567890123456789012 | Booking enquiry | Hi, I have a question about ... | Phone must be between 11 and 21 characters |
          | Phone blank                  | Pubudu Tester | pubudu@testmail.com |             | Booking enquiry | Hi, I have a question about ...  | Phone may not be blank                |
          | Subject too short            | Pubudu Tester | pubudu@testmail.com | 07123456789 | Hey             | Hi, I have a question about ...  | Subject must be between 5 and 100     |
          | Subject blank                | Pubudu Tester | pubudu@testmail.com | 07123456789 |                 | Hi, I have a question about ...  | Subject may not be blank              |
          | Email blank                  | Pubudu Tester |                     | 07123456789 | Booking enquiry | Hi, I have a question about ...  | Email may not be blank                |
          | Name blank                   |               | pubudu@testmail.com | 07123456789 | Booking enquiry | Hi, I have a question about ...  | Name may not be blank                 |
          | Message blank                | Pubudu Tester | pubudu@testmail.com | 07123456789 | Booking enquiry |                                  | Message may not be blank              |
          | Message too short            | Pubudu Tester | pubudu@testmail.com | 07123456789 | Booking enquiry | Too short msg                     | Message must be between 20 and 2000   |
         
    @smoke @ui
    Scenario: Verify admin page login elements are visible
        When I nagivate to Admin Page
        Then username field should be visible
        And password field should be visible
        And login button should be visible
        
    
        
