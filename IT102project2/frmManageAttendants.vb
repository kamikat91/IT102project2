Public Class frmManageAttendants
    Private Sub btnaddattendant_Click(sender As Object, e As EventArgs) Handles btnaddattendant.Click
        Dim frmaddattendantsdisplay As New frmAddAttendants
        frmaddattendantsdisplay.ShowDialog()
    End Sub

    Private Sub btnaddattendantstoflights_Click(sender As Object, e As EventArgs) Handles btnaddattendantstoflights.Click
        Dim frmaddattendantstoflightsdisplay As New frmAddAttendantsToFlights
        frmaddattendantstoflightsdisplay.ShowDialog()
    End Sub
End Class