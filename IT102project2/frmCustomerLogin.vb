Imports System.Data.SQLite
Imports System.IO

Public Class frmCustomerLogin
    Private Sub btnnewcustomer_Click(sender As Object, e As EventArgs) Handles btnnewcustomer.Click
        Dim frmaddcustomerdisplay As New frmAddCustomer
        frmaddcustomerdisplay.ShowDialog()
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim strloginID As String
        Dim strpassword As String
        strloginID = txtloginID.Text
        strpassword = txtpassword.Text

        Dim strQuery As String = "SELECT * FROM TPassengers WHERE strloginID = @strloginID AND strpassword = @strpassword"

        Using command As New SQLiteCommand(strQuery, conn)
            command.Parameters.AddWithValue("@strloginID", strloginID)
            command.Parameters.AddWithValue("@strpassword", strpassword)

            Using reader As SQLiteDataReader = command.ExecuteReader()
                If reader.HasRows Then
                    reader.Read()
                    Dim intPassengerID As Integer = Convert.ToInt32(reader("intPassengerID"))
                    Dim frmCustomerMainMenudisplay As New frmCustomerMainMenu(intPassengerID)
                    frmCustomerMainMenudisplay.ShowDialog()
                Else
                    MessageBox.Show("Invalid login credentials.", "Login Failed")
                End If
            End Using
        End Using

    End Sub
End Class