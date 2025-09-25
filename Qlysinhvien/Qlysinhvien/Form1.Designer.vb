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
        Me.dgvsinhvien = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txttimkiem = New System.Windows.Forms.TextBox()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmblop = New System.Windows.Forms.ComboBox()
        Me.cmbkhoa = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbtimkiem = New System.Windows.Forms.ComboBox()
        CType(Me.dgvsinhvien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvsinhvien
        '
        Me.dgvsinhvien.AllowUserToAddRows = False
        Me.dgvsinhvien.AllowUserToDeleteRows = False
        Me.dgvsinhvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvsinhvien.Location = New System.Drawing.Point(25, 96)
        Me.dgvsinhvien.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.dgvsinhvien.MultiSelect = False
        Me.dgvsinhvien.Name = "dgvsinhvien"
        Me.dgvsinhvien.ReadOnly = True
        Me.dgvsinhvien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvsinhvien.Size = New System.Drawing.Size(915, 403)
        Me.dgvsinhvien.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(116, 47)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 21)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Tìm kiếm:"
        '
        'txttimkiem
        '
        Me.txttimkiem.Location = New System.Drawing.Point(326, 44)
        Me.txttimkiem.Name = "txttimkiem"
        Me.txttimkiem.Size = New System.Drawing.Size(474, 29)
        Me.txttimkiem.TabIndex = 2
        '
        'btnthem
        '
        Me.btnthem.Location = New System.Drawing.Point(972, 96)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(202, 29)
        Me.btnthem.TabIndex = 3
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Location = New System.Drawing.Point(972, 142)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(202, 29)
        Me.btnsua.TabIndex = 3
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Location = New System.Drawing.Point(972, 192)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(202, 29)
        Me.btnxoa.TabIndex = 3
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmblop)
        Me.GroupBox1.Controls.Add(Me.cmbkhoa)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.ForeColor = System.Drawing.Color.Red
        Me.GroupBox1.Location = New System.Drawing.Point(972, 250)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(202, 180)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filter"
        '
        'cmblop
        '
        Me.cmblop.FormattingEnabled = True
        Me.cmblop.Location = New System.Drawing.Point(22, 145)
        Me.cmblop.Name = "cmblop"
        Me.cmblop.Size = New System.Drawing.Size(169, 29)
        Me.cmblop.TabIndex = 0
        '
        'cmbkhoa
        '
        Me.cmbkhoa.FormattingEnabled = True
        Me.cmbkhoa.Location = New System.Drawing.Point(22, 68)
        Me.cmbkhoa.Name = "cmbkhoa"
        Me.cmbkhoa.Size = New System.Drawing.Size(169, 29)
        Me.cmbkhoa.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(18, 111)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 21)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Lớp:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 35)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 21)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Khoa:"
        '
        'cmbtimkiem
        '
        Me.cmbtimkiem.FormattingEnabled = True
        Me.cmbtimkiem.Items.AddRange(New Object() {"Mã sinh viên", "Tên sinh viên"})
        Me.cmbtimkiem.Location = New System.Drawing.Point(199, 44)
        Me.cmbtimkiem.Name = "cmbtimkiem"
        Me.cmbtimkiem.Size = New System.Drawing.Size(121, 29)
        Me.cmbtimkiem.TabIndex = 5
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1186, 525)
        Me.Controls.Add(Me.cmbtimkiem)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txttimkiem)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvsinhvien)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SQUẢN LÝ INH VIÊN"
        CType(Me.dgvsinhvien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvsinhvien As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txttimkiem As TextBox
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmbkhoa As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmblop As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbtimkiem As ComboBox
End Class
