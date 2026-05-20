Feature: BwappLogin

A short summary of the feature

@Login
Scenario: Login with valid credentials
    Given user is on bWAPP login page
    When user enters username "bee"
    And user enters password "bug"
    And user clicks on login button
    Then user is redirected to bWAPP portal


# Je ne comprends pas car il fonctionne en debug mais quand je le lance normale ben ça ne fonctionne pas
@Logout
Scenario: Logout after valid login
    Given user is on bWAPP login page
    When user enters username "bee"
    And user enters password "bug"
    And user clicks on login button
    And user clicks on logout button
    Then user is redirected to bWAPP login page

@Info
Scenario: Open bWAPP info page
    Given user is on bWAPP login page
    When user clicks on info menu
    Then user is redirected to bWAPP info page


@LoginTable
Scenario Outline: Login with multiple credentials
    Given user is on bWAPP login page
    When user enters username "<username>"
    And user enters password "<password>"
    And user clicks on login button
    Then user should be on page "<expectedTitle>"

Examples:
    | username | password | expectedTitle  |
    | bee      | bug      | bWAPP - Portal |
    | wrong    | bug      | bWAPP - Login  |
    | bee      | wrong    | bWAPP - Login  |
