<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.ButtonDANGNHAP = New System.Windows.Forms.Button()
        Me.ButtonDANGKY = New System.Windows.Forms.Button()
        Me.LabDANGNHAP = New System.Windows.Forms.Label()
        Me.LabUSERNAME = New System.Windows.Forms.Label()
        Me.LabMATKHAU = New System.Windows.Forms.Label()
        Me.TextUSERNAME = New System.Windows.Forms.TextBox()
        Me.TextMATKHAU = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'ButtonDANGNHAP
        '
        Me.ButtonDANGNHAP.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.ButtonDANGNHAP.Location = New System.Drawing.Point(340, 286)
        Me.ButtonDANGNHAP.Name = "ButtonDANGNHAP"
        Me.ButtonDANGNHAP.Size = New System.Drawing.Size(172, 49)
        Me.ButtonDANGNHAP.TabIndex = 0
        Me.ButtonDANGNHAP.Text = "ĐĂNG NHẬP"
        Me.ButtonDANGNHAP.UseVisualStyleBackColor = True
        '
        'ButtonDANGKY
        '
        Me.ButtonDANGKY.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.ButtonDANGKY.Location = New System.Drawing.Point(340, 360)
        Me.ButtonDANGKY.Name = "ButtonDANGKY"
        Me.ButtonDANGKY.Size = New System.Drawing.Size(172, 52)
        Me.ButtonDANGKY.TabIndex = 1
        Me.ButtonDANGKY.Text = "ĐĂNG KÝ "
        Me.ButtonDANGKY.UseVisualStyleBackColor = True
        '
        'LabDANGNHAP
        '
        Me.LabDANGNHAP.AutoSize = True
        Me.LabDANGNHAP.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.LabDANGNHAP.Location = New System.Drawing.Point(318, 71)
        Me.LabDANGNHAP.Name = "LabDANGNHAP"
        Me.LabDANGNHAP.Size = New System.Drawing.Size(171, 29)
        Me.LabDANGNHAP.TabIndex = 2
        Me.LabDANGNHAP.Text = "ĐĂNG NHẬP"
        '
        'LabUSERNAME
        '
        Me.LabUSERNAME.AutoSize = True
        Me.LabUSERNAME.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.LabUSERNAME.Location = New System.Drawing.Point(64, 143)
        Me.LabUSERNAME.Name = "LabUSERNAME"
        Me.LabUSERNAME.Size = New System.Drawing.Size(144, 25)
        Me.LabUSERNAME.TabIndex = 3
        Me.LabUSERNAME.Text = "USER NAME "
        '
        'LabMATKHAU
        '
        Me.LabMATKHAU.AutoSize = True
        Me.LabMATKHAU.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.LabMATKHAU.Location = New System.Drawing.Point(64, 225)
        Me.LabMATKHAU.Name = "LabMATKHAU"
        Me.LabMATKHAU.Size = New System.Drawing.Size(131, 25)
        Me.LabMATKHAU.TabIndex = 4
        Me.LabMATKHAU.Text = "MẬT KHẨU "
        '
        'TextUSERNAME
        '
        Me.TextUSERNAME.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.TextUSERNAME.Location = New System.Drawing.Point(273, 143)
        Me.TextUSERNAME.Name = "TextUSERNAME"
        Me.TextUSERNAME.Size = New System.Drawing.Size(385, 30)
        Me.TextUSERNAME.TabIndex = 5
        '
        'TextMATKHAU
        '
        Me.TextMATKHAU.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.TextMATKHAU.Location = New System.Drawing.Point(273, 227)
        Me.TextMATKHAU.Name = "TextMATKHAU"
        Me.TextMATKHAU.Size = New System.Drawing.Size(385, 30)
        Me.TextMATKHAU.TabIndex = 6
        Me.TextMATKHAU.UseSystemPasswordChar = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TextMATKHAU)
        Me.Controls.Add(Me.TextUSERNAME)
        Me.Controls.Add(Me.LabMATKHAU)
        Me.Controls.Add(Me.LabUSERNAME)
        Me.Controls.Add(Me.LabDANGNHAP)
        Me.Controls.Add(Me.ButtonDANGKY)
        Me.Controls.Add(Me.ButtonDANGNHAP)
        Me.Name = "Form1"
        Me.Text = "FORM_DANGNHAP"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonDANGNHAP As Button
    Friend WithEvents ButtonDANGKY As Button
    Friend WithEvents LabDANGNHAP As Label
    Friend WithEvents LabUSERNAME As Label
    Friend WithEvents LabMATKHAU As Label
    Friend WithEvents TextUSERNAME As TextBox
    Friend WithEvents TextMATKHAU As TextBox
End Class
