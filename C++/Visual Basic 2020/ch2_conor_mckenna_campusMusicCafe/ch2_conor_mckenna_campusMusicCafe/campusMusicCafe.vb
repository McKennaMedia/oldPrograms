Public Class frmCampusMusicCafe
    Private Sub lblFacebookPageInfo_Click(sender As Object, e As EventArgs) Handles lblFacebookPageInfo.Click

    End Sub

    Private Sub btnLocationInformation_Click(sender As Object, e As EventArgs) Handles btnLocationInformation.Click
        btnExitWindow.Visible = True
        lblDetails.Visible = True


    End Sub

    Private Sub btnExitWindow_Click(sender As Object, e As EventArgs) Handles btnExitWindow.Click
        Close()


    End Sub
End Class
