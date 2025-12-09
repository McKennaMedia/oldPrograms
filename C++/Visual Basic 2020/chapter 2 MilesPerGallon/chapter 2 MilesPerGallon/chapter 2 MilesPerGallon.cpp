// chapter 2 MilesPerGallon.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <iostream>
using namespace std;

int main()
{
	const float MilesDriven = 312,  // create variables for gas in tank and miles driven
				GasInTank = 16; 

	float mpg = MilesDriven / GasInTank;  // find mpg by dividing miles driven by the amount of gas in the tank
	// Let the user know what is going on
	// Show the user how the cars mpg ratio.
	cout << endl;
	cout << "This car's gas tank can hold 16 gallons of gas and\n";
	cout << "you can expect to travel 312 miles on one tank.\n";
	cout << "This car gets approximatly " << mpg << " miles per gallon depending on your trip.\n";
	cout << endl;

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
