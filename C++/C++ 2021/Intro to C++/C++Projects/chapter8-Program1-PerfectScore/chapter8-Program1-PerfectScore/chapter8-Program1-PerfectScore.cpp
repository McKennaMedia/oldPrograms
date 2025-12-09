// chapter8-Program1-PerfectScore.cpp : This file contains the 'main' function. Program execution begins and ends there.
//chapter 8
// Program #1 Perfect Score
//This program takes in 20 int scores and stores them in an array and reports how many scores are stored here
//Conor Mckenna

#include <iostream>
#include <string>
using namespace std;

//prototypes for the functions, makes things easier to read
int getScore(int array[]);
void displayArray(int array[], int count);
int countPerfectScores(int array[], int count);

int const MAX_SCORES = 20;//the maximum amount of scores the array can hold

int main()
{
    bool doAgian = true;
    char userInput; // holds a char from user to determine if they want to loop through the program
    while (doAgian) {
        int testScores[MAX_SCORES];
        int numberOfScores = getScore(testScores);
        displayArray(testScores, numberOfScores);

        cout << "\nThere is " << countPerfectScores(testScores, numberOfScores) << " perfect scores.";
        cout << "\n________________________________________________\n";

        cout << "\nWould you like to test another set of scores?" << endl;
        cout << "Enter (y for yes) or (n for no) here: ";
        cin >> userInput;

        //check whether the user entered y or Y and then set the doAgian to true else false

        if (userInput == 'y' || userInput == 'Y') {
            doAgian = true;
        }
        else
            doAgian = false;

    }

    
    return 0;
    
}

//create a function that gets the score from the user and checks if its between 0 and 100
//gets up to 20 inputs and stores them in the array at index (counter)
//allow the user to break out of the loop if they don't have 20 scores

int getScore(int array[]) {
    int currentScore;//holds the current score
    int counter = 0; //counts the number of inputted test scores and acts as the do while loop control
    bool breakOut = false;//lets the user breakout of this while loop and stop inputting scores

    //create a do while loop, set the loop control condition to counter < 20
    //allow them to break out of the loop using a specific number 
    do {
        // ask for user to enter a test score between 0-100
        cout << "Enter a test score between 0 and 100 or enter ( -1 ) to stop inputting test scores. " << endl;
        cout << "Enter your test score or exit option here: ";
        cin >> currentScore;

        //test the input for validity i.e between 0 and 100
        if (currentScore >= 0 && currentScore <= 100) {
            array[counter] = currentScore;
            counter++;
        }
        else if (currentScore == -1) {
            return counter;
            break;
           //allows the user to enter a specific amount of scores
        }
        //else display to user their inpuit was invalid
        else {
            cout << "Your Entry was invalid! The number must be between 0 and 100" << endl;
        }
    } while (counter < MAX_SCORES);
    return counter;
}//end of getScore function
//***********************************************************************************************

//create a function called displayArray which will display the contents of the array the user stores their test scores
//use a for loop to loop through each element and display that element
//use the counter from getScore array to determine how many elements there are
void displayArray(int array[], int count) {
    for (int i = 0; i < count; i++) {
        //display the element in the index i
        cout << "Test score number (" << (i + 1) << ") is " << array[i] << endl;
    }//end for loop
}//end of displayArray function
//**************************************************************************************************

//create a function that will count how many perfect scores (100) the array holds
//and then returns the amount (int type) of perfect scores
//use the counter to determine how many elements to loop through

int countPerfectScores(int array[], int count) {
    //use a for loop to check each element at index i if it is == to 100 or not
    //increment the counter if a score at index i is == to 100
    int perfectScore = 0; //acts as our counter, return perfectScore
    for (int i = 0; i < count; i++) {
        if (array[i] == 100) {
            perfectScore++;
        }//end of if statement
    }//end of for loop

    return perfectScore;

}//end of countPerfectScore function


