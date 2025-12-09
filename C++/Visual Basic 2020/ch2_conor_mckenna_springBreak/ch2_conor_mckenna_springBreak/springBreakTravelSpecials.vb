Public Class frmSpringBreakTravelSpecials
    Private Sub btnMyrtleBeach_Click(sender As Object, e As EventArgs) Handles btnMyrtleBeach.Click
        btnBookTrip.Visible = True

        picMyrtleBeach.Visible = True
        picKeyWest.Visible = False
        picVeniceBeach.Visible = False

    End Sub

    Private Sub btnKeyWest_Click(sender As Object, e As EventArgs) Handles btnKeyWest.Click
        btnBookTrip.Visible = True

        picMyrtleBeach.Visible = False
        picKeyWest.Visible = True
        picVeniceBeach.Visible = False
    End Sub

    Private Sub btnVeniceBeach_Click(sender As Object, e As EventArgs) Handles btnVeniceBeach.Click
        btnBookTrip.Visible = True

        picMyrtleBeach.Visible = False
        picKeyWest.Visible = False
        picVeniceBeach.Visible = True

    End Sub

    Private Sub btnExitWindow_Click(sender As Object, e As EventArgs) Handles btnExitWindow.Click
        Close()

    End Sub

    Private Sub btnBookTrip_Click(sender As Object, e As EventArgs) Handles btnBookTrip.Click
        btnMyrtleBeach.Enabled = False
        btnKeyWest.Enabled = False
        btnVeniceBeach.Enabled = False
        lblEnjoy.Visible = True
        btnExitWindow.Visible = True


    End Sub
End Class
