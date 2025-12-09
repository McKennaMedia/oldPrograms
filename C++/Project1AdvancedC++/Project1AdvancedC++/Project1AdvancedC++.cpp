
#include <fstream>
#include <string>
#include <iomanip>
#include <iostream>
using namespace std;


//create a class to hold the payroll data, each object will hold the pay rate and hours worked
//one object will represent one person, total = 7

class payRoll {

    //create private variables to hold employee data, 
private: double hours, payRate;

       //create a constructor and setter and getter, public
public:
    //this will be the default constructor
    payRoll() {
        //initialize the variables to 0
        hours = 0.00;
        payRate = 0.00;
    }

    //***********************************************************create settermethods, void**********************************************************************

    //this will set the time the employee's worked into hours
    void setHours(double timeWorked) {
        hours = timeWorked;
    }

    //setter for pay rate

    void setPay(double hourlyPay) {
        payRate = hourlyPay;
    }

    //************************************* gross pay getter method******************************************************************************************

    //this method computes the gross pay, hours worked * pay rate

    double getGrossPay() {

        double grossPay = 0.00;
        grossPay = hours * payRate;
        return grossPay;
    }

    //*******************************************************end of setter and getter methods**************************************************************
    

};
int main()
{
    //create a constant to hold the designated number of employees
    const int NUM_EMPOLYEES = 7;
    

    //create an array [7] from the object class payRoll
    payRoll employee[NUM_EMPOLYEES];

    //variables to hold hours worked this week, the employee's pay rate and loop control variable
    //to traverse the array and hold the employee's number
    double hoursWorked,                      
           payRate;     

    int employeeNum;  

    ifstream data;



    // Open data file and check to make sure it opened correctly
    // if the file doesn't open correctly, display error message

    data.open("payroll.dat");

    if (!data)
        cout << "There was an error opening data file!\n" << endl;


    //if data file opened correctly, input the data from the file into the payRoll array objects
    else
    {
        // Input and store work information for each employee
        for (int employeeNum = 0; employeeNum < NUM_EMPOLYEES; employeeNum++)
        {
            data >> hoursWorked >> payRate; // store the data in our variables
            employee[employeeNum].setHours(hoursWorked);// set the employee's hours worked  into their object
            employee[employeeNum].setPay(payRate);// set their pay rate into the object

        }


        // Close the data file
        data.close();

        // Print out gross pay for each employee
        cout << "Employee  Gross pay" << endl;

        cout << "________  _________" << endl;

        //set up the iomanip
        cout << showpoint << fixed << setprecision(2);


        //diplay each object in the array using a for loop,
        //use .get for each object to display their gross pay
        for (employeeNum = 0; employeeNum < NUM_EMPOLYEES; employeeNum++)
        {

            cout << "   " << (employeeNum + 1) << ": --- $";
             
            cout << setw(4) << employee[employeeNum].getGrossPay() << endl;

        }
    }
    return 0;
}



