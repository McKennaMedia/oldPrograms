Public Class frmIMAXTheatre

    Private Sub lblHeader_Click(sender As Object, e As EventArgs) Handles lblHeader.Click

    End Sub

    Private Sub frmIMAXTheatre_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblTicketNumberLead.Visible = False
        txtTickets.Visible = False
        btnClear.Visible = False
        btnCost.Visible = False
        lblTotal.Text = ""
        txtTickets.Clear()


    End Sub


    Private Sub cboTicketType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTicketType.SelectedIndexChanged
        lblTicketNumberLead.Visible = True
        txtTickets.Visible = True
        btnClear.Visible = True
        btnCost.Visible = True
        txtTickets.Clear()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lblTicketNumberLead.Visible = False
        txtTickets.Visible = False
        btnClear.Visible = False
        btnCost.Visible = False
        lblTotal.Text = ""
    End Sub

    Private Sub btnCost_Click(sender As Object, e As EventArgs) Handles btnCost.Click


    End Sub
End Class
