Imports System.Data.SQLite

Public Class frmEmployeeLogin
    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim strloginID As String
        Dim strpassword As String
        strloginID = txtloginID.Text
        strpassword = txtpassword.Text

        Dim strQuery As String = "SELECT * FROM TStaff WHERE strEmployeeLoginID = @strloginID AND strEmployeePassword = @strpassword"

        Using command As New SQLiteCommand(strQuery, conn)
            command.Parameters.AddWithValue("@strloginID", strloginID)
            command.Parameters.AddWithValue("@strpassword", strpassword)

            Using reader As SQLiteDataReader = command.ExecuteReader()
                If reader.HasRows Then
                    reader.Read()
                    Dim strRole As String = reader("strEmployeeRole").ToString()
                    Dim intEmployeeKey As Integer = Convert.ToInt32(reader("strEmployeeTableKey"))
                    If strRole = "Pilot" Then
                        Dim intPilotID As Integer = intEmployeeKey
                        Dim frmPilotMenuDisplay As New frmPilotMainMenu(intEmployeeKey)
                        frmPilotMenuDisplay.ShowDialog()
                    ElseIf strRole = "Attendant" Then
                        Dim intAttendantID As Integer = intEmployeeKey
                        Dim frmAttendantMenuDisplay As New frmAttendantMainMenu(intEmployeeKey)
                        frmAttendantMenuDisplay.ShowDialog()
                    ElseIf strRole = "Admin" Then
                        Dim frmAdminMenuDisplay As New frmAdminMainMenuForm()
                        frmAdminMenuDisplay.ShowDialog()
                    End If
                Else
                    MessageBox.Show("Invalid login credentials.", "Login Failed")
                End If
            End Using
        End Using

    End Sub
End Class