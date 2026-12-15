Public Class frmAdminMainMenuForm
    Private Sub btnmanagepilots_Click(sender As Object, e As EventArgs) Handles btnmanagepilots.Click
        Dim frmmanagepilotsdisplay As New frmManagePilots
        frmmanagepilotsdisplay.ShowDialog()
    End Sub

    Private Sub btnmanageattendants_Click(sender As Object, e As EventArgs) Handles btnmanageattendants.Click
        Dim frmmanageattendants As New frmManageAttendants
        frmmanageattendants.ShowDialog()
    End Sub

    Private Sub btncreateflights_Click(sender As Object, e As EventArgs) Handles btncreateflights.Click
        Dim frmAddFlights As New frmAddFlights
        frmAddFlights.ShowDialog()
    End Sub
End Class