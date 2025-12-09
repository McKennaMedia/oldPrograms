// Chapter3Program12Page152HowManyCalories.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <iostream>
using namespace std;


int main()
{
	//declare some variables, since 10 servings are in a 30 count bag
	double cookiesEaten;
	const double CALORIES_PER_COOKIE = 80.0;
	double caloriesConsumed;
	// that means 3 cookies per serving, 240 calories in each serving
	// so each cookie is 80 calories
	
	//ask the user how many cookies they ate
	cout << "Enter the amount of cookies you at here: ";
	cin >> cookiesEaten;
	//get the amount of calories consumed
	caloriesConsumed = cookiesEaten * CALORIES_PER_COOKIE;
	//display the resultes
	cout << "Since you ate " << cookiesEaten << " cookies. " << "You have ingested " << caloriesConsumed << " Calories!";



	return 0;

}

// Run program: Ctrl + F5 or Debug > Start Without Debugging menu
// Debug program: F5 or Debug > Start Debugging menu

// Tips for Getting Started: 
//   1. Use the Solution Explorer window to add/manage files
//   2. Use the Team Explorer window to connect to source control
//   3. Use the Output window to see build output and other messages
//   4. Use the Error List window to view errors
//   5. Go to Project > Add New Item to create new code files, or Project > Add Existing Item to add existing code files to the project
//   6. In the future, to open this project again, go to File > Open > Project and select the .sln file
