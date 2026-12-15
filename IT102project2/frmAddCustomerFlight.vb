Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO

Public Class frmAddCustomerFlight
    Dim dblfinalcost As Double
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


        Dim intFlightID As Integer = cboflights.SelectedValue


        cboflightchosen = cboflights.SelectedValue
        strseatchosen = txtinput.Text

        updatePriceEstimate(intFlightID)

        If txtinput.Text = "" Then
            MessageBox.Show("Please enter a seat number.")
            Return
        End If

        Dim strInsertQuery As String = "INSERT INTO TFlightPassengers (intFlightID, intPassengerID, strSeat, dblFlightCost) " &
                                 "VALUES (@intFlightID, @intPassengerID, @strSeat, @dblFlightCost)"

        Using command As New SQLiteCommand(strInsertQuery, conn)
            command.Parameters.AddWithValue("@intFlightID", cboflightchosen)
            command.Parameters.AddWithValue("@intPassengerID", intPassengerID)
            command.Parameters.AddWithValue("@strSeat", strseatchosen)
            command.Parameters.AddWithValue("@dblFlightCost", dblfinalcost)
            command.ExecuteNonQuery()
        End Using

    End Sub

    Private Sub cboflights_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboflights.SelectedIndexChanged
        radreservedseat.Enabled = True
        raddesignatedseatatcheckin.Enabled = True
    End Sub

    Private Function IsFlightOver750Miles(ByVal intFlightID As Integer) As Boolean
        Dim strQuery As String = "SELECT intMilesFlown FROM TFlights WHERE intFlightID = @intFlightID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intFlightID", intFlightID)
            Dim intMiles As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return intMiles > 750
        End Using
    End Function

    Private Function IsFlightOver8passengers(ByVal intFlightID As Integer) As Boolean
        Dim strQuery As String = "SELECT COUNT(*) FROM TFlightPassengers WHERE intFlightID = @intFlightID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intFlightID", intFlightID)
            Dim intPassengerCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Console.WriteLine(intPassengerCount)
            Return intPassengerCount > 8
        End Using
    End Function

    Private Function IsFlightunder4passengers(ByVal intFlightID As Integer) As Boolean
        Dim strQuery As String = "SELECT COUNT(*) FROM TFlightPassengers WHERE intFlightID = @intFlightID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intFlightID", intFlightID)
            Dim intPassengerCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return intPassengerCount < 4
        End Using
    End Function

    Private Function IsPlaneAirbusA350(ByVal intFlightID As Integer) As Boolean
        Dim strQuery As String = "SELECT TPlaneTypes.strPlaneType " &
                             "FROM TFlights " &
                             "JOIN TPlanes ON TFlights.intPlaneID = TPlanes.intPlaneID " &
                             "JOIN TPlaneTypes ON TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID " &
                             "WHERE TFlights.intFlightID = @intFlightID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intFlightID", intFlightID)
            Dim strPlaneType As String = Convert.ToString(cmd.ExecuteScalar())
            Return strPlaneType = "Airbus A350"
        End Using
    End Function

    Private Function IsPlaneBoeing747(ByVal intFlightID As Integer) As Boolean
        Dim strQuery As String = "SELECT TPlaneTypes.strPlaneType " &
                             "FROM TFlights " &
                             "JOIN TPlanes ON TFlights.intPlaneID = TPlanes.intPlaneID " &
                             "JOIN TPlaneTypes ON TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID " &
                             "WHERE TFlights.intFlightID = @intFlightID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intFlightID", intFlightID)
            Dim strPlaneType As String = Convert.ToString(cmd.ExecuteScalar())
            Return strPlaneType = "Boeing 747-8"
        End Using
    End Function

    Private Function IsLandinginMIA(ByVal intFlightID As Integer) As Boolean
        Dim strQuery As String = "SELECT TAirports.strAirportCode " &
                             "FROM TFlights " &
                             "JOIN TAirports ON TFlights.intToAirportID = TAirports.intAirportID " &
                             "WHERE TFlights.intFlightID = @intFlightID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intFlightID", intFlightID)
            Dim strAirportCode As String = Convert.ToString(cmd.ExecuteScalar())
            Return strAirportCode = "MIA"
        End Using
    End Function

    Private Function Is65orolder(ByVal intFlightID As Integer) As Boolean
        Return radolder.Checked
    End Function

    Private Function Is5oryounger(ByVal intFlightID As Integer) As Boolean
        Return radyounger.Checked
    End Function

    Private Function hasatleast10flights(ByVal intPassengerID As Integer) As Boolean
        Dim strQuery As String = "SELECT COUNT(*) FROM TFlightPassengers WHERE intPassengerID = @intPassengerID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intPassengerID", intPassengerID)
            Dim intFlightCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return intFlightCount >= 10
        End Using
    End Function

    Private Function hasatleast5flights(ByVal intPassengerID As Integer) As Boolean
        Dim strQuery As String = "SELECT COUNT(*) FROM TFlightPassengers WHERE intPassengerID = @intPassengerID"
        Using cmd As New SQLiteCommand(strQuery, conn)
            cmd.Parameters.AddWithValue("@intPassengerID", intPassengerID)
            Dim intFlightCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return intFlightCount >= 5
        End Using
    End Function

    Private Sub btnupdatepriceestimate_Click(sender As Object, e As EventArgs) Handles btnupdatepriceestimate.Click
        Dim intFlightID As Integer = cboflights.SelectedValue
        updatePriceEstimate(intFlightID)
    End Sub

    Private Function updatePriceEstimate(ByVal intFlightID As Integer) As Boolean
        Dim dblcostreservedseat As Double = 375
        Dim dblcostdesignatedseat As Double = 250

        If IsFlightOver750Miles(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat + 50
        End If
        If IsFlightOver750Miles(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat + 50
        End If
        If IsFlightOver8passengers(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat + 100
        End If
        If IsFlightOver8passengers(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat + 100
        End If
        If IsFlightunder4passengers(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat - 50
        End If
        If IsFlightunder4passengers(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat - 50
        End If
        If IsPlaneAirbusA350(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat + 35
        End If
        If IsPlaneAirbusA350(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat + 35
        End If
        If IsPlaneBoeing747(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat - 25
        End If
        If IsPlaneBoeing747(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat - 25
        End If
        If IsLandinginMIA(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat + 15
        End If
        If IsLandinginMIA(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat + 15
        End If
        If Is65orolder(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat * 0.8
        End If
        If Is65orolder(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat * 0.8
        End If
        If Is5oryounger(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat * 0.35
        End If
        If Is5oryounger(intFlightID) = True Then
            dblcostreservedseat = dblcostreservedseat * 0.35
        End If
        If hasatleast10flights(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat * 0.8
            dblcostreservedseat = dblcostreservedseat * 0.8
        ElseIf hasatleast5flights(intFlightID) = True Then
            dblcostdesignatedseat = dblcostdesignatedseat * 0.9
            dblcostreservedseat = dblcostreservedseat * 0.9
        End If

        lblcostdesignated.Text = dblcostdesignatedseat
        lblcostreserved.Text = dblcostreservedseat

        If radreservedseat.Checked = True Then
            dblfinalcost = dblcostreservedseat
        Else
            dblfinalcost = dblcostdesignatedseat
        End If

        lblcostdesignated.Text = dblcostdesignatedseat
        lblcostreserved.Text = dblcostreservedseat

        If radreservedseat.Checked = True Then
            dblfinalcost = dblcostreservedseat
        Else
            dblfinalcost = dblcostdesignatedseat
        End If
    End Function
End Class