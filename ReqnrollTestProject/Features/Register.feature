Feature: Register UI Tests (Random data + Validations)

  Background:
    Given I am on the Register page
    Given I generate random registration data
     When I register using generated data

  @Positive
  Scenario: TC_UI_REG_001 - Register with auto-generated user should succeed
    #Given I generate random registration data
    #When I register using generated data
    Then the registration should be successful


  @Negative
 Scenario: TC_UI_REG_LINQ_003 - Real UI: register user then duplicate username after logout
    #And I generate a unique username and email
    #When I register using generated data
    Then the registration should be successful
    And the generated username should be stored (LINQ check)

    When I logout
    Given I am on the Register page
    When I try to register again with the same generated username and a new email
    Then I should see username already taken error for the generated username
#
#  @Negative
#  Scenario: TC_UI_REG_006 - Invalid password format shows error
#    Given I generate random username only
#    When I enter the username as generated
#    And I enter registration email "validemail@s.com"
#    And I enter registration password "Test"
#    And I enter confirm password "Test"
#    And I click the Register button
#    Then I should see a Password validation error