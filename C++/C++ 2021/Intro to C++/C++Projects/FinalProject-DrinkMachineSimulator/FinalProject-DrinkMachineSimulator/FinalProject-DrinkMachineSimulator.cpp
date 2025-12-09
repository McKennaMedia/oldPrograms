// FinalProject-DrinkMachineSimulator.cpp : This file contains the 'main' function. Program execution begins and ends there.
//This program simulates a soft drink machine
//the user can select a beverage and has to "pay" the correct amount in order to recieve their drink
//the machine must give change to the user
//also validate they gave the correct amount of money

//Conor McKenna

//specs
//cola   costs $1.00, 20 in stock
//Root beer costs 1.00,  20 in stock
//Orange soda costs $1.00, 20 in stock
//Grape soda costs $1.00, 20 in stock
//bottled water costs $1.50, 20 in stock


#include <iostream>
#include <string>
#include <iomanip>

using namespace std;


//create a constatn variable for the size of the array and stock size
const int ARRAY_SIZE = 5;
const int STOCK = 20;

//create a vending machine structor with private data fields for all variables
//drink name, price, sotck
struct VendingMachine 
{
    string drinkName;
    double drinkPrice;
    int drinkInvent;
};



//create the simulator class
class VendingMachineSimulator
{
private:
    VendingMachine drinkArray[ARRAY_SIZE];
    double sales;

    //destructor which calls the report when the program ends
public :
    ~VendingMachineSimulator() {
        dailyReport();
    }

    //prototypes for public functions
    void initializeArray();//intializes the array for the drink machine
    void displayChoices();//displays the soft drink machines' menu, includes name, price, and stock
    void buyDrink(int choice);//this handles the sales for the drink machine

    double inputMoney(int);
    void dailyReport();//writes a report to a file, called by the destructor and reports how many of each drink is left in the machine, and how much money was collected


};

//**********************************************START OF FUNCTIONS**********************************************************************

//**********************************************INITIALIZE ARRAY***********************************************************************

//create a function that fills in the elements in the array
//each object in the array will have three attributes
//name, price, and quantity
void VendingMachineSimulator::initializeArray() {
    //set the name into the object
    drinkArray[0].drinkName = "Cola";
    drinkArray[1].drinkName = "Root beer";
    drinkArray[2].drinkName = "Orange soda";
    drinkArray[3].drinkName = "Grape soda";
    drinkArray[4].drinkName = "Bottled water";

    //set the price to the object
    drinkArray[0].drinkPrice = 1.00;
    drinkArray[1].drinkPrice = 1.00;
    drinkArray[2].drinkPrice = 1.00;
    drinkArray[3].drinkPrice = 1.00;
    drinkArray[4].drinkPrice = 1.50;

    //set the inventory for each item
    drinkArray[0].drinkInvent = STOCK;
    drinkArray[1].drinkInvent = STOCK;
    drinkArray[2].drinkInvent = STOCK;
    drinkArray[3].drinkInvent = STOCK;
    drinkArray[4].drinkInvent = STOCK;
}//end of initializeArray function
//*******************************************************DISPLAY USER CHOICES**************************************************************

//create a function that displays the menu options to the user
//the menu will display the contents of the drink array in a table layout
//user enters a choice 1-6 
//1-5 are drinks 6 is to terminate the program
//decrement the validated choice to corrospond to the index the object sits at
void VendingMachineSimulator::displayChoices() {
    int userChoice; //stores the choice of the user for the menu

    //display a heading
    cout << "\n\tWelcome to the Drink Simulator!" << endl;
    cout << "______________________________________________\n" << endl;
    cout << "Drink Type\t\t" << "Price" << "\t\tStock\n" << endl;

    //loop through all the indices and display the name of the drink, price and inventory in a table format
    //then ask user to select a drink, validate user input
    for (int i = 0; i < ARRAY_SIZE; i++) {

        //establish the first line since it's shorter and the format looks bad if you don't do it first
        //add an extra tab after the name
        if (i == 0) {
            cout << (i + 1)
                << ")" << drinkArray[i].drinkName
                << setw(10) << showpoint << setprecision(2)
                << "\t\t$" << drinkArray[i].drinkPrice
                << setw(10) << "\tQty: "
                << drinkArray[i].drinkInvent << endl;
        }
        else {
            cout << (i + 1)
                << ")" << drinkArray[i].drinkName
                << setw(10) << showpoint << setprecision(2)
                << "\t$" << drinkArray[i].drinkPrice
                << setw(10) << "\tQty: "
                << drinkArray[i].drinkInvent << endl;
        }
        cout << "-----------------------------------------------" << endl;
    }
    cout << "6)Exit Vending Machine Simulator" << endl;
    cout << "-----------------------------------------------" << endl;
    cout << "\nPlease enter your choice (1 - 6) here: ";
    cin >> userChoice;
    //create a while loop to check for a valid input, if not display error message and get new input
    while (userChoice < 0 || userChoice > 6) {
        cout << "Invalid entry! Please enter a number between 1 - 5 for beverage choices or 6 to exit, here: ";
        cin >> userChoice;
    }//end of while validation

    //if valid process their order and call buyDrink function and pass it their choice, subtract 1 from their input to select
    //the correct index in the array containing that choice
    if (userChoice > 0 && userChoice < 6) {
        userChoice -= 1;
        buyDrink(userChoice);
    }//end of if statment that passes the user's choice to buy drink function
    else {
        dailyReport();
        exit(0);
    }
}//end of displayChoices function
//*********************************************************BUY DRINK******************************************************************************

//create a function that manages the purchase
//this will take in an int data type as the user's choice
//it will process the sale and validate the sale also returns the change to the user
//validate whether the vending machine has enough stock of the user's choice
//if not display error message out of stock
//if in stock process the order and return the change if any

void VendingMachineSimulator::buyDrink(int choice) {
    
    double userMoney;
    double userChange;
    double sales;

    //varibale for if the user changes their mind
   //any char character other than y or Y will give their money back
   //and y or Y will process the sale
    char userInput;

    userMoney = inputMoney(choice);


    cout << "\nYou selected " << drinkArray[choice].drinkName << " for $" << drinkArray[choice].drinkPrice << endl;
    cout << "If this order is correct please enter (Y or y) or (N or n) to select another beverage, here: ";
    cin >> userInput;
    //create a while loop to control whether or not they selected the correct beverave
    //if they did than break out
    //if they want to re select a drink ask for a new choice
    //if they want to quit display report and exit program
    while (userInput == 'n' || userInput == 'N') {

        cout << "\nYou already have $" << userMoney << " inserted!"<< endl;

        cout << "Please select a new beverage (1 - 5), or enter (6) to be refunded and exit the program, here: ";
        cin >> choice;
        choice -= 1;
        if (choice < 0 || choice > 5) {
            userInput = 'n';
        }
        else if (choice == 5) {
            cout << "Here is your $" << userMoney << " back, have a nice day!" << endl;
            dailyReport();
            exit(0);
        }
        else {
            userInput = 'y';
            break;
        }
    }

   

    

    //validate the money input
    if (userMoney >= drinkArray[choice].drinkPrice) {
        userChange = (userMoney - drinkArray[choice].drinkPrice);

        if (drinkArray[choice].drinkInvent > 0) {
            drinkArray[choice].drinkInvent -= 1;
            userMoney -= userChange;
            sales = userMoney;
            if (userChange > 0) {
                cout << "\nYour change is: $" << userChange << endl;
                cout << "Here is your " << drinkArray[choice].drinkName << endl;
            }
            else if (userMoney == drinkArray[choice].drinkPrice) {
                cout << "Exact amount given, no change required!" << endl;
                cout << "Here is your " << drinkArray[choice].drinkName << endl;
            }
        }
        else{
            cout << "\nThat item is sold out! Try a different beverage!" << endl;
            cout << "Here is your money back! $" << userMoney << endl;
        }
    }//end of nested if statements
    
}//end of buyDrink function
//*************************************************INPUT MONEY FUNCTION**************************************************************

//create a function that takes the users drink choice as a param
//asks how much money they want to input
//stores their input and validates that it is enough to purchase a drink
//if not display error message
//returns their inputted amount as a double

double VendingMachineSimulator::inputMoney(int choice) {
    double userMoney;

    //ask user how much they wish to enter and set up the output

    cout << fixed << showpoint << setprecision(2);
    cout << "Please insert your money here: ";
    cin >> userMoney;

    //validate the input
    if (userMoney < drinkArray[choice].drinkPrice) {
        //display error message, they don't have enough funds
        cout << "Sorry! You have not inserted enough money to purchase that beverage!" << endl;

    }
 //return the user's money
    return userMoney;
}//end of inputMoney function
//******************************************************DAILY REPORT FUNCTION*******************************************************

//create a function that displays the
//returns total sales for the day
//remaining inventory
//the format is the same as the Display choices

void VendingMachineSimulator::dailyReport() {
    //variables to hold the total sales for each item
    double cola;
    double rootBeer;
    double orangeSoda;
    double grapeSoda;
    double water;

    //holds the total sales for all the items
    double totalSales;

    cout << "\nProgram terminated! Here is your 'Daily Report' below!" << "\n\nDaily Report: " << endl;
    cout << "______________________________________________________\n" << endl;
    cout << "Drink Type\t\t" << "Price" << "\t\tLeft in Stock\n" << endl;
   
    for (int i = 0; i < ARRAY_SIZE; i++) {
        //establish the first line since it's shorter and the format looks bad if you don't do it first
        //add an extra tab after the name
        if (i == 0) {
            cout << (i + 1)
                << ")" << drinkArray[i].drinkName
                << setw(10) << showpoint << setprecision(2)
                << "\t\t$" << drinkArray[i].drinkPrice
                << setw(10) << "\t\tQty: "
                << drinkArray[i].drinkInvent << endl;
        }
        else {
            cout << (i + 1)
                << ")" << drinkArray[i].drinkName
                << setw(10) << showpoint << setprecision(2)
                << "\t$" << drinkArray[i].drinkPrice
                << setw(10) << "\t\tQty: "
                << drinkArray[i].drinkInvent << endl;
        }
        cout << "------------------------------------------------------" << endl;
    }
    //calculate the total sales by subtracting the items current stock from STOCK and multiply by their price
    //add all the items up and store it in total sales
    cola = (STOCK - drinkArray[0].drinkInvent) * drinkArray[0].drinkPrice;
    rootBeer = (STOCK - drinkArray[1].drinkInvent) * drinkArray[1].drinkPrice;
    orangeSoda = (STOCK - drinkArray[2].drinkInvent) * drinkArray[2].drinkPrice;
    grapeSoda = (STOCK - drinkArray[3].drinkInvent) * drinkArray[3].drinkPrice;
    water = (STOCK - drinkArray[4].drinkInvent) * drinkArray[4].drinkPrice;
    totalSales = cola + rootBeer + orangeSoda + grapeSoda + water;
    //display the total sales to the user
    cout << "The total sales for today is : $" << totalSales << endl;
}//end of daily report function
//***********************************************MAIN DRIVER PROGRAM********************************************************************

int main()
{
    VendingMachineSimulator obj;
    char doAgian;
    obj.initializeArray();
    do {
        obj.displayChoices();

        cout << "\nDo you want to make another purchase? Enter (Y for yes) or (N for no) here: ";
        cin >> doAgian;
    } while (doAgian == 'y' || doAgian == 'Y');
    
    return 0;
}


