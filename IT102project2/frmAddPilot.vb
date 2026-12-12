Imports System.Data.SQLite

Public Class frmAddPilot
    Private Sub frmAddPilot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strQuery As String = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles"
        Using command As New SQLiteCommand(strQuery, conn)
            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()
            adapter.Fill(dataTable)

            cbopilotroles.DataSource = dataTable
            cbopilotroles.DisplayMember = "strPilotRole"
            cbopilotroles.ValueMember = "intPilotRoleID"
        End Using
    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As String
        Dim strDateOfHire As String
        Dim strDateOfTermination As String
        Dim strDateOfLicense As String
        Dim intPilotRoleID As Integer
        Dim intNextPrimaryKey As Integer
        Dim strloginID As String
        Dim strpassword As String
        Dim intNextStaffKey As Integer

        strFirstName = txtfirstname.Text
        strLastName = txtlastname.Text
        strEmployeeID = txtemployeeID.Text
        strDateOfHire = txtdateofhire.Text
        strDateOfTermination = txtdateoftermination.Text
        strDateOfLicense = txtdateoflicense.Text
        intPilotRoleID = cbopilotroles.SelectedValue
        strloginID = txtloginID.Text
        strpassword = txtpassword.Text

        Dim strKeyQuery As String = "SELECT MAX(intPilotID) + 1 FROM TPilots"
        Using command As New SQLiteCommand(strKeyQuery, conn)
            Using reader As SQLiteDataReader = command.ExecuteReader()
                reader.Read()
                intNextPrimaryKey = reader.GetInt32(0)
            End Using
        End Using
        '' this query gets the primary key for TStaff

        Dim strStaffKeyQuery As String = "SELECT MAX(intStaffID) + 1 FROM TStaff"
        Using command As New SQLiteCommand(strStaffKeyQuery, conn)
            Using reader As SQLiteDataReader = command.ExecuteReader()
                reader.Read()
                intNextStaffKey = reader.GetInt32(0)
            End Using
        End Using
        '' this query inserts into TStaff

        Dim strInsertStaffQuery As String =
            $"INSERT INTO TStaff VALUES 
                ({intNextStaffKey}, '{strloginID}', '{strpassword}', 'Pilot', {intNextPrimaryKey})"
        Using command As New SQLiteCommand(strInsertStaffQuery, conn)
            command.ExecuteNonQuery()
        End Using
        '' this query get the primary key
        Dim strInsertQuery As String =
            $"INSERT INTO TPilots VALUES 
                ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', '{strEmployeeID}',
                '{strDateOfHire}', '{strDateOfTermination}',
                '{strDateOfLicense}', {intPilotRoleID}, {intNextStaffKey})"
        Using command As New SQLiteCommand(strInsertQuery, conn)
            command.ExecuteNonQuery()
        End Using
        '' this query does the insert

    End Sub
End Class