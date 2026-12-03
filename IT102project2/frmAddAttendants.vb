Imports System.Data.SQLite

Public Class frmAddAttendants
    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        Dim strFirstName As String = txtfirstname.Text
        Dim strLastName As String = txtlastname.Text
        Dim strEmployeeID As String = txtemployeeID.Text
        Dim strDateOfHire As String = txtdateofhire.Text
        Dim strDateOfTermination As String = txtdateoftermination.Text
        Dim intNextPrimaryKey As Integer

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT MAX(intAttendantID) + 1 FROM TAttendants"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using
            '' this query get the primary key
            Dim strInsertQuery As String =
                $"INSERT INTO TAttendants VALUES 
                ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', '{strEmployeeID}',
                '{strDateOfHire}', '{strDateOfTermination}')"
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            End Using
            '' this query does the insert
        End Using
    End Sub
End Class