// Program8pg320PenniesForPay.cpp : This file contains the 'main' function. Program execution begins and ends there.
// page 320 program #8
// Pennies for pay
// Conor Mckenna
//

#include <iostream>
#include <iomanip>
#include <cmath>
using namespace std;

int main()
{
	
    const int INCREMENTAL_AMOUNT = 2;

    int numberOfDays;

    float dailySalary = .01,
        totalSalary = 0;

    cout << "\nEnter number of days: ";
    cin >> numberOfDays;
    while (numberOfDays <= 0 || numberOfDays > 31)
    {
        cout << "ERROR: number of days must be \n"
            << "a number between 1 and 31! \n" << endl;
           
    }

    cout << setw(5) << "   Day   "<< setw(10) << "   Amount Earned\n";
    cout << "----------------------------------\n";
    cout << setprecision(2) << fixed;

    for (int i = 0; i < numberOfDays; i++)
    {
        totalSalary += dailySalary;
        cout << setw(5) << (i + 1) << setw(10) << "$" << dailySalary << endl;
        dailySalary *= INCREMENTAL_AMOUNT;
    }

    cout << "\nTotal salary for " << numberOfDays;
    cout << " days = $" << totalSalary << endl;
    cout << endl;
	

		









}// end of main method

// Run program: Ctrl + F5 or Debug > Start Without Debugging menu
// Debug program: F5 or Debug > Start Debugging menu

// Tips for Getting Started: 
//   1. Use the Solution Explorer window to add/manage files
//   2. Use the Team Explorer window to connect to source control
//   3. Use the Output window to see build output and other messages
//   4. Use the Error List window to view errors
//   5. Go to Project > Add New Item to create new code files, or Project > Add Existing Item to add existing code files to the project
//   6. In the future, to open this project again, go to File > Open > Project and select the .sln file
