Imports MySql.Data.MySqlClient

Public Class Form1
    ' XAMPP MySQL холболтын тохиргоо
    Dim connString As String = "server=localhost;user=root;password=;database=curd"
    Dim conn As New MySqlConnection(connString)

    ' Өгөгдлийг DataGridView рүү ачаалах функц
    Sub LoadData()
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim query As String = "SELECT PRODUCTNO, PRODUCTNAME, PRICE, `GROUP`, EXPDATE, STATUS FROM tbl_curd"
            Dim adp As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable
            adp.Fill(dt)

            DataGridView1.Rows.Clear()
            For Each row As DataRow In dt.Rows
                DataGridView1.Rows.Add(row(0), row(1), row(2), row(3),
                                     CDate(row(4)).ToString("yyyy-MM-dd"), row(5))
            Next
        Catch ex As Exception
            MsgBox("Мэдээлэл татахад алдаа гарлаа: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Форм ачаалагдахад өгөгдлийг харуулна
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' SAVE (ХАДГАЛАХ)
    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If txt_prono.Text = "" Or txt_Proname.Text = "" Then
            MsgBox("Мэдээллээ бүрэн бөглөнө үү!")
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "INSERT INTO tbl_curd (PRODUCTNO, PRODUCTNAME, PRICE, `GROUP`, EXPDATE, STATUS) " &
                                 "VALUES (@no, @name, @price, @group, @exp, @status)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@no", txt_prono.Text)
            cmd.Parameters.AddWithValue("@name", txt_Proname.Text)
            cmd.Parameters.AddWithValue("@price", txt_price.Text)
            cmd.Parameters.AddWithValue("@group", combo_proGroup.Text)
            cmd.Parameters.AddWithValue("@exp", exp_datepicker.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@status", If(status_checkbox.Checked, "Available", "Out of Stock"))

            cmd.ExecuteNonQuery()
            MsgBox("Мэдээлэл амжилттай хадгалагдлаа.")

            ClearFields()
            LoadData()
        Catch ex As Exception
            MsgBox("Хадгалахад алдаа гарлаа: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' UPDATE (ЗАСАХ)
    Private Sub btn_edit_Click(sender As Object, e As EventArgs) Handles btn_edit.Click
        Try
            conn.Open()
            Dim query As String = "UPDATE tbl_curd SET PRODUCTNAME=@name, PRICE=@price, `GROUP`=@group, " &
                                 "EXPDATE=@exp, STATUS=@status WHERE PRODUCTNO=@no"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@no", txt_prono.Text)
            cmd.Parameters.AddWithValue("@name", txt_Proname.Text)
            cmd.Parameters.AddWithValue("@price", txt_price.Text)
            cmd.Parameters.AddWithValue("@group", combo_proGroup.Text)
            cmd.Parameters.AddWithValue("@exp", exp_datepicker.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@status", If(status_checkbox.Checked, "Available", "Out of Stock"))

            cmd.ExecuteNonQuery()
            MsgBox("Мэдээлэл амжилттай шинэчлэгдлээ.")
            LoadData()
        Catch ex As Exception
            MsgBox("Засахад алдаа гарлаа: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' DELETE (УСТГАХ)
    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If MsgBox("Та устгахдаа итгэлтэй байна уу?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Try
                conn.Open()
                Dim query As String = "DELETE FROM tbl_curd WHERE PRODUCTNO=@no"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@no", txt_prono.Text)

                cmd.ExecuteNonQuery()
                MsgBox("Амжилттай устгагдлаа.")
                ClearFields()
                LoadData()
            Catch ex As Exception
                MsgBox("Устгахад алдаа гарлаа: " & ex.Message)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    ' SEARCH (ХАЙЛТ)
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim query As String = "SELECT PRODUCTNO, PRODUCTNAME, PRICE, `GROUP`, EXPDATE, STATUS FROM tbl_curd " &
                                 "WHERE PRODUCTNAME LIKE @search OR PRODUCTNO LIKE @search"
            Dim adp As New MySqlDataAdapter(query, conn)
            adp.SelectCommand.Parameters.AddWithValue("@search", "%" & txt_search.Text & "%")
            Dim dt As New DataTable
            adp.Fill(dt)

            DataGridView1.Rows.Clear()
            For Each row As DataRow In dt.Rows
                DataGridView1.Rows.Add(row(0), row(1), row(2), row(3), row(4), row(5))
            Next
        Catch ex As Exception
            ' Хайлтын алдааг чимээгүй өнгөрөөж болно
        Finally
            conn.Close()
        End Try
    End Sub

    ' Grid дээр дарахад текст бокс руу утга оруулах
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txt_prono.Text = row.Cells(0).Value.ToString()
            txt_Proname.Text = row.Cells(1).Value.ToString()
            txt_price.Text = row.Cells(2).Value.ToString()
            combo_proGroup.Text = row.Cells(3).Value.ToString()
            exp_datepicker.Value = Convert.ToDateTime(row.Cells(4).Value)
            status_checkbox.Checked = (row.Cells(5).Value.ToString() = "Available")
        End If
    End Sub

    ' CLEAR (ЦЭВЭРЛЭХ)
    Private Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        ClearFields()
    End Sub

    ' Талбаруудыг цэвэрлэх туслах функц
    Sub ClearFields()
        txt_prono.Clear()
        txt_Proname.Clear()
        txt_price.Clear()
        txt_search.Clear()
        combo_proGroup.SelectedIndex = -1
        exp_datepicker.Value = DateTime.Now
        status_checkbox.Checked = False
    End Sub

End Class