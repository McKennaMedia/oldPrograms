Imports System.ComponentModel
Imports System.Globalization
Imports System.Net.Configuration
Imports System.Runtime.CompilerServices
Imports System.Security.Policy

Public Class frmOrlandoAirBnb



    'Cost for bike rental contant
    Const _cdecPricePerNight As Decimal = 79.0





    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblCostPerNight.Click



    End Sub

    Private Sub lblHeader_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'this displays the price per day in the label object when the form opens
        ' it will also clear the text for the label object of the total cost display
        'puts focus on the text box object
        lblCostPerNight.Text = "Only " & _cdecPricePerNight.ToString("C") & " per Day!"
        lblTotalCostDisplayed.Text = ""
        txtNumberOfNights.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close() 'closes the form

    End Sub

    Private Sub btnDisplayCost_Click(sender As Object, e As EventArgs) Handles btnDisplayCost.Click
        'this will calculate the cost using the user input and mutiply it by
        'the cost per night and display it in the label object

        Dim strNumberOfNights As String
        Dim intNumberOfNights As Integer
        Dim decTotalCost As Decimal

        strNumberOfNights = txtNumberOfNights.Text
        intNumberOfNights = Convert.ToInt32(strNumberOfNights)
        decTotalCost = intNumberOfNights * _cdecPricePerNight
        lblTotalCostDisplayed.Text = decTotalCost.ToString("C")



    End Sub

    Private Sub txtNumberOfNights_TextChanged(sender As Object, e As EventArgs) Handles txtNumberOfNights.TextChanged
        txtNumberOfNights.Focus() 'puts focus on the text box object

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        'the clear button will clear the textbox object
        ' clear the label object which displays the total cost
        ' and put focus back into the text box object
        txtNumberOfNights.Clear()
        lblTotalCostDisplayed.Text = ""
        txtNumberOfNights.Focus()




    End Sub

    Private Sub lblTotalCostDisplayed_Click(sender As Object, e As EventArgs) Handles lblTotalCostDisplayed.Click

    End Sub

    Private Sub lblHeader_Click(sender As Object, e As EventArgs) Handles lblHeader.Click

    End Sub
End Class
