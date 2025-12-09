
// AdvancedC++Program8-SearchBenchmarks-pg657.cpp : This file contains the 'main' function. Program execution begins and ends there.
//Program #8 Search Benchmarks page 657
//this program locates a value between 1-20 and returns the index at which it is located in the array
//It will compare how many iterations a linear search does compared to a bineary search
//Conor Mckenna

#include <iomanip>
#include <iostream>
#include <array>
using namespace std;

int main()
{
    //prototypes
    int linearFunction(int[], int size, int);
    int binearyFunction(int[], int size, int);

    //create a constant for the array size
    const int arraySize = 20;
    //create the array that holds the 20 integers
   int intArray[arraySize] = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
    11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

    //variable to hold user input
    int userInput;
    char again;
    do {

        //do while to check validation
        do {
            //ask the user to enter a number to search for 1-20

            cout << "Enter a number between 1 and 20 here: ";
            cin >> userInput;

        } while (userInput < 1 || userInput > 20);

        //these return the key, which is the amount of times each interated.
        int linearKey = linearFunction(intArray, arraySize, userInput);
        int binearyKey = binearyFunction(intArray, arraySize, userInput);

        //display the keys to the user
        cout << "\nIt took the Linear Search " << "[" << linearKey << "] " << "iterations to find your number!" << endl;
        cout << "\nIt took the Bineary Search " << "[" << binearyKey << "] " << "iterations to find your number!" << endl;

        cout << "\nWould you like to run this program again? 'Y' for yes, 'N' for no, here: ";
        cin >> again;

    } while (again == 'y' || again == 'Y');
}
//this is the linear search function, it will retrun the # of iteration it took to find the key
//the index should increment everytime it iterates
int linearFunction(int array [], int size, int input) {
    int index = 0;
    bool isFound = false;

    while (index < size && !isFound) 
    {
        if (array[index] == input) 
        {
            isFound = true;
        }
        index++;
    }
    return index;
    
}

//this is the bineary search, it will return the # of iterations it took to find the key
int binearyFunction(int array [], int size, int input) {

    int first = 0;
    int last = size - 1;
    int position = -1;
    int middle;
    bool isFound = false;
    int key = 0;


    while (!isFound && first <= last) {
        middle = (first + last) / 2;
        if (array[middle] == input)
        {
            isFound = true;
            position = middle;
        }
        else if (array[middle] > input)
        {
            last = middle - 1;
        }
        else
        {
            first = middle + 1;
        }
     key++;

    }
    return key;
}

