Imports System.Data.SQLite
Imports System.IO

Public Class frmAddCustomer
    Private Sub frmAddCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strQuery As String = "SELECT intStateID, strState FROM TStates"
        Using command As New SQLiteCommand(strQuery, conn)
            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()
            adapter.Fill(dataTable)

            cbostate.DataSource = dataTable
            cbostate.DisplayMember = "strState"
            cbostate.ValueMember = "intStateID"
        End Using
    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        If String.IsNullOrWhiteSpace(txtfirstname.Text) OrElse
           String.IsNullOrWhiteSpace(txtlastname.Text) OrElse
           String.IsNullOrWhiteSpace(txtaddress.Text) OrElse
           String.IsNullOrWhiteSpace(txtcity.Text) OrElse
           cbostate.SelectedValue Is Nothing OrElse
           String.IsNullOrWhiteSpace(txtzipcode.Text) OrElse
           String.IsNullOrWhiteSpace(txtphonenumber.Text) OrElse
           String.IsNullOrWhiteSpace(txtemail.Text) OrElse
           String.IsNullOrWhiteSpace(txtloginID.Text) OrElse
           String.IsNullOrWhiteSpace(txtpassword.Text) Then
            MessageBox.Show("All fields are required. Please fill in every box.", "Validation Error")
            Exit Sub
        End If

        Dim strFirstName As String
        Dim strLastName As String
        Dim strPhoneNumber As String
        Dim strEmail As String
        Dim strAddress As String
        Dim strCity As String
        Dim strZip As Integer
        Dim strloginID As String
        Dim strpassword As String
        Dim intStateID As Integer
        Dim intNextPrimaryKey As Integer

        strFirstName = txtfirstname.Text
        strLastName = txtlastname.Text
        strPhoneNumber = txtphonenumber.Text
        strEmail = txtemail.Text
        strAddress = txtaddress.Text
        strCity = txtcity.Text
        strZip = txtzipcode.Text
        strloginID = txtloginID.Text
        strpassword = txtpassword.Text
        intStateID = cbostate.SelectedValue


        Dim strKeyQuery As String = "SELECT MAX(intPassengerID) + 1 FROM TPassengers"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using
        '' this query get the primary key
        Dim strInsertQuery As String =
                $"INSERT INTO TPassengers VALUES 
                ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', '{strAddress}',
                '{strCity}', '{intStateID}',
                '{strZip}', '{strPhoneNumber}', '{strEmail}', '{strloginID}','{strpassword}')"
        Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            End Using
        '' this query does the insert
    End Sub
End Class