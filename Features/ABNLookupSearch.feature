Feature: ABN Lookup Search

  As a user of the ABN Lookup website
  I want to search for businesses using their ABN
  So that I can view their registration details

  Scenario: Search by valid ABN returns business details
    Given I am on the ABN Lookup homepage
    When I enter "51824753556" into the search field
    And I click the search button
    Then I should see the business name "AUSTRALIAN TAXATION OFFICE" displayed
