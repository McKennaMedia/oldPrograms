// program-1-wordCounter-pg-861.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program accepts a c-string as an argument and returns the number of words in the string
//then it dispalyts the number of words in the string on the screen
//Conor Mckenna

#include <iostream>
#include <string>

using namespace std;

void count(char str []);

int main()
{
    //create a size for the array
    const int SIZE = 101;
    //create a char array to hold the users string
    char userString[SIZE];
    
    //get user input, and tell them no more than 100 characters
    cout << "Enter a sentence with a maximum of 100 characters here; ";
    cin.getline(userString, SIZE);
    count(userString);
}

void count(char str []) {
    //holds the number of white spaces in the string
    int count = 0;
    //work through each index in the string and check for white spaces
    for (int i = 0; i < strlen(str); i++) {
        if (str[i] == ' ') {
            //increment count for each white space
            count++;
        }
    }
   
    //display the number of words to the user
    //add 1 onto count since there won't be a space for the last word
    cout << "There are [" << (count + 1) << "] words in that sentence!" << endl;
}

