Public Class frmComicConvention
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtGroupSizeInput.TextChanged

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtGroupSizeInput.Clear()
        lblRegistrationCost.Text = ""
        radConvention.Checked = True
        radConventionAutographs.Checked = False
        radConventionSuperheroExperiance.Checked = False
        txtGroupSizeInput.Focus()

    End Sub

    Private Sub frmComicConvention_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtGroupSizeInput.Focus()
        lblRegistrationCost.Text = ""
        txtGroupSizeInput.Text = ""
        radConventionSuperheroExperiance.Checked = True



    End Sub

    Private Sub btnCalculateCost_Click(sender As Object, e As EventArgs) Handles btnCalculateCost.Click
        Dim intGroupSize As Integer

        Dim decCostConventionSuperheroExp As Decimal
        Dim decCostConventionAutographs As Decimal
        Dim decCostConventionstandard As Decimal
        'Cost of badges
        Dim decConventionSuperheroExp As Decimal = 380.0
        Dim decConventionAutographs As Decimal = 275.0
        Dim decConvention As Decimal = 209.0

        If IsNumeric(txtGroupSizeInput.Text) Then
            intGroupSize = Convert.ToDecimal(txtGroupSizeInput.Text)
            If intGroupSize > 0 And intGroupSize <= 20 Then
                If radConventionSuperheroExperiance.Checked Then
                    decCostConventionSuperheroExp = intGroupSize * decConventionSuperheroExp
                    lblRegistrationCost.Text = "Your total cost is: " & decCostConventionSuperheroExp.ToString("C")
                ElseIf radConventionAutographs.Checked Then
                    decCostConventionAutographs = intGroupSize * decConventionAutographs
                    lblRegistrationCost.Text = "your total cost is: " & decCostConventionAutographs.ToString("C")
                ElseIf radConvention.Checked Then
                    decCostConventionstandard = intGroupSize * decConvention
                    lblRegistrationCost.Text = "Your total cost is: " & decCostConventionstandard.ToString("C")

                End If
            Else
                MsgBox("Please enter a number between 1 and 20", 17, "Input Error")
            End If
        Else
            MsgBox("Please enter a number between 1 and 20", 17, "Input Error")
        End If

    End Sub
End Class
