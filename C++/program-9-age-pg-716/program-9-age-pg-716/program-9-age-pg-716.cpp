// program-9-age-pg-716.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program asks for the users birthdate in the format 19XX or 20XX
//it will aslo ask for the users name
//it will display their age based on the year alone
//it will also dispaly there name
// an output that looks like, "Hello Caroline, you are 23 years old!"

//Conor Mckenna

#include <iostream>
using namespace std;

//function prototypes
string getName();
int getAge();
int calcAge(int age);
void greetUser(string name, int age);

int main()
{
    //variables to hold the data from each function
    string name;
    int yearBorn, age;

    //call each function 
    name = getName();
    yearBorn = getAge();
    age = calcAge(yearBorn);
    greetUser(name, age);
}

//getName asks the user for their first name and returns their name back to the main driver
string getName() {
    string name;
    cout << "\nHello, please enter your first name here: ";
    cin >> name;

    return name;
}

//getAge function asks for the year they were born and returns it back to the main driver
int getAge() {
    int age;

    cout << "Please enter the year you were born here, with the format 18XX, 19XX, or 20XX here: ";
    cin >> age;

    return age;
}

//calcAge calculates their age based on the current year and the year they inputted
//subtracts their birth year from the current year
int calcAge(int age) {
    const int currentDate = 2021;
    int userAge;

    userAge = currentDate - age;
    return userAge;
}

//greetUser takes in their name and age as parameters and displays a greeting message
void greetUser(string name, int age) {
    cout << "\nHello " << name << ", you are " << age << " years old!" << endl;
}
