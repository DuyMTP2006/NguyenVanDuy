<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DanhSach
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.ButtonTROVE = New System.Windows.Forms.Button()
        Me.ButtonXOANHANVIEN = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(0, 12)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.Size = New System.Drawing.Size(800, 365)
        Me.DataGridView1.TabIndex = 0
        '
        'ButtonTROVE
        '
        Me.ButtonTROVE.BackColor = System.Drawing.SystemColors.HighlightText
        Me.ButtonTROVE.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.ButtonTROVE.Location = New System.Drawing.Point(150, 396)
        Me.ButtonTROVE.Name = "ButtonTROVE"
        Me.ButtonTROVE.Size = New System.Drawing.Size(182, 42)
        Me.ButtonTROVE.TabIndex = 1
        Me.ButtonTROVE.Text = "TRỞ VỀ"
        Me.ButtonTROVE.UseVisualStyleBackColor = False
        '
        'ButtonXOANHANVIEN
        '
        Me.ButtonXOANHANVIEN.BackColor = System.Drawing.SystemColors.HighlightText
        Me.ButtonXOANHANVIEN.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.ButtonXOANHANVIEN.Location = New System.Drawing.Point(455, 396)
        Me.ButtonXOANHANVIEN.Name = "ButtonXOANHANVIEN"
        Me.ButtonXOANHANVIEN.Size = New System.Drawing.Size(186, 42)
        Me.ButtonXOANHANVIEN.TabIndex = 2
        Me.ButtonXOANHANVIEN.Text = "XÓA NHÂN VIÊN "
        Me.ButtonXOANHANVIEN.UseVisualStyleBackColor = False
        '
        'DanhSach
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ButtonXOANHANVIEN)
        Me.Controls.Add(Me.ButtonTROVE)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "DanhSach"
        Me.Text = "FORM_DANHSACHNHANVIEN"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ButtonTROVE As Button
    Friend WithEvents ButtonXOANHANVIEN As Button
End Class
