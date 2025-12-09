// savingsAccountBalence.cpp : This file contains the 'main' function. Program execution begins and ends there.
//conor mckenna
#include <fstream>

#include <iomanip>
#include <iostream>
using namespace std;

int main()
{
    // intialize the variables and counters to 0.0
    double totalDeposits = 0.0, totalWithdrawls = 0.0, interestAccumulated = 0.0;
    // initialize the input variables the user will use
    double annualInterest, balance, withdrawls, deposits;
    int userInputMonths;


    //get user input information
    // get users annual interest rate
    cout << "Enter the annual interest for your account as a percent below! \n";
    cout << "Interest rate: ";
    cin >> annualInterest;

    annualInterest = annualInterest / 100;

    cout << "\n________________________________________________________________________________________________________________________\n";

    // get users starting balance
    cout << "\nEnter your starting balence below!\n";
    do 
    {
        cout << "[Cannot be a negative number!]\n";
        cout << "Starting balance: ";
        cin >> balance;

    } while (balance < 0);

    cout << "\n________________________________________________________________________________________________________________________\n";
        
    
    // get the amount of months passed since the account was established
    cout << "\nEnter the number of months below!\n";
    do 
    {
        cout << "[Cannot be a negative value!]\n";
        cout << "Number of months: ";
        cin >> userInputMonths;

    } while (userInputMonths < 0);

    cout << "\n________________________________________________________________________________________________________________________\n";
  
    //calculate the monthly interest. the monthly interest rate is the annual interest rate / by 12. * the monthly interest rate
    //by the balence, add the result to balance

    //loop through all the months and gather userinput
    for (int month = 1; month <= userInputMonths; month++)
    {

        cout << "\nEnter the deposited amount during month #" << month << ".\n";

        do { // get the user deposites for this month
            cout << "[Cannot be a negative value!]\n";
            cout << "Deposited amount: ";
            cin >> deposits;

        } while (deposits < 0);

        totalDeposits += deposits; // totalDeposits = totalDeposits + deposits
        balance += deposits;// balance = balance + deposits

        cout << "\n________________________________________________________________________________________________________________________\n";

        // get the users withdrawls for that month

        cout << "\nEnter the withdrawn amount during month #" << month << ".\n";

        do
        {
            cout << "[Cannot be a negative value!]\n";
            cout << "Withdrawl amount: ";
            cin >> withdrawls;

        } while (withdrawls < 0);

        totalWithdrawls += withdrawls; // totaWithdrawls = totalWithdrawls + withdrawls
        balance -= withdrawls; // balance = balance - withdrawls

        cout << "\n________________________________________________________________________________________________________________________\n";

        //if a negative balance is calculated, a message should display indicating the account has been closed and program terminates

        if (balance < 0)
        {
            cout << "\nThis account has been closed due to a negative balance!\n" << "\nProgram terminated."
                << "\n________________________________________________________________________________________________________________________\n";
            //break out of loop
            break;
        }
        //else calculate interest rate
        else
        {
            interestAccumulated += balance * (annualInterest / 12);
            // calculate the monthly interest
            balance += balance * (annualInterest / 12);
        }
    }
        //open a .txt file named Report.txt
        //enter
        //ending balance
        // amount of deposits
        // amount of withdrawls
        // amount of interest earned

        ofstream Report;
        Report.open("Report.txt");
        cout << fixed << showpoint << setprecision(2);
        cout << "\nYour report has been written to the Report.txt file!" << std::endl;
        Report << fixed << showpoint << setprecision(2);
        Report << "Here is your account information!" << std::endl;
        Report << "Ending balance: $" << balance << std::endl;
        Report << "Total Deposit Amount: $" << totalDeposits << std::endl;
        Report << "Total Withdrawl Amount: $" << totalWithdrawls << std::endl;
        Report << "Earned interest: $" << interestAccumulated << std::endl;
        Report << "\n_________________________________________________________\n" << std::endl;
        Report << "End of your account information! Have a good day!";
        //close Report.txt file
        Report.close();
        return 0;
    
}
