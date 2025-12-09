// Chapter7-Program1-Date.cpp : This file contains the 'main' function. Program execution begins and ends there.
//Chapter 7, Program #1, Date
//
//Conor Mckenna

#include <iostream>
#include <String>
using namespace std;

//create a class named Date, it stores the month, day, and year as int data types
//delcare the class Date
class Date {

    //data fields for the variables
private:
    int month;
    int day;
    int year;

public:
    //create a three-parameter default constructor that will initialize all of the variables for which the user will enter
    //the default values are 1/1/2001

    Date(int m = 1, int d = 1, int y = 2001);

    //create 3 print functions to display the date in a different format
    //first print function
    void printFunction1();
    //second print function
    void printFunction2();
    //third print function
    void printFunction3();

    //create a function that gets the month's name
    string getMonthName();

};
//this section implements the date class
//create a copnstructor that takes in the month,day, and year into the parameter

Date::Date(int m, int d, int y) {
    month = m;
    day = d;
    year = y;
}//end of the constructor for Date

//*******************************************************************************************

//this function is the print Function 1 and it's formate is mm/dd/yy
void Date::printFunction1() {
    int yy = year % 100;
    if (yy < 10) {
        cout << month << "/" << day << "/0" << yy << endl;

    }
    else {
        cout << month << "/" << day << "/" << yy << endl;
    }
}//end of print function 1

//******************************************************************************************

//create a print function 2 with the format of month, dd, yyyy
void Date::printFunction2() {
    cout << getMonthName() << " " << day << ", " << year << endl;
}//end of print function 2

//******************************************************************************************

//create a print function 3 with the format of  dd, month, yyyy
void Date::printFunction3() {
    cout << day << " " << getMonthName() << " " << year << endl;
}//end of print function 3

//*******************************************************************************************

//create a function that returns the month's name.
//use a switch case to determine the name of the month

string Date::getMonthName() {
    //the user will enter a number from 1-12 
    //depending on which number they enter 
    //this function will return the name of the month
    switch (month) {
    case 1: return ("January");
    case 2: return ("February");
    case 3: return ("March");
    case 4: return ("April");
    case 5: return ("May");
    case 6: return ("June");
    case 7: return ("July");
    case 8: return ("August");
    case 9: return ("September");
    case 10: return ("October");
    case 11: return ("November");
    case 12: return ("December");

    }// end of switch
}//end of getMonthName function which returns the name of the month

//*******************************************************************************************

//this function will determine whether or not the year is a leap year or not
//it will return a bool statement, true mean it is a leap year false is not a leap year

bool leapYear(int year) {
    //it will return true if the year is disible by 400
    if (year % 400 == 0) {
        return true;
    }
    //else/if return false if it is divisible by 100
    else if (year % 100 == 0) {
        return false;
    }
    //else/if return true if it is divisable by 4
    else if (year % 4 == 0) {
        return true;
    }
    //else return false
    else {
        return false;
    }//end of if/else/if statements
}//end of leapYear function

//******************************************************************************************

//main function that calls all the other functions
int main()
{
    //initialize the variables
    int m;//this varible is for the month
    int d;//this is for the day
    int y; //this is for the year
    char userInput; // this stores the userInput to control the loop

    bool isValid; // this is for checking if it is a leap year
    //create a bool variable for a while loop, this will determine if the program reiterates
    bool doAgian = true;
    while (doAgian) {
        //get user input for the month
        cout << "Please enter a month, from 1-12, here: ";
        cin >> m;

        //get user input for the day
        cout << "Please enter your desired day here: ";
        cin >> d;

        //get user input for the year
        cout << "Please enter your desired year here: ";
        cin >> y;

        //check the user's input for validity

        //check month is between 1 and 12

        if (m < 1 || m > 12) {
            isValid = false;
        }

        //check days

        // month 2 is 28 days unless its a leep year than 29
        //check if the user input for februray's day value is less then 28
        else if (m == 2 && d == 29 && !leapYear(y)) {
           isValid = false;
        }
        else if ((m == 2) && (d < 1 || d > 29)) {
            isValid = false;
        }

        // check month 1, 3, 5, 7, 8, 10, 12 for 1-31
        else if ((m == 1 || m == 3 || m == 5 || m == 7 || m == 8 || m == 10 || m == 12) && (d < 1 || d > 31)) {
            isValid = false;
        }

        //check month 4, 6, 9, 11 for 1-30
        else if ((m == 4 || m == 6 || m == 9 || m == 11) && (d < 1 || d > 30)) {
            isValid = false;
        }

        //else set isValid to true if since the user's input didn't catch an if/else statment
        else {
            isValid = true;
        }

        //create a Date object with default value for invalid entries
        Date date;

        //if invaild input display an error message to user and ask for new input
        //set  bool isValid to false if any of the user inputs are invalid

        if (!isValid) {
            cout << "\nYour date entries are invalid!" << endl;
            cout << "The date has been set to a default value!" << endl;
        }
        //else the date is a valid date
        else {
            //create a date object with the user's values
            date = Date(m, d, y);
        }// end of if/else statments

        //display the output for the user in the 3 different formats using the functions printFunction1, 2, 3

        //display printFunction1
        cout << "\nHere is the date in the format 'mm/dd/yy' " << endl;
        date.printFunction1();

        //display printFunction2
        cout << "\nHere is the date in the format 'Month dd, yyyy' " << endl;
        date.printFunction2();

        //display printFunction3
        cout << "\nHere is the date in the format 'dd month, yyyy' " << endl;
        date.printFunction3();

        //ask user for a new input and continue the while loop
        cout << "\nWould you like to create another date?" << endl;
        cout << "Enter (y for yes) or (n for no) here: " << "\n";
        cin >> userInput;

        //check the user input and set the bool variable to control the loop
        if (userInput == 'y' || userInput == 'Y') {
            //set the bool var to true which will repeat the while loop
            doAgian = true;
        }
        else {
            //set to false to terminate
            doAgian = false;
        }
    }
    




}


