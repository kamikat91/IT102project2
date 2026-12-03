<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManagePilots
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
        Me.btnaddpilots = New System.Windows.Forms.Button()
        Me.btnaddpilottoflights = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnaddpilots
        '
        Me.btnaddpilots.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnaddpilots.Location = New System.Drawing.Point(170, 175)
        Me.btnaddpilots.Name = "btnaddpilots"
        Me.btnaddpilots.Size = New System.Drawing.Size(149, 71)
        Me.btnaddpilots.TabIndex = 56
        Me.btnaddpilots.Text = "Add Pilot"
        Me.btnaddpilots.UseVisualStyleBackColor = True
        '
        'btnaddpilottoflights
        '
        Me.btnaddpilottoflights.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnaddpilottoflights.Location = New System.Drawing.Point(465, 175)
        Me.btnaddpilottoflights.Name = "btnaddpilottoflights"
        Me.btnaddpilottoflights.Size = New System.Drawing.Size(149, 71)
        Me.btnaddpilottoflights.TabIndex = 57
        Me.btnaddpilottoflights.Text = "Add Pilot to Flights"
        Me.btnaddpilottoflights.UseVisualStyleBackColor = True
        '
        'frmManagePilots
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnaddpilottoflights)
        Me.Controls.Add(Me.btnaddpilots)
        Me.Name = "frmManagePilots"
        Me.Text = "frmManagePilots"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnaddpilots As Button
    Friend WithEvents btnaddpilottoflights As Button
End Class
