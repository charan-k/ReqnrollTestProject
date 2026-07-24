Feature: login

Testing the login feature of application

@login
Scenario: Test login with valid credentials
	Given I click the login link	
	When I enter the username as "admin" and Password as "password"
	And I click the login button
	Then I should be logged in successfully
	
@login
Scenario: Test login with Invalid credentials
	Given I click the login link	
	When I enter the username as "admin" and Password as "invalid password"
	And I click the login button
	Then I should be logged in successfully
