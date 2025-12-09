Public Class frmPlanetaryWeight


    Private Sub radMarsWeight_CheckedChanged(sender As Object, e As EventArgs) Handles radMarsWeight.CheckedChanged

    End Sub

    Private Sub frmPlanetaryWeight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtWeightInput.Focus()
        lblDisplayWeight.Text = ""
        txtWeightInput.Text = ""
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtWeightInput.Clear()
        lblDisplayWeight.Text = ""
        radMarsWeight.Checked = True
        radVenusWeight.Checked = False
        txtWeightInput.Focus()

    End Sub

    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click

        Dim decUserWeight As Decimal
        Dim decWeightMarsKilo As Decimal
        Dim decWeightMarsPound As Decimal
        Dim decWeightVenusKilo As Decimal
        Dim decWeightVenusPound As Decimal



        Dim kilograms As Decimal = 0.454
        Dim venusWeight As Decimal = 0.907
        Dim marsWeight As Decimal = 0.377

        If IsNumeric(txtWeightInput.Text) Then
            decUserWeight = Convert.ToDecimal(txtWeightInput.Text)
            If decUserWeight > 0 Then
                If radMarsWeight.Checked Then
                    decWeightMarsKilo = decUserWeight * kilograms * marsWeight
                    decWeightMarsPound = decUserWeight * marsWeight
                    lblDisplayWeight.Text = "Your weight on Mars in Kilograms is " & decWeightMarsKilo.ToString("F1") _
                        & ". Your weight on Mars in Pounds is " & decWeightMarsPound.ToString("F1")

                ElseIf radVenusWeight.Checked Then
                    decWeightVenusKilo = decUserWeight * kilograms * venusWeight
                    decWeightVenusPound = decUserWeight * venusWeight
                    lblDisplayWeight.Text = "Your weight on Venus in Kilograms is " & decWeightVenusKilo.ToString("F1") _
                        & " . Your wieght on Venus in Pounds is " & decWeightVenusPound.ToString("F1")


                End If

            Else
                MsgBox("You entered" & decUserWeight.ToString() & ". Enter a positive weight", 17, "Input Error")
                txtWeightInput.Text = ""
                txtWeightInput.Focus()

            End If
        Else
            MsgBox("Enter the weight you would like to convert.", 17, "input error")
            txtWeightInput.Text = ""
            txtWeightInput.Focus()

        End If

    End Sub
End Class
