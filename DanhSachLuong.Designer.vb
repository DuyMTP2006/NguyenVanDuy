<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DanhSachLuong
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.ButtonTROVE = New System.Windows.Forms.Button()
        Me.ButtonCHINHSUA = New System.Windows.Forms.Button()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView2
        '
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView2.Location = New System.Drawing.Point(1, 12)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.RowTemplate.Height = 24
        Me.DataGridView2.Size = New System.Drawing.Size(798, 354)
        Me.DataGridView2.TabIndex = 0
        '
        'ButtonTROVE
        '
        Me.ButtonTROVE.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.ButtonTROVE.Location = New System.Drawing.Point(164, 382)
        Me.ButtonTROVE.Name = "ButtonTROVE"
        Me.ButtonTROVE.Size = New System.Drawing.Size(170, 56)
        Me.ButtonTROVE.TabIndex = 1
        Me.ButtonTROVE.Text = "TRỞ VỀ"
        Me.ButtonTROVE.UseVisualStyleBackColor = True
        '
        'ButtonCHINHSUA
        '
        Me.ButtonCHINHSUA.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.ButtonCHINHSUA.Location = New System.Drawing.Point(464, 382)
        Me.ButtonCHINHSUA.Name = "ButtonCHINHSUA"
        Me.ButtonCHINHSUA.Size = New System.Drawing.Size(168, 56)
        Me.ButtonCHINHSUA.TabIndex = 2
        Me.ButtonCHINHSUA.Text = "CHỈNH SỬA "
        Me.ButtonCHINHSUA.UseVisualStyleBackColor = True
        '
        'DanhSachLuong
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ButtonCHINHSUA)
        Me.Controls.Add(Me.ButtonTROVE)
        Me.Controls.Add(Me.DataGridView2)
        Me.Name = "DanhSachLuong"
        Me.Text = "DanhSachLuong"
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents ButtonTROVE As Button
    Friend WithEvents ButtonCHINHSUA As Button
End Class
