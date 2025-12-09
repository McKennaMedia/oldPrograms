// AdvancedC++Program1ChargeAccountValidation-pg655.cpp : This file contains the 'main' function. Program execution begins and ends there.
//Program #1 Charge Account Validation page 655
// This program uses a linear search to check if a charge account number is valid
//Conor Mckenna


#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
	//function prototype
	bool searchKey(int[], int, int);
	
	
	//do-while, control
	char again;

	const int arraySize = 18;
	//intialize an array with the account numbers
	int accountNumbers[arraySize] = { 5658845, 4520125, 7895122, 8777541, 8451277, 1302850, 8080152, 4562555, 5552012, 5050552, 7825877, 1250255,
	1005231, 6545231, 3852085, 7576651, 7881200, 4581002 };

	//get user input
	//check if the input is in our array
	//if not display invalid message
	//if found display valid message

	//set up variables for user input
	int userInput;
	//do-while loop to make sure their input is 7 digits, if not loop again
	do {
		//ask user for intial input
		cout << "\nEnter your seven-digit Charge Account Number here: ";
		cin >> userInput;

		//call the function searchKey which returns true/false if it was found or not
		//use it as a condition in an if statement
		if (searchKey(accountNumbers, arraySize, userInput)) {
			cout << "\nYour Charge Account Number is Valid!" << endl;

		}
		else {
			cout << "\nYour Charge Account Number is Invalid, please try again!" << endl;
			cout << "Make sure you entered your Account Number correctly!" << endl;
		}
		//ask user if they want to repeat
		cout << "\n\nWould you like to enter another Account Number? Y for yes or N for no, here: ";
		cin >> again;

	} while (again == 'y' || again == 'Y');

}

//linear Search method, 3 parameters, the array, the size of the array, the user input to check for

bool searchKey(int array[], int size, int input) {
	//variables for the linear search
	int index = 0;
	int position = -1;
	bool isFound = false;

	//while loop
	while (index < size && !isFound) {
		if (array[index] == input) 
		{
			isFound = true;
			position = index;
		}
		index++;
	}
	return isFound;

}
