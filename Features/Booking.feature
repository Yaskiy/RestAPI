Feature: Booking Management
  As a user
  I want to create and manage bookings
  So that I can reserve accommodations

  Scenario: Create a new booking with valid data
    Given I have booking data with the following details
      | firstname | lastname | totalprice | depositpaid | additionalneeds |
      | Omowunmi  | Afolabi  | 111        | true        | Lunch           |
    And I have booking dates with the following details
      | checkin    | checkout   |
      | 2022-01-01 | 2023-01-01 |
    When I post the booking to the API
    Then the booking should be created successfully
    And the response should contain the booking details
    And firstname should be "Omowunmi"
    And lastname should be "Afolabi"

  Scenario: Update an existing booking with new guest details
    Given I have a booking ID of 1
    And I have booking data with the following details
      | firstname | lastname | totalprice | depositpaid | additionalneeds |
      | Musa      | Afolabi  | 178        | false       | Dinner          |
    And I have booking dates with the following details
      | checkin    | checkout   |
      | 2023-06-01 | 2023-06-15 |
    When I update the booking via PUT request
    Then the booking should be updated successfully
    And firstname should be "Musa"
    And lastname should be "Afolabi"

  Scenario: User authentication with valid credentials
    Given I have valid admin credentials
    When I attempt to login
    Then the login should be successful
    And I should receive an authentication token
