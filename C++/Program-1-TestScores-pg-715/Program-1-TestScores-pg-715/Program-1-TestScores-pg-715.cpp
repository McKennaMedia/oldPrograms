// Program-1-TestScores-pg-715.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program takes in a set amount of integers specified by the user
//then takes in that many int values and stores them in an array
//using pointer notation where possible, sort the array in acending order
//display the sorted array to user, and dispaly the avg of the scores
//display them in a nice format
//conor mckenna

#include <array>
#include <iostream>
#include <iomanip>
using namespace std;

//create function prototypes, both functions display from the function not the main driver
void sortArray(int*, int); //sorts the array in acending order
void getAvg(int*, int); // gets the avg


int main()
{
    //varable to hold the value for # of scores and the scores
    int numScores, value;

    //get input fomr user: number of scores 
    cout << "Please enter the number of test scores you wish to enter, here: ";
    cin >> numScores;

    // use dynamic memory allocation to set aside enough memory for the user input for # of scores
    
    int* scorePointerArr = new int[numScores];
    
    
    
    
    //loop through each element in the array and place the score in it
    for (int index = 0; index < numScores; index++) {
        //get the scores to put into the array
        cout << "Enter your scores here: ";
        
        cin >> value;

        if (value < 0) { //catchs invalid input

            cout << "Invalid entry! Scores must be a positve integer!" << endl;
            cout << "Program terminated!" << endl;
            exit(1); //exit the program
        }
        else {
            scorePointerArr[index] = value;
        }
    }

    //call sortArray function
    sortArray(scorePointerArr, numScores);

    //call getAvg function
    getAvg(scorePointerArr, numScores);

}//end of main driver

//*******************************sortArray function**************************************************************
//sort array function takes in an array and sorts it in acending order and displays it to user
void sortArray(int *arr, int size) {
    //use double for loop to check adjacent indexes

    int temp; //holds a value temporarily
    

    for (int i = 0; i < size; i++ ) {
        for (int j = i + 1; j < size; j++) {
            if (arr[i] > arr[j]) {

                temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }
    }
    //display the newly sorted array to the user
    cout << "\n\nHere are your scores sorted in acending order!\n";
  
    for (int i = 0; i < size; i++) {
        
        cout << arr[i] << " ";
    }
}
//*******************************end of sortArray****************************************************************

//******************************getAvg function*****************************************************************
//this function calculates the avg of the scores in the array and displays them to user
void getAvg(int* array, int size) {
    double total = 0.00;
    double avg = 0.00;
    double count = 0.00;

    for (int i = 0; i < size; i++) {
        total += array[i];
        count++;
    }
    //display the avg to the user
    avg = total / count;
    cout << setprecision(2);
    cout << "\n\nThe average of the test scores is " << avg << endl;
}
//*******************************end of getAvg*******************************************************************

