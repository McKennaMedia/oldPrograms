// program11page321MembershipFeesIncrease.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    const double MEMBERSHIP_FEE = 3000.0; //3,000 per year
    const double FEE_INCREASE = .03; // they want to raise it by 3% each year for the next 5 years
    const int YEARS = 5; // the amount of years they wish to increase their rates
  
    
    double newRate = MEMBERSHIP_FEE; // the new membership rate
   

    cout << setw(5) << "Year   " << setw(5) << " New Rate\n";
    cout << "----------------------------------\n";
    cout << fixed << showpoint << setprecision(2);

    for (int i = 0; i < YEARS; i++)
    {
        // newRate = 3000 + (3000 * 0.03) for the first time through
        // second time through it would be 3000 + (3090 * 0.03)
        //third time though it would be 3000 + (3182.7 * 0.03) and so forth
        newRate += (newRate * FEE_INCREASE);
        cout << setw(3) << (i + 1) << setw(5) << "$" << newRate << endl;
    }
        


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
