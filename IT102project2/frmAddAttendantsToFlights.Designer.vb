<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddAttendantsToFlights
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
        Me.btnsubmit = New System.Windows.Forms.Button()
        Me.cboflights = New System.Windows.Forms.ComboBox()
        Me.cboattendants = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'btnsubmit
        '
        Me.btnsubmit.Location = New System.Drawing.Point(365, 283)
        Me.btnsubmit.Name = "btnsubmit"
        Me.btnsubmit.Size = New System.Drawing.Size(75, 23)
        Me.btnsubmit.TabIndex = 19
        Me.btnsubmit.Text = "Submit"
        Me.btnsubmit.UseVisualStyleBackColor = True
        '
        'cboflights
        '
        Me.cboflights.FormattingEnabled = True
        Me.cboflights.Location = New System.Drawing.Point(476, 145)
        Me.cboflights.Name = "cboflights"
        Me.cboflights.Size = New System.Drawing.Size(121, 24)
        Me.cboflights.TabIndex = 18
        '
        'cboattendants
        '
        Me.cboattendants.FormattingEnabled = True
        Me.cboattendants.Location = New System.Drawing.Point(203, 145)
        Me.cboattendants.Name = "cboattendants"
        Me.cboattendants.Size = New System.Drawing.Size(121, 24)
        Me.cboattendants.TabIndex = 17
        '
        'frmAddAttendantsToFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnsubmit)
        Me.Controls.Add(Me.cboflights)
        Me.Controls.Add(Me.cboattendants)
        Me.Name = "frmAddAttendantsToFlights"
        Me.Text = "frmAddAttendantsToFlights"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnsubmit As Button
    Friend WithEvents cboflights As ComboBox
    Friend WithEvents cboattendants As ComboBox
End Class
