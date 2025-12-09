// program2CelsiusTemperatureTable.cpp : This file contains the 'main' function. Program execution begins and ends there.
//Program 2 celsius temperatrue table
//this displays every 5 degrees for celsius and fahrenheit
//conor Mckenna

#include <iostream>
#include <iomanip>

using namespace std;
//function prototype
double celsius(double);

int main()
{   //create a constant for the minimum temperature
    const int MIN_TEMP = 0;
    //create a constant for max temperature
    const int MAX_TEMP = 100;
    //create a celsius variable
    double celsi;


    //create a header that displays fahrenheit and celsius
    cout << "Fahrenheit" << "         "  << "Celsius\n";
    cout << "___________________________________________\n";


    //create a variable to hold min temp which will increment by 5 every iteration
    double ctotal = MIN_TEMP;
    do

    {
        //call the function for conversion
        celsi = celsius(ctotal);
        //display the data
        cout << " " << ctotal << "             ";
        cout << " " << celsi << endl;
        //increment by 5
        ctotal += 5;

    } while (ctotal <= MAX_TEMP);



    return 0;

}
//create a function to convert to celsius from fahrenheit
double celsius(double farenh)
{
    return (5.0 / 9.0) * (farenh - 32.00);
}



