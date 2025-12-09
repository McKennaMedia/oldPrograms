Public Class frmLondonTubeTickets
    Private Sub lblTotalCost_Click(sender As Object, e As EventArgs) Handles lblTotalCost.Click

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtTicketInput.Clear()
        lblTotalCost.Text = ""
        radZone1_3.Checked = True
        radZones1_5.Checked = False
        radZones1_6.Checked = False
        txtTicketInput.Focus()

    End Sub

    Private Sub frmLondonTubeTickets_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtTicketInput.Clear()
        lblTotalCost.Text = ""
        radZone1_3.Checked = True
        radZones1_5.Checked = False
        radZones1_6.Checked = False
        txtTicketInput.Focus()
    End Sub

    Private Sub btnCalculateTotal_Click(sender As Object, e As EventArgs) Handles btnCalculateTotal.Click
        Dim intNumberOfTickets As Integer
        Dim decCostOfZone1_3 As Decimal
        Dim decCostOfZone1_5 As Decimal
        Dim decCostOfZone1_6 As Decimal
        'This is already in US currency.
        Dim decZone1_3 As Decimal = 6.46
        Dim decZone1_5 As Decimal = 7.78
        Dim decZone1_6 As Decimal = 7.91

        If IsNumeric(txtTicketInput.Text) Then
            intNumberOfTickets = Convert.ToDecimal(txtTicketInput.Text)
            If intNumberOfTickets > 0 Then
                If radZone1_3.Checked Then
                    decCostOfZone1_3 = intNumberOfTickets * decZone1_3
                    lblTotalCost.Text = decCostOfZone1_3.ToString("C")
                ElseIf radZones1_5.Checked Then
                    decCostOfZone1_5 = intNumberOfTickets * decZone1_5
                    lblTotalCost.Text = decCostOfZone1_5.ToString("C")
                ElseIf radZones1_6.Checked Then
                    decCostOfZone1_6 = intNumberOfTickets * decZone1_6
                    lblTotalCost.Text = decCostOfZone1_6.ToString("C")

                End If
            Else
                MsgBox("Please Enter a positive number above 0 to continue.", 17, "Input Error")
                txtTicketInput.Text = ""
                txtTicketInput.Focus()
            End If
        Else
            MsgBox("Please Enter a positive number above 0 to continue.", 17, "Input Error")
            txtTicketInput.Text = ""
            txtTicketInput.Focus()


        End If

    End Sub
End Class
