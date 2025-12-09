// Chapter3Program3Page150HousingCost.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
	double rent, phone, internet, utilities, cable; // create variables for their expenses
// create a variable to hold the monthly cost and yearly cost for the users bills
	double monthlyCost, annualCost;


	//get inputs for our variables for the users expenses
	cout << "Enter the amount you pay for your rent or morgage per month here: ";
	cin >> rent;
	cout << "Please enter the amount you pay per month for your phone service here: ";
	cin >> phone;
	cout << "Please enter the amount you pay per month for your internet services here: ";
	cin >> internet;
	cout << "Please enter the amount you pay per month for your utilities bill here: ";
	cin >> utilities;
	cout << "Please enter the amount you pay per month for your cable provider here: ";
	cin >> cable;

	//calculate the users total bill per month and per year
	monthlyCost = rent + phone + internet + utilities + cable;
	annualCost = (rent + phone + internet + utilities + cable) * 12;

	//Give the user there total cost per month and per year to, two decimal places

	cout << fixed << showpoint << setprecision(2);
	cout << "Your monthly balence is $" << monthlyCost << ", and your annual cost will be $" << annualCost;

	return 0;
}

// Run program: Ctrl + F5 or Debug > Start Without Debugging menu
// Debug program: F5 or Debug > Start Debugging menu

// Tips for Getting Started: 
//   1. Use the Solution Explorer window to add/manage files
//   2. Use the Team Explorer window to connect to source control
//   3. Use the Output window to see build output and other messages
//   4. Use the Error List window to view errors
//   5. Go to Project > Add New Item to create new code files, or Project > Add Existing Item to add existing code files to the project
//   6. In the future, to open this project again, go to File > Open > Project and select the .sln file
