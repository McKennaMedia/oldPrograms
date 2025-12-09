// Program9SoftwareSales.cpp : This file contains the 'main' function. Program execution begins and ends there.
//Software Sales page 241 problem 9
//conor mckenna

#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    //create some constants for the price and discounts
    const double PRICE = 199.0, DISCOUNT_20 = 0.20, DISCOUNT_30 = 0.30, DISCOUNT_40 = 0.40, DISCOUNT_50 = 0.50;

    //create a variable for user input
    double userInput;
    double charges;

    //get user input for the quantity of the item they wish to purchase.
    cout << "If you buy in bulk you will recieve a discount \n"
        "20% discount for a quantity between 10-19, \n"
        "30% discount for a quantity between 20-49, \n"
        "40% discount for a quantity between 50-99, and lastly \n"
        "50% discount for a quantity of atleast 100 or more!\n";
    cout << "Please enter the quantity you wish to purchase here: ";
    cin >> userInput;

    // create the total variable
    double total = userInput * PRICE;

    //create a variable to hold the discount and it can be used to subtract from the finalTotal
    double discount20 = total * DISCOUNT_20;
    double discount30 = total * DISCOUNT_30;
    double discount40 = total * DISCOUNT_40;
    double discount50 = total * DISCOUNT_50;

    //Final Total variable include the discount
    double finalTotal20 = total - discount20, finalTotal30 = total - discount30,
        finalTotal40 = total - discount40, finalTotal50 = total - discount50;

    //set the formatting for numeric output
    cout << fixed << showpoint << setprecision(2);

    if (userInput >= 1 && userInput <= 9)
    {
        charges = total;
        cout << "\nSorry! you don't qualify for a discount, and your total is: $" << charges << endl;
        
    }
    else if (userInput >= 10 && userInput <= 19)
    {
        charges = finalTotal20;
        cout << "\nYou qualify for our 20% discount, and your total is: $" << charges << endl;
        
    }
    else if (userInput >= 20 && userInput <= 49)
    {
        charges = finalTotal30;
        cout << "\nYou qualify for our 30% discount, and your total is: $" << charges << endl;
        
    }
    else if (userInput >= 50 && userInput <= 99)
    {
        charges = finalTotal40;
        cout << "\nYou qualify for our 40% discount, and your total is: $" << charges << endl;
        
    }
    else if (userInput >= 100)
    {
        charges = finalTotal50;
        cout << "\nYou qualify for our 50% discount, and your total is: $" << charges << endl;
        
    }
    else
        cout << "\nInvalid entery! Please enter a positive number for your quantity!" << endl;

    cout << "\nHave a good day!\n" << endl;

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
