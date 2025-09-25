<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class sinhvien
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
        Me.txtmasv = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtmalop = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtten = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtgtinh = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtnsinh = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtdiachi = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtsdt = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtemail = New System.Windows.Forms.TextBox()
        Me.btnok = New System.Windows.Forms.Button()
        Me.btncannel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 42)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mã sinh viên:"
        '
        'txtmasv
        '
        Me.txtmasv.Location = New System.Drawing.Point(121, 34)
        Me.txtmasv.Name = "txtmasv"
        Me.txtmasv.ReadOnly = True
        Me.txtmasv.Size = New System.Drawing.Size(228, 29)
        Me.txtmasv.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(13, 77)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 21)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Mã lớp:"
        '
        'txtmalop
        '
        Me.txtmalop.Location = New System.Drawing.Point(121, 69)
        Me.txtmalop.Name = "txtmalop"
        Me.txtmalop.Size = New System.Drawing.Size(228, 29)
        Me.txtmalop.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(13, 112)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 21)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Họ tên:"
        '
        'txtten
        '
        Me.txtten.Location = New System.Drawing.Point(121, 104)
        Me.txtten.Name = "txtten"
        Me.txtten.Size = New System.Drawing.Size(228, 29)
        Me.txtten.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(13, 147)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 21)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Giới tính:"
        '
        'txtgtinh
        '
        Me.txtgtinh.Location = New System.Drawing.Point(121, 139)
        Me.txtgtinh.Name = "txtgtinh"
        Me.txtgtinh.Size = New System.Drawing.Size(228, 29)
        Me.txtgtinh.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(13, 182)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 21)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Ngày sinh:"
        '
        'txtnsinh
        '
        Me.txtnsinh.Location = New System.Drawing.Point(121, 174)
        Me.txtnsinh.Name = "txtnsinh"
        Me.txtnsinh.Size = New System.Drawing.Size(228, 29)
        Me.txtnsinh.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(13, 217)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(60, 21)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Địa chỉ:"
        '
        'txtdiachi
        '
        Me.txtdiachi.Location = New System.Drawing.Point(121, 209)
        Me.txtdiachi.Name = "txtdiachi"
        Me.txtdiachi.Size = New System.Drawing.Size(228, 29)
        Me.txtdiachi.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(13, 252)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(104, 21)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Số điện thoại:"
        '
        'txtsdt
        '
        Me.txtsdt.Location = New System.Drawing.Point(121, 244)
        Me.txtsdt.Name = "txtsdt"
        Me.txtsdt.Size = New System.Drawing.Size(228, 29)
        Me.txtsdt.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(13, 287)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(51, 21)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Email:"
        '
        'txtemail
        '
        Me.txtemail.Location = New System.Drawing.Point(121, 279)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(228, 29)
        Me.txtemail.TabIndex = 1
        '
        'btnok
        '
        Me.btnok.Location = New System.Drawing.Point(72, 345)
        Me.btnok.Name = "btnok"
        Me.btnok.Size = New System.Drawing.Size(75, 32)
        Me.btnok.TabIndex = 2
        Me.btnok.Text = "&OK"
        Me.btnok.UseVisualStyleBackColor = True
        '
        'btncannel
        '
        Me.btncannel.Location = New System.Drawing.Point(229, 345)
        Me.btncannel.Name = "btncannel"
        Me.btncannel.Size = New System.Drawing.Size(75, 32)
        Me.btncannel.TabIndex = 2
        Me.btncannel.Text = "&Cannel"
        Me.btncannel.UseVisualStyleBackColor = True
        '
        'sinhvien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(361, 401)
        Me.Controls.Add(Me.btncannel)
        Me.Controls.Add(Me.btnok)
        Me.Controls.Add(Me.txtemail)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtsdt)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtdiachi)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtnsinh)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtgtinh)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtten)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtmalop)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtmasv)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "sinhvien"
        Me.Text = "sinhvien"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtmasv As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmalop As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtten As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtgtinh As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtnsinh As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtdiachi As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtsdt As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtemail As TextBox
    Friend WithEvents btnok As Button
    Friend WithEvents btncannel As Button
End Class
