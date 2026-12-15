Imports System.Data.SQLite

Public Class frmAddFlights
    Private Sub frmAddFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strQuery As String = "SELECT TPlanes.intPlaneID, strPlaneType " &
                                 "FROM TPlanes " &
                                 "JOIN TPlaneTypes ON TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID"
        Using command As New SQLiteCommand(strQuery, conn)
            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()
            adapter.Fill(dataTable)

            cboplanetypes.DataSource = dataTable
            cboplanetypes.DisplayMember = "strPlaneType"
            cboplanetypes.ValueMember = "intPlaneID"
        End Using

        Dim strFromAirportQuery As String = "SELECT intAirportID, strAirportCode || ' - ' || strAirportCity AS AirportDisplay FROM TAirports"
        Using command As New SQLiteCommand(strFromAirportQuery, conn)
            Dim adapter As New SQLiteDataAdapter(command)
            Dim dtFromAirports As New DataTable()
            adapter.Fill(dtFromAirports)

            cbostartingairport.DataSource = dtFromAirports
            cbostartingairport.DisplayMember = "AirportDisplay"
            cbostartingairport.ValueMember = "intAirportID"
        End Using

        Dim strToAirportQuery As String = "SELECT intAirportID, strAirportCode || ' - ' || strAirportCity AS AirportDisplay FROM TAirports"
        Using command As New SQLiteCommand(strToAirportQuery, conn)
            Dim adapter As New SQLiteDataAdapter(command)
            Dim dtToAirports As New DataTable()
            adapter.Fill(dtToAirports)

            cbolandingairport.DataSource = dtToAirports
            cbolandingairport.DisplayMember = "AirportDisplay"
            cbolandingairport.ValueMember = "intAirportID"
        End Using
    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click
        Dim strFlightNumber As String = txtflightnumber.Text
        Dim strFlightDate As String = txtflightdate.Text
        Dim strDepartureTime As String = txttimeofdeparture.Text
        Dim strArrivalTime As String = txttimeoflanding.Text
        Dim intFromAirportID As Integer = Convert.ToInt32(cbostartingairport.SelectedValue)
        Dim intToAirportID As Integer = Convert.ToInt32(cbolandingairport.SelectedValue)
        Dim intMilesFlown As Integer = Convert.ToInt32(txtmileflown.Text)
        Dim intPlaneID As Integer = Convert.ToInt32(cboplanetypes.SelectedValue)
        Dim intNextPrimaryKey As Integer

        Dim strKeyQuery As String = "SELECT MAX(intFlightID) + 1 FROM TFlights"
        Using command As New SQLiteCommand(strKeyQuery, conn)
            Using reader As SQLiteDataReader = command.ExecuteReader()
                reader.Read()
                intNextPrimaryKey = reader.GetInt32(0)
            End Using
        End Using

        Dim strInsertStaffQuery As String =
            $"INSERT INTO TFlights VALUES 
                ({intNextPrimaryKey}, '{strFlightNumber}','{strFlightDate}','{strDepartureTime}', '{strArrivalTime}', '{intFromAirportID}', '{intToAirportID}',
                '{intMilesFlown}', {intPlaneID})"
        Using command As New SQLiteCommand(strInsertStaffQuery, conn)
            command.ExecuteNonQuery()
        End Using

    End Sub
End Class