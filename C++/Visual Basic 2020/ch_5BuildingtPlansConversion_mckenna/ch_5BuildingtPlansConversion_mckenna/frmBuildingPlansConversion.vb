Public Class frmBuildingPlanConversion
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUserInput.Clear()
        lblDisplayConversion.Text = ""
        radImperialConversion.Checked = True
        radMetricConversion.Checked = False
        txtUserInput.Focus()

    End Sub

    Private Sub frmBuildingPlanConversion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUserInput.Clear()
        lblDisplayConversion.Text = ""
        radImperialConversion.Checked = True
        radMetricConversion.Checked = False
        txtUserInput.Focus()
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim decUserInput As Decimal
        Dim decMetricToImperial As Decimal
        Dim decImperialToMetric As Decimal

        Dim decMetricConversion As Decimal = 0.0254
        Dim decImpercialConversion As Decimal = 39.37008

        If IsNumeric(txtUserInput.Text) Then
            decUserInput = Convert.ToDecimal(txtUserInput.Text)
            If radImperialConversion.Checked Then
                decMetricToImperial = decUserInput * decImpercialConversion
                lblDisplayConversion.Text = "You are converting from Metric to Imperial, you end up with " _
                & decMetricToImperial.ToString("N3") & " Inches."
            ElseIf radMetricConversion.Checked Then
                decImperialToMetric = decUserInput * decMetricConversion
                lblDisplayConversion.Text = "You are converting from Metric to Imperial, you end up with " _
                & decImperialToMetric.ToString("N3") & " Inches."

            End If

        Else
            MsgBox("You entered an invalid entry. Please enter the numeric amount you wish to convert.", 17, "Input Error")
        End If

    End Sub

    Private Sub lblInputLead_Click(sender As Object, e As EventArgs) Handles lblInputLead.Click

    End Sub
End Class
