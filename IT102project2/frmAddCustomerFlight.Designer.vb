<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddCustomerFlight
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtinput = New System.Windows.Forms.TextBox()
        Me.cboflights = New System.Windows.Forms.ComboBox()
        Me.btnsubmit = New System.Windows.Forms.Button()
        Me.costforflight = New System.Windows.Forms.GroupBox()
        Me.lblcostdesignated = New System.Windows.Forms.Label()
        Me.lblcostreserved = New System.Windows.Forms.Label()
        Me.raddesignatedseatatcheckin = New System.Windows.Forms.RadioButton()
        Me.radreservedseat = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.radnormalage = New System.Windows.Forms.RadioButton()
        Me.radyounger = New System.Windows.Forms.RadioButton()
        Me.radolder = New System.Windows.Forms.RadioButton()
        Me.btnupdatepriceestimate = New System.Windows.Forms.Button()
        Me.costforflight.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(431, 216)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Seat:"
        '
        'txtinput
        '
        Me.txtinput.Location = New System.Drawing.Point(492, 213)
        Me.txtinput.Name = "txtinput"
        Me.txtinput.Size = New System.Drawing.Size(100, 22)
        Me.txtinput.TabIndex = 4
        '
        'cboflights
        '
        Me.cboflights.FormattingEnabled = True
        Me.cboflights.Location = New System.Drawing.Point(62, 208)
        Me.cboflights.Name = "cboflights"
        Me.cboflights.Size = New System.Drawing.Size(254, 24)
        Me.cboflights.TabIndex = 3
        '
        'btnsubmit
        '
        Me.btnsubmit.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnsubmit.Location = New System.Drawing.Point(320, 276)
        Me.btnsubmit.Name = "btnsubmit"
        Me.btnsubmit.Size = New System.Drawing.Size(149, 71)
        Me.btnsubmit.TabIndex = 55
        Me.btnsubmit.Text = "Submit"
        Me.btnsubmit.UseVisualStyleBackColor = True
        '
        'costforflight
        '
        Me.costforflight.Controls.Add(Me.lblcostdesignated)
        Me.costforflight.Controls.Add(Me.lblcostreserved)
        Me.costforflight.Controls.Add(Me.raddesignatedseatatcheckin)
        Me.costforflight.Controls.Add(Me.radreservedseat)
        Me.costforflight.Location = New System.Drawing.Point(62, 23)
        Me.costforflight.Name = "costforflight"
        Me.costforflight.Size = New System.Drawing.Size(362, 100)
        Me.costforflight.TabIndex = 56
        Me.costforflight.TabStop = False
        Me.costforflight.Text = "Cost for Flight"
        '
        'lblcostdesignated
        '
        Me.lblcostdesignated.AutoSize = True
        Me.lblcostdesignated.Location = New System.Drawing.Point(255, 62)
        Me.lblcostdesignated.Name = "lblcostdesignated"
        Me.lblcostdesignated.Size = New System.Drawing.Size(48, 16)
        Me.lblcostdesignated.TabIndex = 3
        Me.lblcostdesignated.Text = "Label2"
        '
        'lblcostreserved
        '
        Me.lblcostreserved.AutoSize = True
        Me.lblcostreserved.Location = New System.Drawing.Point(255, 26)
        Me.lblcostreserved.Name = "lblcostreserved"
        Me.lblcostreserved.Size = New System.Drawing.Size(48, 16)
        Me.lblcostreserved.TabIndex = 2
        Me.lblcostreserved.Text = "Label2"
        '
        'raddesignatedseatatcheckin
        '
        Me.raddesignatedseatatcheckin.AutoSize = True
        Me.raddesignatedseatatcheckin.Enabled = False
        Me.raddesignatedseatatcheckin.Location = New System.Drawing.Point(7, 58)
        Me.raddesignatedseatatcheckin.Name = "raddesignatedseatatcheckin"
        Me.raddesignatedseatatcheckin.Size = New System.Drawing.Size(197, 20)
        Me.raddesignatedseatatcheckin.TabIndex = 1
        Me.raddesignatedseatatcheckin.TabStop = True
        Me.raddesignatedseatatcheckin.Text = "Designated Seat at Check In"
        Me.raddesignatedseatatcheckin.UseVisualStyleBackColor = True
        '
        'radreservedseat
        '
        Me.radreservedseat.AutoSize = True
        Me.radreservedseat.Enabled = False
        Me.radreservedseat.Location = New System.Drawing.Point(7, 22)
        Me.radreservedseat.Name = "radreservedseat"
        Me.radreservedseat.Size = New System.Drawing.Size(119, 20)
        Me.radreservedseat.TabIndex = 0
        Me.radreservedseat.TabStop = True
        Me.radreservedseat.Text = "Reserved Seat"
        Me.radreservedseat.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.radnormalage)
        Me.GroupBox1.Controls.Add(Me.radyounger)
        Me.GroupBox1.Controls.Add(Me.radolder)
        Me.GroupBox1.Location = New System.Drawing.Point(536, 23)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 122)
        Me.GroupBox1.TabIndex = 57
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Age"
        '
        'radnormalage
        '
        Me.radnormalage.AutoSize = True
        Me.radnormalage.Location = New System.Drawing.Point(7, 96)
        Me.radnormalage.Name = "radnormalage"
        Me.radnormalage.Size = New System.Drawing.Size(138, 20)
        Me.radnormalage.TabIndex = 2
        Me.radnormalage.TabStop = True
        Me.radnormalage.Text = "None of the above"
        Me.radnormalage.UseVisualStyleBackColor = True
        '
        'radyounger
        '
        Me.radyounger.AutoSize = True
        Me.radyounger.Location = New System.Drawing.Point(7, 57)
        Me.radyounger.Name = "radyounger"
        Me.radyounger.Size = New System.Drawing.Size(139, 20)
        Me.radyounger.TabIndex = 1
        Me.radyounger.TabStop = True
        Me.radyounger.Text = "5 years or younger"
        Me.radyounger.UseVisualStyleBackColor = True
        '
        'radolder
        '
        Me.radolder.AutoSize = True
        Me.radolder.Location = New System.Drawing.Point(7, 21)
        Me.radolder.Name = "radolder"
        Me.radolder.Size = New System.Drawing.Size(134, 20)
        Me.radolder.TabIndex = 0
        Me.radolder.TabStop = True
        Me.radolder.Text = "65 Years Or Older"
        Me.radolder.UseVisualStyleBackColor = True
        '
        'btnupdatepriceestimate
        '
        Me.btnupdatepriceestimate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.btnupdatepriceestimate.Location = New System.Drawing.Point(69, 322)
        Me.btnupdatepriceestimate.Name = "btnupdatepriceestimate"
        Me.btnupdatepriceestimate.Size = New System.Drawing.Size(149, 71)
        Me.btnupdatepriceestimate.TabIndex = 58
        Me.btnupdatepriceestimate.Text = "Update Price Estimate"
        Me.btnupdatepriceestimate.UseVisualStyleBackColor = True
        '
        'frmAddCustomerFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnupdatepriceestimate)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.costforflight)
        Me.Controls.Add(Me.btnsubmit)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtinput)
        Me.Controls.Add(Me.cboflights)
        Me.Name = "frmAddCustomerFlight"
        Me.Text = "frmAddCustomerFlight"
        Me.costforflight.ResumeLayout(False)
        Me.costforflight.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtinput As TextBox
    Friend WithEvents cboflights As ComboBox
    Friend WithEvents btnsubmit As Button
    Friend WithEvents costforflight As GroupBox
    Friend WithEvents raddesignatedseatatcheckin As RadioButton
    Friend WithEvents radreservedseat As RadioButton
    Friend WithEvents lblcostdesignated As Label
    Friend WithEvents lblcostreserved As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents radyounger As RadioButton
    Friend WithEvents radolder As RadioButton
    Friend WithEvents radnormalage As RadioButton
    Friend WithEvents btnupdatepriceestimate As Button
End Class
