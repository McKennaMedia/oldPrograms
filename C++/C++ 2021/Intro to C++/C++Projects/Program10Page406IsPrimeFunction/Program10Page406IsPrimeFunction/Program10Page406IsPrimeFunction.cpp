// Program10Page406IsPrimeFunction.cpp : This file contains the 'main' function. Program execution begins and ends there.
//program 11 is prime function
//this function takes a user input and check if it is a prime number or not
//Conor Mckenna

#include <iostream>
#include <iomanip>
using namespace std;

bool isPrime(int long number);

int main()
{	//create variables to hold both inputs from user
	//one to control the do while loop
	//and another to get the input for the number to be checked
	//create a bool flag named not prime
	int long userInput;
	char userInput2;
	bool notPrime;

	//create a do while loop which will allow the user to check multiple numbers before terminating
	do {
		cout << "Enter an integer to find out if it's a prime number below!\n";
		cin >> userInput;
		//call the is prime function inside the if statment if it returns true then
		//display that the number is prime
		if (isPrime(userInput)) {
			cout << "(" << userInput << ") is a prime number!";
		}
		//if the if statement comes back false display to the user
		//that the number is not a prime number
		else 
			cout << "(" << userInput << ") is not a prime number!";
		//ask the user if they would like to check another number
		//if they do they enter y or Y
		//if they don't want to check another number enter anything else
		cout << "\nWould you like to test another number? If you would enter ( Y or y ).\n";
		cout << "Exit by entering ( n or N ) below!\n";
		cin >> userInput2;

	} while (userInput2 == 'y' || userInput2 == 'Y');//end of the do-while loop
	//display a message to user "Terminated"
	cout << "Program Terminated!";

		return 0;
}


 bool isPrime(int long number) {
	 if (number % 2 == 0) {
		 return false;
	 }
	 else {
		 return true;
	 }
}



