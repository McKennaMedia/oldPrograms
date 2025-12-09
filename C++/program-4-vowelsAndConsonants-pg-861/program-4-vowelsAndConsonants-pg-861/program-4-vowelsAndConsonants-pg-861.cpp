// program-4-vowelsAndConsonants-pg-861.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program takes in a user input as a string, and has a function to count the vowels and display to user
//and a function to count the consonants and display to the user
//it should have an interface where the user can select which function they wish to use
//interface should look like this
//A) Count the number of vowels in the string
//B) Count the number of consonates in the string
//C) Count both the vowels and consonants in the string
//D) Enter another string
//E) Exit the program
//loop the program untill the user selects E

//Conor Mckenna

#include <iostream>
#include <string>

using namespace std;


//prototypes
char* getUserInput();
int countVowels(char str[]);
int countConsonants(char str[]);
char displayOptions();

int main()
{
    const int SIZE = 100;
    char *userInput = new char[SIZE];
    
    //hold the user's inteface command
    char str;

    int vowelCount;
    int conCount;

    userInput = getUserInput();

    //do-while loop to continue untill the user enters E or e
    do {
       
        str = displayOptions();
         
        switch (tolower(str))
        {
        case 'a':
            vowelCount = countVowels(userInput);
            //display result
            cout << "There are [" << vowelCount << "] vowels in that sentence!" << endl;

            
            break;
        case 'b': 
            conCount = countConsonants(userInput);
            //display result
            cout << "There are [" << conCount << "] consonants in that sentence!" << endl;

            
            break;
        case 'c':
            vowelCount = countVowels(userInput);
            conCount = countConsonants(userInput);
            //display results to user
            cout << "There are [" << vowelCount << "] vowels in that sentence, and [" << conCount << "] consonants!" << endl;

            
            break;
        case 'd':
            cout << "Enter another string here: ";
            cin.getline(userInput, SIZE);
            break;

        case 'e':
            cout << "Program terminated successfully!" << endl;
            break;
        }

    } while (tolower(str) != 'e');
    
}

int countConsonants(char str[]) {
    int count = 0;
    for (int i = 0; i < strlen(str); i++) {
        if (tolower(str[i]) != 'a' && tolower(str[i]) != 'e' && tolower(str[i]) != 'i'
            && tolower(str[i]) != 'o' && tolower(str[i]) != 'u' && tolower(str[i]) != 'y' && tolower(str[i]) != ' ') {
            count++;
        }
    }
    return count;
}

char* getUserInput() {

    const int SIZE = 100;
    char *input = new char[SIZE];

    cout << "Enter another string here: ";
    cin.getline(input, SIZE);

    return input;
}

int countVowels(char str[]) {
    int count = 0;

    for (int i = 0; i < strlen(str); i++) {
        if (tolower(str[i]) == 'a' || tolower(str[i]) == 'e' || tolower(str[i]) == 'i'
            || tolower(str[i]) == 'o' || tolower(str[i]) == 'u' || tolower(str[i]) == 'y') {
            count++;
        }
    }

    return count;

}

char displayOptions() {
    char chara;
    //display the user interface
    cout << "\nA) Count the number of vowels in the string" << endl;
    cout << "B) Count the number of consonates in the string" << endl;
    cout << "C) Count both the vowles and consonants in the string" << endl;
    cout << "D) Enter another string" << endl;
    cout << "E) Exit the program\n" << endl;
    cin >> chara;

    return chara;
}
