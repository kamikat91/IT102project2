<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminMainMenuForm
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
        Me.btnmanagepilots = New System.Windows.Forms.Button()
        Me.btnmanageattendants = New System.Windows.Forms.Button()
        Me.btncreateflights = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnmanagepilots
        '
        Me.btnmanagepilots.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnmanagepilots.Location = New System.Drawing.Point(45, 185)
        Me.btnmanagepilots.Name = "btnmanagepilots"
        Me.btnmanagepilots.Size = New System.Drawing.Size(149, 71)
        Me.btnmanagepilots.TabIndex = 55
        Me.btnmanagepilots.Text = "Manage Pilots"
        Me.btnmanagepilots.UseVisualStyleBackColor = True
        '
        'btnmanageattendants
        '
        Me.btnmanageattendants.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnmanageattendants.Location = New System.Drawing.Point(325, 185)
        Me.btnmanageattendants.Name = "btnmanageattendants"
        Me.btnmanageattendants.Size = New System.Drawing.Size(149, 71)
        Me.btnmanageattendants.TabIndex = 56
        Me.btnmanageattendants.Text = "Manage Attendants"
        Me.btnmanageattendants.UseVisualStyleBackColor = True
        '
        'btncreateflights
        '
        Me.btncreateflights.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btncreateflights.Location = New System.Drawing.Point(586, 185)
        Me.btncreateflights.Name = "btncreateflights"
        Me.btncreateflights.Size = New System.Drawing.Size(149, 71)
        Me.btncreateflights.TabIndex = 57
        Me.btncreateflights.Text = "Create Flights"
        Me.btncreateflights.UseVisualStyleBackColor = True
        '
        'frmAdminMainMenuForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btncreateflights)
        Me.Controls.Add(Me.btnmanageattendants)
        Me.Controls.Add(Me.btnmanagepilots)
        Me.Name = "frmAdminMainMenuForm"
        Me.Text = "AdminMainMenuForm"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnmanagepilots As Button
    Friend WithEvents btnmanageattendants As Button
    Friend WithEvents btncreateflights As Button
End Class
