Public Class frmSeattleWalkingTour




    Const _cdecPricePerTicket As Decimal = 14.99
    Const _cdecBookingFee As Decimal = 1.99



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblCostPerTicketHeading.Text = _cdecPricePerTicket.ToString("C") & " per Mile"
        lblTotalTicketCostDisplayed.Text = ""
        txtUserInput.Focus()



    End Sub

    Private Sub lblHeading_Click(sender As Object, e As EventArgs) Handles lblHeading.Click

    End Sub

    Private Sub lblCostPerTicketHeading_Click(sender As Object, e As EventArgs) Handles lblCostPerTicketHeading.Click

    End Sub

    Private Sub lblTicketAmount_Click(sender As Object, e As EventArgs) Handles lblTicketAmount.Click

    End Sub

    Private Sub txtUserInput_TextChanged(sender As Object, e As EventArgs) Handles txtUserInput.TextChanged
        txtUserInput.Focus()

    End Sub

    Private Sub lblTotalTicketCost_Click(sender As Object, e As EventArgs) Handles lblTotalTicketCost.Click

    End Sub

    Private Sub lblTotalTicketCostDisplayed_Click(sender As Object, e As EventArgs) Handles lblTotalTicketCostDisplayed.Click

    End Sub

    Private Sub btnDisplayCost_Click(sender As Object, e As EventArgs) Handles btnDisplayCost.Click
        Dim strNumberOfTickets As String
        Dim intNumberOfTickets As Integer
        Dim decTotalCost As Decimal

        strNumberOfTickets = txtUserInput.Text
        intNumberOfTickets = Convert.ToInt32(strNumberOfTickets)
        decTotalCost = intNumberOfTickets * _cdecPricePerTicket + _cdecBookingFee
        lblTotalTicketCostDisplayed.Text = decTotalCost.ToString("C")


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUserInput.Clear()
        lblTotalTicketCostDisplayed.Text = ""
        txtUserInput.Focus()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()

    End Sub
End Class
