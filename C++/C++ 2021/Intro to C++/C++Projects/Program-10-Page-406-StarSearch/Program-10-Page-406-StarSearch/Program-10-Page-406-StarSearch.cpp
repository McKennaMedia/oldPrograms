// Program-10-Page-406-StarSearch.cpp : This file contains the 'main' function. Program execution begins and ends there.
//program 10 star search
//this program gets 5 scores drops the highest and lowest
//then get the average of the other numbers
//Conor Mckena

#include <iostream>
#include <iomanip>

using namespace std;
// declare prototypes
double getJudgeData();
double findLowest(double, double, double, double, double);
double findHighest(double, double, double, double, double);
double calcScore(double);

int main()
{
	//variables to hold values
	double lowestScore;
	double highestScore;
	double totalScore = 0;
	//counter for the loop
	int count;
	//holds the avergae before i subtract the hiest and lowest scores
	double preAverage = 0;
	
	double currentScore = 0;
	//this is the final average
	double postAverage;
	//the judges inputs 1-5
	double s1, s2, s3, s4, s5;
	//this variable is used to control the do while loop asking if they want to do it agian
	char userInput2;
	
	
	do {
		//get the judges input from function and set to a variable
		s1 = getJudgeData();
		s2 = getJudgeData();//5 scores from the judges
		s3 = getJudgeData();
		s4 = getJudgeData();
		s5 = getJudgeData();
		//create the total score
		totalScore = s1 + s2 + s3 + s4 + s5;
		//call the function to get the lowest score
		lowestScore = findLowest(s1, s2, s3, s4, s5);
		//call the function to get the higest score
		highestScore = findHighest(s1, s2, s3, s4, s5);
		
		//get the total asfter subracting the highest and lowest score from the previous total
		preAverage = totalScore - (lowestScore + highestScore);
		//call the function to get the average
		postAverage = calcScore(preAverage);

		//display data to user
		cout << fixed << showpoint << setprecision(2);
		cout << "\nThe average score is (" << postAverage << ")";

		cout << "\nThe lowest score is (" << lowestScore << ")" << " \nThe highest score (" << highestScore << ")\n";
		cout << "\n__________________________________________________________________________________\n";

		cout << "\nIf you would like to enter another set of scores to average enter ( Y or y ) below!\n";
		cout << "If you would like to terminate the program enter ( N or n ) below!\n";
		cin >> userInput2;
		
	} while (userInput2 == 'y' || userInput2 == 'Y');//end of do-while loop
	
	//display a message to the user "terminated"
	cout << "\nProgram Terminated!\n";


		
		return 0;
   
}
//this function gets and validates the judges score
double getJudgeData() {

	double usersScore;

	cout << "Enter a score below, between 1-10 decimal numbers are allowed!\n";
	cin >> usersScore;
	while (true) {
		if (usersScore >= 0 && usersScore <= 10) {
			return usersScore;
			break;
		}
		else {
			cout << "Input invalid! Please enter a number between 1 - 10!";
			cin >> usersScore;
		}
	}
}//end of getJudgeDataFunction 
//*****************************************************************************************************
//this function calculate the final score and returns the average
double calcScore(double score) {
	double averageScore = score / 3;
	return averageScore;
}//end of calcScore function
//******************************************************************************************************
//this function finds the lowest score and returns the lowest score
double findLowest(double sc1, double sc2, double sc3, double sc4, double sc5) {
	double lowestScore = 0;
	if (sc1 < sc2 && sc1 < sc3 && sc1 < sc4 && sc1 < sc5) {
		lowestScore = sc1;
	}
	else if (sc2 < sc1 && sc2 < sc3 && sc2 < sc4 && sc2 < sc5) {
		lowestScore = sc2;
	}
	else if (sc3 < sc2 && sc3 < sc1 && sc3 < sc4 && sc3 < sc5) {
		lowestScore = sc3;
	}
	else if (sc4 < sc2 && sc4 < sc3 && sc4 < sc1 && sc4 < sc5) {
		lowestScore = sc4;
	}
	else
		lowestScore = sc5;


	return lowestScore;

}//end of findLowest score
//*****************************************************************************************************
//this function finds the highest score and returns the higest score
double findHighest(double sc1, double sc2, double sc3, double sc4, double sc5){
	double highestScore = 0;
	
	if (sc1 > sc2 && sc1 > sc3 && sc1 > sc4 && sc1 > sc5) {
		highestScore = sc1;
	}
	else if (sc2 > sc1 && sc2 > sc3 && sc2 > sc4 && sc2 > sc5) {
		highestScore = sc2;
	}
	else if (sc3 > sc2 && sc3 > sc1 && sc3 > sc4 && sc3 > sc5) {
		highestScore = sc3;
	}
	else if (sc4 > sc2 && sc4 > sc3 && sc4 > sc1 && sc4 > sc5) {
		highestScore = sc4;
	}
	else
		highestScore = sc5;


	return highestScore;
	
}//end of findHighest score function
//******************************************************************************************************
	