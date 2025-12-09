// WeekOneProgram-9-SoftwareSales-Pg-239.cpp : This file contains the 'main' function. Program execution begins and ends there.
// Conor Mckenna
// week 1 C++ program #9 software sales   PG 241 10th edi.
//This program accounts for quantity discounts dependent upon how many sales are made to each customer
//It will calculate the total cost of the purchase made by the client



//10-19 = 20%
//20-49 = 30%
//50-99 = 40%
//100+ = 50% discount

//software price = $199

#include <iostream>
#include <iomanip>
using namespace std;


int main()
{

    //create constants and variables to hold user informations
    
    const double softwarePrice = 199.00,
        discount20 = 0.20,
        discount30 = 0.30,
        discount40 = 0.40,
        discount50 = 0.50;

    int quantity;
   
    double subTotal,
           totalDiscount,
            total;

    //holds the repeat option for user
    char repeat;


  

    //wrap code in a do-while loop to ask if they would like to repeat the program
    do {


    //display instructions and get user input for the quantity they wish to purchase

    cout << " Welcome! How many software packages would you like to purchase?" << endl;

    cout << " We offer discounts based on how many you purchase!" << endl;
    cout << "\n Discount based on quantity purchased: " << endl;
    cout << " 1-9 no discount offered! " << endl;
    cout << " 10-19 and you get a 20% discount! " << endl;
    cout << " 20-49 and you get a 30% discount! " << endl;
    cout << " 50-99 and you get a 40% discount! " << endl;
    cout << " 100+  and you get a 50% discount! " << endl;

    cout << "\n Please enter the amount you wish to purchase!"
       "\n Your discount will be deducted from your total! " 
        "\n Please enter a quantity greater than 0 here: ";
    cin >> quantity;

    
        //use a while loop to catch invalid inputs
        //if input is strictly less than 1 re ask for input

        while (quantity < 1)
        {
            cout << " Please enter a positive number greater than 0 here: ";
            cin >> quantity;
        }//end of while loop

        if (quantity > 0 && quantity < 10)
        {
            subTotal = quantity * softwarePrice;
            total = subTotal;
            totalDiscount = 0.00;
        }
        else if (quantity > 9 && quantity < 20)
        {

            subTotal = quantity * softwarePrice;
            total = subTotal - (subTotal * discount20);
            totalDiscount = subTotal * discount20;
        }
        else if (quantity > 19 && quantity < 50)
        {
            subTotal = quantity * softwarePrice;
            total = subTotal - (subTotal * discount30);
            totalDiscount = subTotal * discount30;
        }
        else if (quantity > 49 && quantity < 100)
        {
            subTotal = quantity * softwarePrice;
            total = subTotal - (subTotal * discount40);
            totalDiscount = subTotal * discount40;
        }
        else if (quantity > 99)
        {
            subTotal = quantity * softwarePrice;
            total = subTotal - (subTotal * discount50);
            totalDiscount = subTotal * discount50;
        }
        //end of if/else statements

        //give the user the pricing and information needed to complete their order

        //give them their subtotal 
        cout << "\n\n\tHere is your reciept" << endl;
        cout << "______________________________________" << endl;
        cout << fixed << showpoint << setprecision(2) << endl;
        cout << "\n" << setw(2) << "\tSub-Total: " << " $" << subTotal << endl;
        cout << setw(2) << "\tTotal Discount: " << " $" << totalDiscount << endl;
        cout << setw(2) << "\n\tTotal Amount Due:" << " $" << total << "\n\n" << endl;
        
      
        //ask user if they would like to re-do the program
        cout << " Would you like to enter a new sale?" << endl;
        cout << " Please enter 'Y' for yes or 'N' for no here: ";
        cin >> repeat;

    }  while (repeat == 'Y' || repeat == 'y');

    cout << " \n\nProgram Terminated!\n\n" << endl;
    

}


