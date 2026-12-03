Public Class frmManagePilots
    Private Sub btnaddpilots_Click(sender As Object, e As EventArgs) Handles btnaddpilots.Click
        Dim frmadddpilotsdisplay As New frmAddPilot
        frmadddpilotsdisplay.ShowDialog()
    End Sub

    Private Sub btnaddpilottoflights_Click(sender As Object, e As EventArgs) Handles btnaddpilottoflights.Click
        Dim frmaddpilottoflights As New frmAddPilotToFlights
        frmaddpilottoflights.ShowDialog()
    End Sub
End Class