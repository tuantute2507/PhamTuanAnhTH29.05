Public Class sinhvien
    Private _DBAccess As New DataBaseAccess
    Private Function InsertStudent() As Boolean
        Dim sqlQuery As String = "INSERT INTO SinhVien ([MaSV],[HoTen],[NgaySinh],[GioiTinh],[DiaChi],[SoDT],[Email],[MaLop])"
        sqlQuery += String.Format("VALUES('{0}','{0}','{0}','{0}','{0}','{0}','{0}','{0}')", txtmasv.Text, txtten.Text, txtnsinh.Text, txtgtinh.Text, txtdiachi.Text, txtsdt.Text, txtemail.Text, txtmalop.Text)
        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function

    Private Function IsEmpty() As Boolean
        Return String.IsNullOrEmpty(txtmalop.Text) OrElse
           String.IsNullOrEmpty(txtten.Text) OrElse
           String.IsNullOrEmpty(txtnsinh.Text) OrElse
           String.IsNullOrEmpty(txtgtinh.Text) OrElse
           String.IsNullOrEmpty(txtdiachi.Text) OrElse
           String.IsNullOrEmpty(txtsdt.Text) OrElse
           String.IsNullOrEmpty(txtemail.Text) OrElse
           String.IsNullOrEmpty(txtmalop.Text)
    End Function
    Private Function UpdateStudent() As Boolean
        Dim sqlQuery As String = "UPDATE SinhVien SET " &
                             "[HoTen] = '{0}', " &
                             "[NgaySinh] = '{1}', " &
                             "[GioiTinh] = '{2}', " &
                             "[DiaChi] = '{3}', " &
                             "[SoDT] = '{4}', " &
                             "[Email] = '{5}', " &
                             "[MaLop] = '{6}' " &
                             "WHERE [MaSV] = '{7}'"

        sqlQuery = String.Format(sqlQuery, txtten.Text, txtnsinh.Text, txtgtinh.Text, txtdiachi.Text,
                             txtsdt.Text, txtemail.Text, txtmalop.Text, txtmasv.Text)

        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function
    Private Function DeleteStudent() As Boolean
        Dim sqlQuery As String = String.Format("DELETE FROM SinhVien WHERE [MaSV] = '{0}'", txtmasv.Text)
        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function


    Private Sub btnok_Click(sender As Object, e As EventArgs) Handles btnok.Click
        If IsEmpty() Then
            MessageBox.Show("Hãy nhập đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim isSuccess As Boolean = False

        If Me.Tag IsNot Nothing AndAlso Me.Tag.ToString() = "edit" Then
            ' Chế độ sửa
            isSuccess = UpdateStudent()
            If isSuccess Then
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Lỗi khi cập nhật dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            ' Chế độ thêm
            isSuccess = InsertStudent()
            If isSuccess Then
                MessageBox.Show("Thêm dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Lỗi khi thêm dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

        If isSuccess Then
            Me.DialogResult = DialogResult.Yes
            Me.Close()
        End If
    End Sub


    Private Sub btncannel_Click(sender As Object, e As EventArgs) Handles btncannel.Click
        Me.Close()
    End Sub
End Class