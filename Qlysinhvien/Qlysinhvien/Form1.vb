Public Class Form1
    Private _DBAccecc As New DataBaseAccess

    Private isloading As Boolean = False
    Private Sub LoadDataOnComboBox1()
        Dim sqlQuery As String = "SELECT [MaKhoa], [TenKhoa] FROM [dbo].[Khoa]"
        Dim dtable As DataTable = _DBAccecc.GetDataTable(sqlQuery)
        Me.cmbkhoa.DataSource = dtable
        Me.cmbkhoa.ValueMember = "MaKhoa"
        Me.cmbkhoa.DisplayMember = "TenKhoa"
    End Sub


    Private Sub LoadDataOnComboBox2(maKhoa As String)
        Dim sqlQuery1 As String = "SELECT [MaLop], [TenLop] FROM [dbo].[Lop] WHERE [MaKhoa] = '" & maKhoa & "'"
        Dim dtable1 As DataTable = _DBAccecc.GetDataTable(sqlQuery1)
        Me.cmblop.DataSource = dtable1
        Me.cmblop.ValueMember = "MaLop"
        Me.cmblop.DisplayMember = "TenLop"
    End Sub

    Private Sub cmbkhoa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbkhoa.SelectedIndexChanged
        If cmbkhoa.SelectedValue IsNot Nothing Then
            LoadDataOnComboBox2(cmbkhoa.SelectedValue.ToString())
        End If
    End Sub
    Private Sub loaddataongridview(malop As String)
        Dim sqlQuery As String =
            String.Format("select [MaSV],[HoTen],[NgaySinh],[GioiTinh],[DiaChi],[SoDT],[Email] from [dbo].[SinhVien] where [MaLop] = '{0}'", malop)
        Dim dtable As DataTable = _DBAccecc.GetDataTable(sqlQuery)
        Me.dgvsinhvien.DataSource = dtable
        With Me.dgvsinhvien
            .Columns(0).HeaderText = "MaSV"
            .Columns(1).HeaderText = "HoTen"
            .Columns(2).HeaderText = "NgaySinh"
            .Columns(3).HeaderText = "GioiTinh"
            .Columns(4).HeaderText = "DiaChi"
            .Columns(5).HeaderText = "SoDT"
            .Columns(6).HeaderText = "Email"
            .Columns(6).Width = 200
            .Columns(1).Width = 150
            .Columns(5).Width = 150
        End With
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isloading = True
        LoadDataOnComboBox1()

        If cmbkhoa.SelectedValue IsNot Nothing Then
            LoadDataOnComboBox2(cmbkhoa.SelectedValue.ToString())
        End If

        loaddataongridview(Me.cmblop.SelectedValue)
        isloading = False
    End Sub

    Private Sub cmblop_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmblop.SelectedIndexChanged
        If Not isloading Then
            loaddataongridview(Me.cmblop.SelectedValue)
        End If
    End Sub
    Private Sub timkiem(malop As String, value As String)
        Dim sqlQuery As String =
            String.Format("select [MaSV],[HoTen],[NgaySinh],[GioiTinh],[DiaChi],[SoDT],[Email] from [dbo].[SinhVien] where [MaLop] = '{0}'", malop)
        If Me.cmbtimkiem.SelectedIndex = 0 Then
            sqlQuery += String.Format("AND MaSV like '{0}%'", value)
        ElseIf Me.cmbtimkiem.SelectedIndex = 1 Then
            sqlQuery += String.Format("AND HoTen like '{0}%'", value)
        End If
        Dim dtable As DataTable = _DBAccecc.GetDataTable(sqlQuery)
        Me.dgvsinhvien.DataSource = dtable
        With Me.dgvsinhvien
            .Columns(0).HeaderText = "MaSV"
            .Columns(1).HeaderText = "HoTen"
            .Columns(2).HeaderText = "NgaySinh"
            .Columns(3).HeaderText = "GioiTinh"
            .Columns(4).HeaderText = "DiaChi"
            .Columns(5).HeaderText = "SoDT"
            .Columns(6).HeaderText = "Email"
            .Columns(6).Width = 200
            .Columns(1).Width = 150
            .Columns(5).Width = 150
        End With
    End Sub

    Private Sub txttimkiem_TextChanged(sender As Object, e As EventArgs) Handles txttimkiem.TextChanged
        timkiem(Me.cmblop.SelectedValue,Me.txttimkiem.Text)
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Dim frm As New sinhvien

        frm.txtmalop.Text = Me.cmblop.SelectedValue.ToString()

        frm.ShowDialog()

        If frm.DialogResult = Windows.Forms.DialogResult.Yes Then
            loaddataongridview(Me.cmblop.SelectedValue)
        End If
    End Sub

    ' Nút Sửa
    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        If dgvsinhvien.CurrentRow IsNot Nothing Then
            Dim frm As New sinhvien

            ' Gán dữ liệu từ dòng được chọn sang form sinhvien
            frm.txtmasv.Text = dgvsinhvien.CurrentRow.Cells(0).Value.ToString()
            frm.txtten.Text = dgvsinhvien.CurrentRow.Cells(1).Value.ToString()
            frm.txtnsinh.Text = dgvsinhvien.CurrentRow.Cells(2).Value.ToString()
            frm.txtgtinh.Text = dgvsinhvien.CurrentRow.Cells(3).Value.ToString()
            frm.txtdiachi.Text = dgvsinhvien.CurrentRow.Cells(4).Value.ToString()
            frm.txtsdt.Text = dgvsinhvien.CurrentRow.Cells(5).Value.ToString()
            frm.txtemail.Text = dgvsinhvien.CurrentRow.Cells(6).Value.ToString()
            frm.txtmalop.Text = Me.cmblop.SelectedValue.ToString()

            ' Có thể bật cờ để form biết là đang sửa
            frm.Tag = "edit"

            frm.ShowDialog()

            If frm.DialogResult = Windows.Forms.DialogResult.Yes Then
                loaddataongridview(Me.cmblop.SelectedValue)
            End If
        Else
            MessageBox.Show("Hãy chọn một sinh viên để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    ' Nút Xóa
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        If dgvsinhvien.CurrentRow IsNot Nothing Then
            Dim maSV As String = dgvsinhvien.CurrentRow.Cells(0).Value.ToString()
            Dim result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên " & maSV & " không?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Dim sqlQuery As String = String.Format("DELETE FROM SinhVien WHERE MaSV = '{0}'", maSV)
                If _DBAccecc.ExecuteNoneQuery(sqlQuery) Then
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    loaddataongridview(Me.cmblop.SelectedValue)
                Else
                    MessageBox.Show("Lỗi khi xóa sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Hãy chọn một sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class
