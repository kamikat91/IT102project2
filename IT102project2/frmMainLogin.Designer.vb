<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btncustomerlogin = New System.Windows.Forms.Button()
        Me.btnemployeelogin = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btncustomerlogin
        '
        Me.btncustomerlogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btncustomerlogin.Location = New System.Drawing.Point(239, 23)
        Me.btncustomerlogin.Name = "btncustomerlogin"
        Me.btncustomerlogin.Size = New System.Drawing.Size(310, 138)
        Me.btncustomerlogin.TabIndex = 1
        Me.btncustomerlogin.Text = "Customer Login"
        Me.btncustomerlogin.UseVisualStyleBackColor = True
        '
        'btnemployeelogin
        '
        Me.btnemployeelogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnemployeelogin.Location = New System.Drawing.Point(239, 212)
        Me.btnemployeelogin.Name = "btnemployeelogin"
        Me.btnemployeelogin.Size = New System.Drawing.Size(310, 138)
        Me.btnemployeelogin.TabIndex = 2
        Me.btnemployeelogin.Text = "Employee Login"
        Me.btnemployeelogin.UseVisualStyleBackColor = True
        '
        'frmMainLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnemployeelogin)
        Me.Controls.Add(Me.btncustomerlogin)
        Me.Name = "frmMainLogin"
        Me.Text = "frmMainLogin"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btncustomerlogin As Button
    Friend WithEvents btnemployeelogin As Button
End Class
