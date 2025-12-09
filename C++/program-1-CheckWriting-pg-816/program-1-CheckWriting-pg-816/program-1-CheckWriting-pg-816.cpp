// program-1-CheckWriting-pg-816.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program takes in an integer from 0-9999, i.e 134
//and converts it into a english description such as one-hundred and thirty four 
// conor mckenna

#include <iostream>
#include <string>

using namespace std;
//delcare a class called numbers, it will have one member variable of int type and static string arrays to hold the english definition of the numbers
class Numbers {
private:
    int number;
    static string lessThan20[20];
    static string twentyThrough99[10];
    static string hundred;
    static string thousand;

public:
    Numbers(int num) { //this is the constructor for the Numbers class
        //check for valid input, a non negative number between 0 and 9999, if invalid, exit
        if (num < 0 || num > 9999) {
            cout << "Invalid entry, your input must be a positve whole number between 0 and 9999!" << endl;
            cout << "program terminated!" << endl;
            exit(1);
        }
        else //if valid store num in number
            number = num;
    }
    //****************************************************************************************************************************************
    //the print function displays the users inputted number in an english description
    void print() {

        //display a message to user
        cout << "Here is your number translated into the english description!\n" << endl;
        //if number = 0 display zero
        if (number == 0) {
            cout << lessThan20[0];
        }
        //loop through, while the trunscated number is greater than 0, while it is, set the index to the number divided by the a multiple of ten
        //we are checking for. after, mod the number to elimnate that tens place, i.e 1234 % 1000 = 234 and store it back into number
        //continue until all places are checked then break.
        else {
        while (number > 0) {
            //check for thousands and display to user
            if (number / 1000 > 0) {
                cout << lessThan20[number / 1000] << thousand;
                //remove the thousands place by modding it and storing it back in number
                number = number % 1000;
            }
            //check hundreds
            else if (number / 100 > 0) {
                cout << lessThan20[number / 100] << hundred << "and ";
                //remove the hundreds place by modding and storing back into number
                number = number % 100;
            }
            //check tens place
            else if (number >= 20) {
                cout << twentyThrough99[number / 10];
                //remove the tens place
                number = number % 10;
            }
            else {
                cout << lessThan20[number];
                //break out of the loop 
                break;
            }
        }
    }
}
};

//******************************************************************************************************************************************
//static strings intialzed with english definitions for the numbers
string Numbers::lessThan20[20] = { "Zero ", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ",
       "Nine ", "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
       "Fifteen ", "Sixteen ", "Seventeen ", "eighteen ", "Nineteen " };
string Numbers::twentyThrough99[10] = {" ", " ", "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
string Numbers::hundred = "Hundered ";
string Numbers::thousand = "Thousand ";
//*****************************************************************************************************************************************
// 
//int main, driver program, asks for input and calls print function
int main()
{   //holds user input
    int input;
    //display instructions for the user to follow
    cout << "Enter a whole-positive intger between 0 and 9999, here: ";
    cin >> input;
    cout << "\n";

    //create a Numbers object and pass the user input to the constructor
    Numbers numObj(input);
    
    //call the print function to displayu results
    numObj.print();
    //display to user that the program has finished
    cout << "\n\nEnd of program!" << endl;
    cout << "Program terminated succefully!\n\n" << endl;
}

