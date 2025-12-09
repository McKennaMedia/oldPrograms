// Program2RomanNumeralConverter.cpp : This file contains the 'main' function. Program execution begins and ends there.
//Program 2 page 240 roman numeral converter
//conor mckenna

#include <iostream>
using namespace std;

int main()
{    // create a variable for the users input
    int userInput;
    // give user directions to operate this program
    cout << "Please enter a digit between 1 and 10 to convert it to its Roman Numeral equivalant here: ";
    cin >> userInput; // assign the variable to the users input

    //create a switch statement to assign the input digit to the equivalant Roman Numeral
    switch (userInput)
    {
    case 1: cout << "\nThe Roman Numeral equivalant to 1 is 'I'\n";
        break;
    case 2: cout << "\nThe Roman Numeral equivalant to 2 is 'II'\n";
        break;
    case 3: cout << "\nThe Roman Numeral equivalant to 3 is 'III'\n";
        break;
    case 4: cout << "\nThe Roman Numeral equivalant to 4 is 'IV'\n";
        break;
    case 5: cout << "\nThe Roman Numeral equivalant to 5 is 'V'\n";
        break;
    case 6: cout << "\nThe Roman Numeral equivalant to 6 is 'VI'\n";
        break;
    case 7: cout << "\nThe Roman Numeral equivalant to 7 is 'VII'\n";
        break;
    case 8: cout << "\nThe Roman Numeral equivalant to 8 is 'VIII'\n";
        break;
    case 9: cout << "\nThe Roman Numeral equivalant to 9 is 'IX'\n";
        break;
    case 10: cout << "\nThe Roman Numeral equivalant to 10 is 'X'\n";
        break;
    default: cout << "\nInput is invalid! Please enter a positive digit between 1 and 10.\n";
        break;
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
