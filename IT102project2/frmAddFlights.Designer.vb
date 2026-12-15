<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddFlights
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
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtflightnumber = New System.Windows.Forms.TextBox()
        Me.txtflightdate = New System.Windows.Forms.TextBox()
        Me.txttimeofdeparture = New System.Windows.Forms.TextBox()
        Me.txttimeoflanding = New System.Windows.Forms.TextBox()
        Me.cboplanetypes = New System.Windows.Forms.ComboBox()
        Me.btnsubmit = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtmileflown = New System.Windows.Forms.TextBox()
        Me.cbostartingairport = New System.Windows.Forms.ComboBox()
        Me.cbolandingairport = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(293, 305)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(45, 16)
        Me.Label7.TabIndex = 71
        Me.Label7.Text = "Plane:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(281, 230)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(100, 16)
        Me.Label6.TabIndex = 70
        Me.Label6.Text = "Landing Airport:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(280, 193)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 16)
        Me.Label5.TabIndex = 69
        Me.Label5.Text = "Starting Airport:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(280, 155)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 16)
        Me.Label4.TabIndex = 68
        Me.Label4.Text = "Time of Landing:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(275, 117)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(118, 16)
        Me.Label3.TabIndex = 67
        Me.Label3.Text = "Time of Departure:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(303, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 16)
        Me.Label2.TabIndex = 66
        Me.Label2.Text = "Flight Date:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(303, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 16)
        Me.Label1.TabIndex = 65
        Me.Label1.Text = "Flight Number:"
        '
        'txtflightnumber
        '
        Me.txtflightnumber.Location = New System.Drawing.Point(413, 34)
        Me.txtflightnumber.Name = "txtflightnumber"
        Me.txtflightnumber.Size = New System.Drawing.Size(100, 22)
        Me.txtflightnumber.TabIndex = 64
        '
        'txtflightdate
        '
        Me.txtflightdate.Location = New System.Drawing.Point(413, 72)
        Me.txtflightdate.Name = "txtflightdate"
        Me.txtflightdate.Size = New System.Drawing.Size(100, 22)
        Me.txtflightdate.TabIndex = 63
        '
        'txttimeofdeparture
        '
        Me.txttimeofdeparture.Location = New System.Drawing.Point(413, 111)
        Me.txttimeofdeparture.Name = "txttimeofdeparture"
        Me.txttimeofdeparture.Size = New System.Drawing.Size(100, 22)
        Me.txttimeofdeparture.TabIndex = 62
        '
        'txttimeoflanding
        '
        Me.txttimeoflanding.Location = New System.Drawing.Point(413, 149)
        Me.txttimeoflanding.Name = "txttimeoflanding"
        Me.txttimeoflanding.Size = New System.Drawing.Size(100, 22)
        Me.txttimeoflanding.TabIndex = 61
        '
        'cboplanetypes
        '
        Me.cboplanetypes.FormattingEnabled = True
        Me.cboplanetypes.Location = New System.Drawing.Point(403, 302)
        Me.cboplanetypes.Name = "cboplanetypes"
        Me.cboplanetypes.Size = New System.Drawing.Size(121, 24)
        Me.cboplanetypes.TabIndex = 59
        '
        'btnsubmit
        '
        Me.btnsubmit.Location = New System.Drawing.Point(373, 393)
        Me.btnsubmit.Name = "btnsubmit"
        Me.btnsubmit.Size = New System.Drawing.Size(75, 23)
        Me.btnsubmit.TabIndex = 57
        Me.btnsubmit.Text = "Submit"
        Me.btnsubmit.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(281, 270)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 16)
        Me.Label8.TabIndex = 73
        Me.Label8.Text = "Miles Flown:"
        '
        'txtmileflown
        '
        Me.txtmileflown.Location = New System.Drawing.Point(413, 264)
        Me.txtmileflown.Name = "txtmileflown"
        Me.txtmileflown.Size = New System.Drawing.Size(100, 22)
        Me.txtmileflown.TabIndex = 72
        '
        'cbostartingairport
        '
        Me.cbostartingairport.FormattingEnabled = True
        Me.cbostartingairport.Location = New System.Drawing.Point(403, 185)
        Me.cbostartingairport.Name = "cbostartingairport"
        Me.cbostartingairport.Size = New System.Drawing.Size(121, 24)
        Me.cbostartingairport.TabIndex = 74
        '
        'cbolandingairport
        '
        Me.cbolandingairport.FormattingEnabled = True
        Me.cbolandingairport.Location = New System.Drawing.Point(403, 227)
        Me.cbolandingairport.Name = "cbolandingairport"
        Me.cbolandingairport.Size = New System.Drawing.Size(121, 24)
        Me.cbolandingairport.TabIndex = 75
        '
        'frmAddFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cbolandingairport)
        Me.Controls.Add(Me.cbostartingairport)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtmileflown)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtflightnumber)
        Me.Controls.Add(Me.txtflightdate)
        Me.Controls.Add(Me.txttimeofdeparture)
        Me.Controls.Add(Me.txttimeoflanding)
        Me.Controls.Add(Me.cboplanetypes)
        Me.Controls.Add(Me.btnsubmit)
        Me.Name = "frmAddFlights"
        Me.Text = "frmAddFlights"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtflightnumber As TextBox
    Friend WithEvents txtflightdate As TextBox
    Friend WithEvents txttimeofdeparture As TextBox
    Friend WithEvents txttimeoflanding As TextBox
    Friend WithEvents cboplanetypes As ComboBox
    Friend WithEvents btnsubmit As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents txtmileflown As TextBox
    Friend WithEvents cbostartingairport As ComboBox
    Friend WithEvents cbolandingairport As ComboBox
End Class
