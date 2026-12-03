<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddPilotToFlights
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
        Me.cbopilots = New System.Windows.Forms.ComboBox()
        Me.cboflights = New System.Windows.Forms.ComboBox()
        Me.btnsubmit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'cbopilots
        '
        Me.cbopilots.FormattingEnabled = True
        Me.cbopilots.Location = New System.Drawing.Point(187, 192)
        Me.cbopilots.Name = "cbopilots"
        Me.cbopilots.Size = New System.Drawing.Size(121, 24)
        Me.cbopilots.TabIndex = 0
        '
        'cboflights
        '
        Me.cboflights.FormattingEnabled = True
        Me.cboflights.Location = New System.Drawing.Point(460, 192)
        Me.cboflights.Name = "cboflights"
        Me.cboflights.Size = New System.Drawing.Size(121, 24)
        Me.cboflights.TabIndex = 1
        '
        'btnsubmit
        '
        Me.btnsubmit.Location = New System.Drawing.Point(349, 330)
        Me.btnsubmit.Name = "btnsubmit"
        Me.btnsubmit.Size = New System.Drawing.Size(75, 23)
        Me.btnsubmit.TabIndex = 16
        Me.btnsubmit.Text = "Submit"
        Me.btnsubmit.UseVisualStyleBackColor = True
        '
        'frmAddPilotToFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnsubmit)
        Me.Controls.Add(Me.cboflights)
        Me.Controls.Add(Me.cbopilots)
        Me.Name = "frmAddPilotToFlights"
        Me.Text = "frmAddPilotToFlights"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cbopilots As ComboBox
    Friend WithEvents cboflights As ComboBox
    Friend WithEvents btnsubmit As Button
End Class
