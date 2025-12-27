Imports System.Runtime.CompilerServices
Imports FakeItEasy
Imports OfficeOpenXml
Imports System.IO
Imports System.ComponentModel

Public Class Form1
    Private Sub ListBox1_DoubleClick(sender As Object, e As EventArgs) Handles ListBox1.DoubleClick
        Dim selitem As String
        Dim a As Integer
        Dim g, t As String
        Dim yuanshi As String
        Dim y_array() As String
        Dim g_array() As String
        Dim tag As Boolean

        g = ""
        a = ListBox1.SelectedIndex()
        yuanshi = Fanwei.Text


        selitem = ListBox1.SelectedItem.ToString()
        If selitem = "初一" Then
            g = "1;"
        ElseIf selitem = "初二" Then
            g = "2;"
        ElseIf selitem = "初三" Then
            g = "3;"
        ElseIf selitem = "全校" Then
            g = "4;"
        ElseIf selitem = "监听" Then
            g = "5;"
        ElseIf selitem = "科技楼" Then
            g = "7;"
        ElseIf selitem = "室外" Then
            g = "8;"
        End If
        y_array = Split(yuanshi, ";")
        g_array = Split(g, ";")
        t = g_array(0)
        tag = False

        For Each ele In y_array
            If t = ele Then
                tag = True
                Exit For
            End If

        Next


        If tag = True Or g = "" Then
            MsgBox("已经存在")

        Else
            yuanshi = yuanshi + g
            Fanwei.Text = yuanshi
        End If




    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Fanwei.Text = ""
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim openfiledialog As New OpenFileDialog()
        openfiledialog.Filter = "声音文件(*.mp3,*.m4a)|*.mp3;*.m4a"
        openfiledialog.Title = "请选择一个声音文件"
        If openfiledialog.ShowDialog() = DialogResult.OK Then
            Fp.Text = openfiledialog.FileName
        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'ExcelPackage.License =
        ExcelPackage.License.SetNonCommercialPersonal("Jack Xu")
        Using package As New ExcelPackage()
            Dim worksheet = package.Workbook.Worksheets.Add("Sheet1")

            ' 写入数据
            worksheet.Cells("A1").Value = "Name"
            worksheet.Cells("B1").Value = "JobType"
            worksheet.Cells("C1").Value = "JobMask"
            worksheet.Cells("D1").Value = "Duration"
            worksheet.Cells("E1").Value = "StartTime"
            worksheet.Cells("F1").Value = "StopTime"
            worksheet.Cells("G1").Value = "JobData"
            worksheet.Cells("H1").Value = "RepeatNum"
            worksheet.Cells("I1").Value = "PlayMode"
            worksheet.Cells("J1").Value = "PlayVol"
            worksheet.Cells("K1").Value = "Medias"
            worksheet.Cells("L1").Value = "Terms"
            worksheet.Cells("M1").Value = "AreaMasks"
            worksheet.Cells("N1").Value = "Groups"
            worksheet.Cells("O1").Value = "PowerAheadPlay"


            ' 保存到文件
            Dim filePath As String = "./gbzl.xlsx"
            package.SaveAs(New FileInfo(filePath))

            MsgBox("Excel 文件已创建（EPPlus）：" & filePath)
        End Using
        Button3.Enabled = False
        'Using (var package = New ExcelPackage(New FileInfo("MyWorkbook.xlsx")))
        '{

        '}

    End Sub

    Private Sub Reset_Click(sender As Object, e As EventArgs) Handles Reset.Click
        Button3.Enabled = True
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()
    End Sub

    Private Sub BindingSource1_CurrentChanged(sender As Object, e As EventArgs) Handles BindingSource1.CurrentChanged

    End Sub

    Private Sub Getdata_Click(sender As Object, e As EventArgs) Handles Getdata.Click
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()
        If Not File.Exists("./gbzl.xlsx") Then
            MsgBox("文件不存在")
            Return
        End If
        ExcelPackage.License.SetNonCommercialPersonal("Jack Xu")
        Using package As New ExcelPackage(New FileInfo("./gbzl.xlsx"))
            Dim worksheet = package.Workbook.Worksheets(0)
            Dim rownum = worksheet.Dimension.Rows
            Dim colnum = worksheet.Dimension.Columns
            For c As Integer = 1 To colnum
                If c = 1 Or c = 5 Or c = 11 Or c = 14 Then
                    Dim header = worksheet.Cells(1, c).Value?.ToString()
                    Dim v As String
                    v = worksheet.Cells(1, c).Value.ToString()
                    DataGridView1.Columns.Add(v, header)
                End If
            Next
            For r As Integer = 2 To rownum
                Dim rowValues(colnum - 1) As Object
                Dim cindex As Integer = 0
                For c As Integer = 1 To colnum

                    If c = 1 Or c = 5 Or c = 11 Or c = 14 Then
                        rowValues(cindex) = worksheet.Cells(r, c).Value
                        cindex = cindex + 1
                        '
                    End If
                Next

                DataGridView1.Rows.Add(rowValues)
            Next
        End Using
    End Sub

    Private Sub Datasave_Click(sender As Object, e As EventArgs) Handles Datasave.Click
        If String.IsNullOrEmpty("./gbzl.xlsx") Then
            MessageBox.Show("请先打开一个 Excel 文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If DataGridView1.Rows.Count = 0 Then
            MsgBox("数据为空， 请先刷新！")
            Return
        End If
        Dim result = MessageBox.Show(
            "此操作将用当前表格数据完全覆盖原 Excel 文件，原有格式、公式、其他工作表等将丢失。是否继续？",
            "确认覆盖",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If result = DialogResult.Yes Then
            Dim rownum = DataGridView1.RowCount
            Dim colnm = DataGridView1.ColumnCount

            'Dim a As String = DataGridView1.Rows(0).Cells("Name").Value
            'MsgBox(a)
            ExcelPackage.License.SetNonCommercialPersonal("Jack Xu")
            Using package As New ExcelPackage(New FileInfo("./gbzl.xlsx"))
                Dim worksheet = package.Workbook.Worksheets(0)
                worksheet.Cells("A1").Value = "Name"
                worksheet.Cells("B1").Value = "JobType"
                worksheet.Cells("C1").Value = "JobMask"
                worksheet.Cells("D1").Value = "Duration"
                worksheet.Cells("E1").Value = "StartTime"
                worksheet.Cells("F1").Value = "StopTime"
                worksheet.Cells("G1").Value = "JobData"
                worksheet.Cells("H1").Value = "RepeatNum"
                worksheet.Cells("I1").Value = "PlayMode"
                worksheet.Cells("J1").Value = "PlayVol"
                worksheet.Cells("K1").Value = "Medias"
                worksheet.Cells("L1").Value = "Terms"
                worksheet.Cells("M1").Value = "AreaMasks"
                worksheet.Cells("N1").Value = "Groups"
                worksheet.Cells("O1").Value = "PowerAheadPlay"

                For r As Integer = 0 To rownum - 2
                    'For c As Integer = 1 To colnm
                    'MsgBox(DataGridView1.Rows(r).Cells("Name").Value)
                    Dim nn As String = DataGridView1.Rows(r).Cells("Name").Value
                    Dim starttime As String = DataGridView1.Rows(r).Cells("StartTime").Value
                    Dim groups As String = DataGridView1.Rows(r).Cells("Groups").Value
                    Dim media As String = DataGridView1.Rows(r).Cells("Medias").Value
                    Dim newr As String = (r + 2).ToString

                    ' 写入数据
                    worksheet.Cells("A" + newr).Value = nn
                    worksheet.Cells("B" + newr).Value = 2
                    worksheet.Cells("C" + newr).Value = 0
                    worksheet.Cells("D" + newr).Value = 0
                    worksheet.Cells("E" + newr).Value = starttime
                    worksheet.Cells("F" + newr).Value = "2023-10-10"
                    worksheet.Cells("G" + newr).Value = 65663
                    worksheet.Cells("H" + newr).Value = 1
                    worksheet.Cells("I" + newr).Value = 0
                    worksheet.Cells("J" + newr).Value = 0
                    worksheet.Cells("K" + newr).Value = media
                    worksheet.Cells("L" + newr).Value = ""
                    worksheet.Cells("M" + newr).Value = ""
                    worksheet.Cells("N" + newr).Value = groups
                    worksheet.Cells("O" + newr).Value = 0


                    ' 保存到文件
                    Dim filePath As String = "./gbzl.xlsx"
                    package.SaveAs(New FileInfo(filePath))
                Next
            End Using

        End If
    End Sub

    Private Sub Addrecord_Click(sender As Object, e As EventArgs) Handles Addrecord.Click
        If String.IsNullOrEmpty("./gbzl.xlsx") Then
            MessageBox.Show("请先打开一个 Excel 文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If DataGridView1.Rows.Count = 0 Then
            MsgBox("数据为空， 请先刷新！")
            Return
        End If
        Dim nn As String = Zhilingname.Text
        Dim starttime As String = DateTimePicker1.Text
        Dim group As String = Fanwei.Text
        Dim media As String = Fp.Text
        If media = "未选择" Then
            MsgBox("请选择音频文件")
            Return
        End If
        If group = "" Then
            MsgBox("请输入范围！")
            Return
        End If
        If nn = "" Then
            MsgBox("请输入指令名称")
            Return
        End If

        ExcelPackage.License.SetNonCommercialPersonal("Jack Xu")
        Using package As New ExcelPackage(New FileInfo("./gbzl.xlsx"))
            Dim worksheet = package.Workbook.Worksheets(0)
            Dim rrs As Integer = worksheet.Dimension.Rows
            Dim newr As String = CStr(rrs + 1)


            ' 写入数据
            worksheet.Cells("A" + newr).Value = nn
                worksheet.Cells("B" + newr).Value = 2
                worksheet.Cells("C" + newr).Value = 0
                worksheet.Cells("D" + newr).Value = 0
            worksheet.Cells("E" + newr).Value = "2023-10-10  " + starttime
            worksheet.Cells("F" + newr).Value = "2023-10-10"
                worksheet.Cells("G" + newr).Value = 65663
                worksheet.Cells("H" + newr).Value = 1
                worksheet.Cells("I" + newr).Value = 0
                worksheet.Cells("J" + newr).Value = 0
                worksheet.Cells("K" + newr).Value = media
                worksheet.Cells("L" + newr).Value = ""
                worksheet.Cells("M" + newr).Value = ""
            worksheet.Cells("N" + newr).Value = group
            worksheet.Cells("O" + newr).Value = 0


                ' 保存到文件
                Dim filePath As String = "./gbzl.xlsx"
            package.SaveAs(New FileInfo(filePath))
            '''''''''''''''''''''''''''''''
            DataGridView1.Rows.Clear()
            DataGridView1.Columns.Clear()
            Dim rownum = worksheet.Dimension.Rows
            Dim colnum = worksheet.Dimension.Columns
            For c As Integer = 1 To colnum
                If c = 1 Or c = 5 Or c = 11 Or c = 14 Then
                    Dim header = worksheet.Cells(1, c).Value?.ToString()
                    Dim v As String
                    v = worksheet.Cells(1, c).Value.ToString()
                    DataGridView1.Columns.Add(v, header)
                End If
            Next
            For r As Integer = 2 To rownum
                Dim rowValues(colnum - 1) As Object
                Dim cindex As Integer = 0
                For c As Integer = 1 To colnum

                    If c = 1 Or c = 5 Or c = 11 Or c = 14 Then
                        rowValues(cindex) = worksheet.Cells(r, c).Value
                        cindex = cindex + 1
                        '
                    End If
                Next

                DataGridView1.Rows.Add(rowValues)
            Next
        End Using
    End Sub
End Class
