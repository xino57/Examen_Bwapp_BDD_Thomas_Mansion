Feature: Create bWAPP user

  Scenario: Create user with valid information
    Given user is on bWAPP new user page
    When user enters new user login "testuser"
    And user enters new user email "testuser1@test.com"
    And user enters new user password "Password3"
    And user confirms new user password "Password3"
    And user enters new user secret "my secret answer"
    And user clicks on create user button
    Then user is created successfully