Imports System.Data.SQLite

Public Class frmAddPilotToFlights
    Private Sub frmAddPilotToFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()

            '' get primary key, first name, and last name from tpilots
            Dim strPilotQuery As String = "SELECT intPilotID, strFirstName || ' ' || strLastName AS strFullName FROM TPilots"

            Using command As New SQLiteCommand(strPilotQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cbopilots.DataSource = dataTable
                cbopilots.DisplayMember = "strFullName"
                cbopilots.ValueMember = "intPilotID"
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
        Dim cbopilotchosen As String
        Dim cboflightchosen As String

        cbopilotchosen = cbopilots.SelectedValue
        cboflightchosen = cboflights.SelectedValue

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strInsertQuery As String = "INSERT INTO TPilotFlights (intPilotID, intFlightID) " &
                                 "VALUES (@intPilotID, @intFlightID)"

            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.Parameters.AddWithValue("@intPilotID", cbopilotchosen)
                command.Parameters.AddWithValue("@intFlightID", cboflightchosen)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class