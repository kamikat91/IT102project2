Public Class frmMainLogin
    Private Sub btncustomerlogin_Click(sender As Object, e As EventArgs) Handles btncustomerlogin.Click
        Dim frmaddcustomerlogindisplay As New frmCustomerLogin
        frmaddcustomerlogindisplay.ShowDialog()
    End Sub

    Private Sub frmMainLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OpenDatabaseConnection()
    End Sub

    Private Sub frmMainLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        CloseDatabaseConnection()
    End Sub

    Private Sub btnemployeelogin_Click(sender As Object, e As EventArgs) Handles btnemployeelogin.Click
        Dim frmaddemployeelogindisplay As New frmEmployeeLogin
        frmaddemployeelogindisplay.ShowDialog()
    End Sub
End Class