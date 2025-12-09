Public Class frmPayrollCalculator

    'FICA tax = 7.65%
    'Federal tax = 22%
    'Income tax = 4%
    ' calculate and display the biweekly payroll's tax and total after tax


    Const _cdecFicaTax As Decimal = 0.0765
    Const _cdecFederalTax As Decimal = 0.22
    Const _cdecStateIncomeTax As Decimal = 0.04

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtGrossPayInput.Text = ""
        lblFederalTax.Text = ""
        lblFicaTax.Text = ""
        lblStateIncomeTax.Text = ""
        lblNetPay.Text = ""
        txtGrossPayInput.Focus()

    End Sub

    Private Sub btnCalculatePay_Click(sender As Object, e As EventArgs) Handles btnCalculatePay.Click
        'variables for taxes and user inputs

        Dim strGrossPay As String
        Dim decGrossPay As Decimal
        Dim decFicaTax As Decimal
        Dim decFederalTax As Decimal
        Dim decStateTax As Decimal
        Dim decNetPay As Decimal
        Dim decTaxDeduction As Decimal


        'variable calcualtions for taxes and the outputs
        strGrossPay = txtGrossPayInput.Text
        decGrossPay = Convert.ToDecimal(strGrossPay)


        decFicaTax = _cdecFicaTax * decGrossPay
        lblFicaTax.Text = decFicaTax.ToString("C")

        decFederalTax = _cdecFederalTax * decGrossPay
        lblFederalTax.Text = decFederalTax.ToString("C")

        decStateTax = _cdecStateIncomeTax * decGrossPay
        lblStateIncomeTax.Text = decStateTax.ToString("C")

        decTaxDeduction = decFicaTax + decFederalTax + decStateTax

        decNetPay = decGrossPay - decTaxDeduction
        lblNetPay.Text = decNetPay.ToString("C")




    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtGrossPayInput.Clear()
        lblFederalTax.Text = ""
        lblFicaTax.Text = ""
        lblStateIncomeTax.Text = ""
        lblNetPay.Text = ""
        txtGrossPayInput.Focus()



    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles picMoneyFalling2.Click

    End Sub

    Private Sub lblHeadingPayrollCalc_Click(sender As Object, e As EventArgs) Handles lblHeadingPayrollCalc.Click

    End Sub
End Class
