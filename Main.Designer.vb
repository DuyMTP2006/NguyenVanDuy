<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Menustrip1 = New System.Windows.Forms.ToolStrip()
        Me.CaiDat = New System.Windows.Forms.ToolStripSplitButton()
        Me.ToolstripDangXuat = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolstripThoat = New System.Windows.Forms.ToolStripMenuItem()
        Me.Quanlynhanvien = New System.Windows.Forms.ToolStripSplitButton()
        Me.toolstripTHEMNHANVIEN = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolstripDANHSACHNHANVIEN = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolstripSUATHONGTIN = New System.Windows.Forms.ToolStripMenuItem()
        Me.BảngLươngToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảngLýPhòngBanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Menustrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label1.Location = New System.Drawing.Point(250, 59)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(302, 36)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Quản Lý Nhân Viên "
        '
        'Menustrip1
        '
        Me.Menustrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.Menustrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CaiDat, Me.Quanlynhanvien})
        Me.Menustrip1.Location = New System.Drawing.Point(0, 0)
        Me.Menustrip1.Name = "Menustrip1"
        Me.Menustrip1.Size = New System.Drawing.Size(800, 27)
        Me.Menustrip1.TabIndex = 0
        Me.Menustrip1.Text = "Cài Đặt"
        '
        'CaiDat
        '
        Me.CaiDat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.CaiDat.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolstripDangXuat, Me.toolstripThoat})
        Me.CaiDat.Image = CType(resources.GetObject("CaiDat.Image"), System.Drawing.Image)
        Me.CaiDat.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CaiDat.Name = "CaiDat"
        Me.CaiDat.Size = New System.Drawing.Size(77, 24)
        Me.CaiDat.Text = "Cài Đặt"
        Me.CaiDat.ToolTipText = "Cài Đặt"
        '
        'ToolstripDangXuat
        '
        Me.ToolstripDangXuat.Name = "ToolstripDangXuat"
        Me.ToolstripDangXuat.Size = New System.Drawing.Size(162, 26)
        Me.ToolstripDangXuat.Text = "Đăng Xuất"
        '
        'toolstripThoat
        '
        Me.toolstripThoat.Name = "toolstripThoat"
        Me.toolstripThoat.Size = New System.Drawing.Size(162, 26)
        Me.toolstripThoat.Text = "Thoát"
        '
        'Quanlynhanvien
        '
        Me.Quanlynhanvien.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.Quanlynhanvien.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolstripTHEMNHANVIEN, Me.toolstripDANHSACHNHANVIEN, Me.toolstripSUATHONGTIN, Me.BảngLươngToolStripMenuItem, Me.QuảngLýPhòngBanToolStripMenuItem})
        Me.Quanlynhanvien.Image = CType(resources.GetObject("Quanlynhanvien.Image"), System.Drawing.Image)
        Me.Quanlynhanvien.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.Quanlynhanvien.Name = "Quanlynhanvien"
        Me.Quanlynhanvien.Size = New System.Drawing.Size(152, 24)
        Me.Quanlynhanvien.Text = "Quản Lý Nhân Viên"
        '
        'toolstripTHEMNHANVIEN
        '
        Me.toolstripTHEMNHANVIEN.Name = "toolstripTHEMNHANVIEN"
        Me.toolstripTHEMNHANVIEN.Size = New System.Drawing.Size(300, 26)
        Me.toolstripTHEMNHANVIEN.Text = "Thêm Nhân Viên "
        '
        'toolstripDANHSACHNHANVIEN
        '
        Me.toolstripDANHSACHNHANVIEN.Name = "toolstripDANHSACHNHANVIEN"
        Me.toolstripDANHSACHNHANVIEN.Size = New System.Drawing.Size(300, 26)
        Me.toolstripDANHSACHNHANVIEN.Text = "Danh Sách Nhân Viên "
        '
        'toolstripSUATHONGTIN
        '
        Me.toolstripSUATHONGTIN.Name = "toolstripSUATHONGTIN"
        Me.toolstripSUATHONGTIN.Size = New System.Drawing.Size(300, 26)
        Me.toolstripSUATHONGTIN.Text = "Chỉnh Sửa Thông Tin Nhân Viên"
        '
        'BảngLươngToolStripMenuItem
        '
        Me.BảngLươngToolStripMenuItem.Name = "BảngLươngToolStripMenuItem"
        Me.BảngLươngToolStripMenuItem.Size = New System.Drawing.Size(300, 26)
        Me.BảngLươngToolStripMenuItem.Text = "Bảng Lương"
        '
        'QuảngLýPhòngBanToolStripMenuItem
        '
        Me.QuảngLýPhòngBanToolStripMenuItem.Name = "QuảngLýPhòngBanToolStripMenuItem"
        Me.QuảngLýPhòngBanToolStripMenuItem.Size = New System.Drawing.Size(300, 26)
        Me.QuảngLýPhòngBanToolStripMenuItem.Text = "Quảng Lý  Phòng Ban"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.WindowsApp1.My.Resources.Resources.Münster__LVM__Bürogebäude____2013____5149_51
        Me.PictureBox1.Location = New System.Drawing.Point(0, 98)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(800, 340)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Menustrip1)
        Me.Name = "Main"
        Me.Text = "main"
        Me.Menustrip1.ResumeLayout(False)
        Me.Menustrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents CaiDat As ToolStripSplitButton
    Friend WithEvents ToolstripDangXuat As ToolStripMenuItem
    Friend WithEvents toolstripThoat As ToolStripMenuItem
    Friend WithEvents Quanlynhanvien As ToolStripSplitButton
    Friend WithEvents toolstripTHEMNHANVIEN As ToolStripMenuItem
    Friend WithEvents toolstripDANHSACHNHANVIEN As ToolStripMenuItem
    Friend WithEvents toolstripSUATHONGTIN As ToolStripMenuItem
    Friend WithEvents Menustrip1 As ToolStrip
    Friend WithEvents BảngLươngToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảngLýPhòngBanToolStripMenuItem As ToolStripMenuItem
End Class
