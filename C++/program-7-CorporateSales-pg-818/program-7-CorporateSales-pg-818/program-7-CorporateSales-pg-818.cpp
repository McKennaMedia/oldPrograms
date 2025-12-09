// program-7-CorporateSales-pg-818.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program asks the user to enter the sales for four quarters for each division, therea are 6 divisions
//after the data is entered the program will display a table showing the division sales for each quarter,
//it will also display the total corporate sales for the year

//Conor Mckenna

#include <iostream>
#include <iomanip>
using namespace std;

//constants to hold the number of divisions and quarters
const int QUARTERS = 4;
const int DIVISIONS = 6;

//delcare a DivSales class that keeps the data for a divsion
class DivSales {
private:
    double salesFigures[QUARTERS];
    static double totalSales;
public:
    void setSalesFigs(double one, double two, double three, double four); //sets the user input for each quarter into an array

    double getQSales(int q) { return salesFigures[q]; } //returns the sales figure

    double getCorpSales() { return totalSales; } //returns the total sales
};

//static member variables defined
double DivSales::totalSales;

//constructor that makes sure the inputted data is greater than 0 for the four inputted quarter values.
//
//

void DivSales::setSalesFigs(double firstQ, double secondQ, double thirdQ, double fourthQ) {
    if (firstQ < 0 || secondQ < 0 || thirdQ < 0 || fourthQ < 0) {
        //if scores are negative, dispaly error and exit program
        cout << "Invalid entry, all sales quarters must be a postive integer!" << endl;
        exit(1);
    }
    //if input is valid store the user input into the array, holds the sales for ea quarter
    salesFigures[0] = firstQ;
    salesFigures[1] = secondQ;
    salesFigures[2] = thirdQ;
    salesFigures[3] = fourthQ;

    //calc the total sales made
    for (int i = 0; i < QUARTERS; i++) {
        totalSales += salesFigures[i];
    }
}

//prototype for displaySales
void displaySales(DivSales[]);

int main()
{
    //intialze the arrays with approproiate size
    DivSales divisions[DIVISIONS];
    double quarters[QUARTERS];

    //get the user input,
    //each iteration of the outer loop (DIVISIONS) will cause the inner loop to iterate 4 times (QUARTERS)
    for (int div = 0; div < DIVISIONS; div++) {
        cout << "Enter the sales for division, " << (div + 1) << endl;

        for (int qtr = 0; qtr < QUARTERS; qtr++) {
            cout << "\tQuarter (" << (qtr + 1) << ") ";
            cin >> quarters[qtr];

            while (quarters[qtr] < 0) {
                cout << "Invalid entry, please enter a postive number here: ";
                cin >> quarters[qtr];
            }
        }
        divisions[div].setSalesFigs(quarters[0], quarters[1], quarters[2], quarters[3]);
    }
    cout << fixed << showpoint << setprecision(2);
    
    displaySales(divisions);
    cout << "\nTotal Corporate Sales: $" << divisions[0].getCorpSales() << endl;
}

void displaySales(DivSales division[]) {
    
    for (int i = 0; i < DIVISIONS; i++) {
        cout << "Division " << (i + 1) << ": ---------------------------------------------------------------\n" << endl;
        for (int j = 0; j < QUARTERS; j++) {
            cout << "  Qtr " << (j + 1) << ":  $";
            cout << division[i].getQSales(j) << ",";

            if (j == 3) {
                cout <<"\n";
            }
        }
    }
    cout << "\t-------------------------------------------------------------------" << endl;
 
}

//first attempt at formatting, since it was giving me a hard time i hard coded it

    /*cout << "Sales by Divsions" << endl;
    cout << "Division (1) << division (2) <<    division (3)" <<    "Divsion (4)" <<    "Division (5)" <<    "Division (6)" << endl;
    cout << division[0].getQSales(0) << "\t\t " << division[1].getQSales(0) << "\t\t " << division[2].getQSales(0) << "\t\t " << division[3].getQSales(0) << "\t\t" << division[4].getQSales(0) << "\t\t" << division[5].getQSales(0) << endl;
    cout << division[0].getQSales(1) << "\t\t " << division[1].getQSales(1) << "\t\t " << division[2].getQSales(1) << "\t\t " << division[3].getQSales(1) << "\t\t" << division[4].getQSales(1) << "\t\t" << division[5].getQSales(1) << endl;
    cout << division[0].getQSales(2) << "\t\t " << division[1].getQSales(2) << "\t\t " << division[2].getQSales(2) << "\t\t " << division[3].getQSales(2) << "\t\t" << division[4].getQSales(2) << "\t\t" << division[5].getQSales(2) << endl;
    cout << division[0].getQSales(3) << "\t\t " << division[1].getQSales(3) << "\t\t " << division[2].getQSales(3) << "\t\t " << division[3].getQSales(3) << "\t\t" << division[4].getQSales(3) << "\t\t" << division[5].getQSales(3) << endl;
 */