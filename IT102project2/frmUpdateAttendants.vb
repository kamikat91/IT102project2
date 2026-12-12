Imports System.Data.SQLite
Imports System.IO

Public Class frmUpdateAttendants
    Dim intAttendantID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub frmUpdateAttendants_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim strSelectAttendant As String = "SELECT TAttendants.*, TStaff.strEmployeeLoginID, TStaff.strEmployeePassword " &
                                       "FROM TAttendants " &
                                       "JOIN TStaff ON TAttendants.intStaffID = TStaff.intStaffID " &
                                       "WHERE TAttendants.intAttendantID = @intAttendantID"
        Using cmdAttendant As New SQLiteCommand(strSelectAttendant, conn)
                cmdAttendant.Parameters.AddWithValue("@intAttendantID", intAttendantID)

                Using reader As SQLiteDataReader = cmdAttendant.ExecuteReader()
                    If reader.Read() Then
                        txtfirstname.Text = reader("strFirstName").ToString()
                        txtlastname.Text = reader("strLastName").ToString()
                        txtemployeeID.Text = reader("strEmployeeID").ToString()
                        txtdateofhire.Text = reader("dtmDateOfHire").ToString()
                    txtdateoftermination.Text = reader("dtmDateOfTermination").ToString()
                    txtloginID.Text = reader("strEmployeeLoginID").ToString()
                    txtpassword.Text = reader("strEmployeePassword").ToString()
                End If
                End Using
            End Using

    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        If String.IsNullOrWhiteSpace(txtfirstname.Text) OrElse
           String.IsNullOrWhiteSpace(txtlastname.Text) OrElse
           String.IsNullOrWhiteSpace(txtemployeeID.Text) OrElse
           String.IsNullOrWhiteSpace(txtdateofhire.Text) OrElse
           String.IsNullOrWhiteSpace(txtdateoftermination.Text) Then
            MessageBox.Show("All fields are required. Please fill in every box.", "Validation Error")
            Exit Sub
        End If

        Dim strFirstName As String = txtfirstname.Text
        Dim strLastName As String = txtlastname.Text
        Dim strEmployeeID As String = txtemployeeID.Text
        Dim strDateOfHire As String = txtdateofhire.Text
        Dim strDateOfTermination As String = txtdateoftermination.Text
        Dim strloginID As String = txtloginID.Text
        Dim strpassword As String = txtpassword.Text

        Dim strUpdateQuery As String =
            "UPDATE TAttendants " &
            "SET strFirstName = @strFirstName, " &
            "    strLastName = @strLastName, " &
            "    strEmployeeID = @strEmployeeID, " &
            "    dtmDateOfHire = @dtmDateOfHire, " &
            "    dtmDateOfTermination = @dtmDateOfTermination " &
            "WHERE intAttendantID = @intAttendantID"


        Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.Parameters.AddWithValue("@strFirstName", strFirstName)
                command.Parameters.AddWithValue("@strLastName", strLastName)
                command.Parameters.AddWithValue("@strEmployeeID", strEmployeeID)
                command.Parameters.AddWithValue("@dtmDateOfHire", strDateOfHire)
                command.Parameters.AddWithValue("@dtmDateOfTermination", strDateOfTermination)
                command.Parameters.AddWithValue("@intAttendantID", intAttendantID)

                command.ExecuteNonQuery()
            End Using


        Dim strUpdateStaffQuery As String =
            "UPDATE TStaff " &
            "SET strEmployeeLoginID = @strEmployeeLoginID, " &
            "    strEmployeePassword = @strEmployeePassword " &
            "WHERE intStaffID = (SELECT intStaffID FROM TAttendants WHERE intAttendantID = @intAttendantID)"

        Using cmdStaff As New SQLiteCommand(strUpdateStaffQuery, conn)
            cmdStaff.Parameters.AddWithValue("@strEmployeeLoginID", strloginID)
            cmdStaff.Parameters.AddWithValue("@strEmployeePassword", strpassword)
            cmdStaff.Parameters.AddWithValue("@intAttendantID", intAttendantID)

            cmdStaff.ExecuteNonQuery()
        End Using

        MessageBox.Show("Row updated!")
    End Sub
End Class