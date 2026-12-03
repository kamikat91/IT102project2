Imports System.Data.SQLite

Public Class frmAddAttendantsToFlights
    Private Sub frmAddAttendantsToFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()

            '' get primary key, first name, and last name from tattendants
            Dim strAttendantQuery As String = "SELECT intAttendantID, strFirstName || ' ' || strLastName AS strFullName FROM TAttendants"

            Using command As New SQLiteCommand(strAttendantQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboattendants.DataSource = dataTable
                cboattendants.DisplayMember = "strFullName"
                cboattendants.ValueMember = "intAttendantID"
            End Using


            Dim strFlightsQuery As String = "SELECT intFlightID, TFlights.strFlightNumber " &
                                            "FROM TFlights " &
                                            "ORDER BY TFlights.strFlightNumber"

            Using command As New SQLiteCommand(strFlightsQuery, conn)
                Dim flightadapter As New SQLiteDataAdapter(command)
                Dim flightdataTable As New DataTable()
                flightadapter.Fill(flightdataTable)

                cboflights.DataSource = flightdataTable
                cboflights.DisplayMember = "strFlightNumber"
                cboflights.ValueMember = "intFlightID"
            End Using
        End Using
    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        Dim cboattendantchosen As String
        Dim cboflightchosen As String

        cboattendantchosen = cboattendants.SelectedValue
        cboflightchosen = cboflights.SelectedValue

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strInsertQuery As String = "INSERT INTO TAttendantFlights (intAttendantID, intFlightID) " &
                                 "VALUES (@intAttendantID, @intFlightID)"

            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.Parameters.AddWithValue("@intAttendantID", cboattendantchosen)
                command.Parameters.AddWithValue("@intFlightID", cboflightchosen)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class