// program3-RomanNumeralConverter-pg602.cpp : This file contains the 'main' function. Program execution begins and ends there.
// conor mckenna
//program #3 Roman Numeral Converter page 602
//This program takes in a users input 0-20 and converters it into the roman numeral equivalent
//a loop will run continuously untill the user enters a sentinal value of 0 to quit.

#include <iostream>
#include <iomanip>
#include <string>
using namespace std;


int main()
{
    //create variables for the user and a constant range for an array
    const int ROMAN_NUMERALS = 20;
    
    int userInput;
    //create a string type array to hold the roman numerals
    //the roman numerals are in indices 1-21
    // index 0 is a whitespace
    string arrayRoman[ROMAN_NUMERALS + 1] =
    { " ", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII", "XIII", "XIV", "XV", "XVI", "XVII", "XVIII", "XIX", "XX"
    };

    //get user input and set up a do-while loop in order to process the sentinal value 0
    do {

        cout << " Please enter a number between 1 and 20 for the Roman Numeral equivalant," << endl;
        cout << " or enter '0' to exit the program here: ";
        cin >> userInput;

        while (userInput < 0 || userInput > 20) 
        {
            cout << " Invalid Entry! Please enter a number between 1-20 for the Roman Numeral Equivalant! " << endl;
            cout << " Or enter '0' to exit the program, here: ";
            cin >> userInput;
        }

        //create an if statment for if they decide to quit it imideitlly terminates

        if (userInput != 0) {

            cout << "\n\n Here is the Roman Numeral equivalant! " << "[ " << arrayRoman[userInput] << " ]\n\n" << endl;
        }
        else {
            cout << "\n\n Program terminated! Have a nice day!\n" << endl;
        }

     




    } while (userInput != 0);

    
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
