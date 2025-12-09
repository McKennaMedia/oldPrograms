// program-1-FilePreviewer-pg-925.cpp : This file contains the 'main' function. Program execution begins and ends there.
//this program reads the first 10 lines of a file entered by the user
//if it is less than 10 lines, display entire file with a msg saying the entire file is being viewed

#include <iostream>
#include <fstream>
#include <string>

using namespace std;

int main()
{   //holds the user entered file name as txt
    string userFile;
    fstream fileName;
    string linesInFile;
    const int AMOUNTREAD = 10;
    int count = 0;

    cout << "Please enter the name of the file here: ";
    cin >> userFile;

    //try opening the file
    fileName.open(userFile, ios::in);

    //checkif file opened
    if (fileName.fail()) {
        //dispaly error msg
        cout << "File not found!" << endl;
        cout << "Program terminated successfully!" << endl;
        exit(1);
    }

    //read and display the contents of the first 10 lines
    //increments to keep track
    cout << "Here is the preview of the file named" << userFile << endl;

    while ( count < 10) {
        if (fileName.eof()) {
            cout << "The end of the file was reached and there were " << count << " lines in that file!" << endl;
            break;
        }
        getline(fileName, linesInFile);
        cout << linesInFile << endl;
        count++;
    }

    cout << "File is now closing..." << endl;
    //close the file
    fileName.close();
    
    cout << "Program is now terminating..." << endl;
    exit(2);

}


