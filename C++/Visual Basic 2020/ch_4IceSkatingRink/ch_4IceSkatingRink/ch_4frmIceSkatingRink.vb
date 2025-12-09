Public Class frmIceSkatingRink
    Private Sub btnCalculateVolume_Click(sender As Object, e As EventArgs) Handles btnCalculateVolume.Click
        Dim strLength As String
        Dim decLegth As Decimal

        strLength = txtLength.Text
        decLegth = Convert.ToDecimal(strLength)


        Dim strWidth As String
        Dim decWidth As Decimal

        strWidth = txtWidth.Text
        decWidth = Convert.ToDecimal(strWidth)


        Dim strDepth As String
        Dim decDepth As Decimal

        strDepth = txtDepth.Text
        decDepth = Convert.ToDecimal(strDepth)


        Dim decTotalVolume As Decimal

        decTotalVolume = decLegth * decWidth * decDepth
        lblTotalVolumeDisplay.Text = decTotalVolume.ToString("f2") & " Cubic feet of ice."


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtLength.Clear()
        txtWidth.Clear()
        txtDepth.Clear()
        lblTotalVolumeDisplay.Text = ""
        txtLength.Focus()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()

    End Sub

    Private Sub frmIceSkatingRink_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtLength.Focus()
        txtWidth.Text = ""
        txtDepth.Text = ""
        txtLength.Text = ""
        lblTotalVolumeDisplay.Text = ""



    End Sub
End Class
