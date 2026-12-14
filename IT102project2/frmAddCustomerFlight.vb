Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO

Public Class frmAddCustomerFlight
    Dim intPassengerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub
    Private Sub frmAddCustomerFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim strquery As String = "SELECT intFlightID, strFlightNumber FROM TFlights"

            Using command As New SQLiteCommand(strquery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboflights.DataSource = dataTable
                cboflights.DisplayMember = "strFlightNumber"
                cboflights.ValueMember = "intFlightID"
            End Using

    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        Dim cboflightchosen As String
        Dim strseatchosen As String

        cboflightchosen = cboflights.SelectedValue
        strseatchosen = txtinput.Text

        If txtinput.Text = "" Then
            MessageBox.Show("Please enter a seat number.")
            Return
        End If

        Dim strInsertQuery As String = "INSERT INTO TFlightPassengers (intFlightID, intPassengerID, strSeat) " &
                                 "VALUES (@intFlightID, @intPassengerID, @strSeat)"

            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.Parameters.AddWithValue("@intFlightID", cboflightchosen)
                command.Parameters.AddWithValue("@intPassengerID", intPassengerID)
                command.Parameters.AddWithValue("@strSeat", strseatchosen)
                command.ExecuteNonQuery()
            End Using

    End Sub

    Private Sub radreservedseat_CheckedChanged(sender As Object, e As EventArgs) Handles radreservedseat.CheckedChanged
        If cboflights.SelectedValue Is Nothing Then
            MessageBox.Show("Please select a flight from the dropdown.")
            Exit Sub
        Else
            radreservedseat.Enabled = True
        End If

    End Sub
End Class