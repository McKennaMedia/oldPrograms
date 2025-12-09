Public Class frmDeckingCostCalc
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim int



        MsgBox("Enter the Sqaure Footage of Decking", 1 Or 16, "Input Error")
        MsgBox("You entered " & decFootage.ToString() & "Enter a Positive Number", 17, "Input Error")
    End Sub
End Class
