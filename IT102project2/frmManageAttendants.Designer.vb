<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageAttendants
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
        Me.btnaddattendantstoflights = New System.Windows.Forms.Button()
        Me.btnaddattendant = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnaddattendantstoflights
        '
        Me.btnaddattendantstoflights.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnaddattendantstoflights.Location = New System.Drawing.Point(473, 190)
        Me.btnaddattendantstoflights.Name = "btnaddattendantstoflights"
        Me.btnaddattendantstoflights.Size = New System.Drawing.Size(149, 86)
        Me.btnaddattendantstoflights.TabIndex = 59
        Me.btnaddattendantstoflights.Text = "Add Attendants to Flights"
        Me.btnaddattendantstoflights.UseVisualStyleBackColor = True
        '
        'btnaddattendant
        '
        Me.btnaddattendant.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnaddattendant.Location = New System.Drawing.Point(178, 190)
        Me.btnaddattendant.Name = "btnaddattendant"
        Me.btnaddattendant.Size = New System.Drawing.Size(149, 71)
        Me.btnaddattendant.TabIndex = 58
        Me.btnaddattendant.Text = "Add Attendant"
        Me.btnaddattendant.UseVisualStyleBackColor = True
        '
        'frmManageAttendants
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnaddattendantstoflights)
        Me.Controls.Add(Me.btnaddattendant)
        Me.Name = "frmManageAttendants"
        Me.Text = "frmManageAttendants"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnaddattendantstoflights As Button
    Friend WithEvents btnaddattendant As Button
End Class
