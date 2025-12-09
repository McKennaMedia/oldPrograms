Public Class frmBroadwayDiscounts
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtInputGroupSize.Clear()
        lblDisplayTotal.Text = ""
        txtInputGroupSize.Focus()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtInputGroupSize.Clear()
        lblDisplayTotal.Text = ""
        txtInputGroupSize.Focus()

    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim decUserInput As Decimal = txtInputGroupSize.Text
        Dim decDiscount1 As Decimal = 249D
        Dim decDiscount2 As Decimal = 219D
        Dim decDiscount3 As Decimal = 199D
        Dim decDiscount4 As Decimal = 169D

        Dim decDiscount As Decimal
        Dim decGroupTotal As Decimal



        Select Case decUserInput
            Case 1 To 8
                decDiscount1 = 249D
                decGroupTotal = decDiscount1 * decUserInput
                lblDisplayTotal.Text = "Your Groups Total Cost is " & decGroupTotal.ToString("C")
            Case 9 To 12
                decDiscount2 = 219D
                decGroupTotal = decDiscount2 * decUserInput
                lblDisplayTotal.Text = "Your Groups Total Cost is " & decGroupTotal.ToString("C")
            Case 13 To 24
                decDiscount3 = 199D
                decGroupTotal = decDiscount3 * decUserInput
                lblDisplayTotal.Text = "Your Groups Total Cost is " & decGroupTotal.ToString("C")
            Case 25 To 99
                decDiscount4 = 169D
                decGroupTotal = decDiscount4 * decUserInput
                lblDisplayTotal.Text = "Your Groups Total Cost is " & decGroupTotal.ToString("C")
            Case Else
                MsgBox("You entered " & decUserInput.ToString() &
                       " Please enter a number between 1 and 99 to calculate total cost.", 17, "Input Error")
        End Select


    End Sub
End Class
