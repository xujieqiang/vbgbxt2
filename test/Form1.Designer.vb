<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        DateTimePicker1 = New DateTimePicker()
        ListBox1 = New ListBox()
        Fanwei = New TextBox()
        Button1 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Zhilingname = New TextBox()
        Label4 = New Label()
        OpenFileDialog1 = New OpenFileDialog()
        Button2 = New Button()
        Fp = New Label()
        Button3 = New Button()
        Reset = New Button()
        Addrecord = New Button()
        BindingSource1 = New BindingSource(components)
        DataGridView1 = New DataGridView()
        Getdata = New Button()
        Datasave = New Button()
        CType(BindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CalendarFont = New Font("Microsoft YaHei UI", 12F)
        DateTimePicker1.Font = New Font("Microsoft YaHei UI", 11F)
        DateTimePicker1.Format = DateTimePickerFormat.Time
        DateTimePicker1.Location = New Point(153, 232)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.ShowUpDown = True
        DateTimePicker1.Size = New Size(250, 31)
        DateTimePicker1.TabIndex = 0
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        ListBox1.Items.AddRange(New Object() {"初一", "初二", "初三", "全校", "监听", "科技楼", "室外"})
        ListBox1.Location = New Point(479, 44)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(150, 184)
        ListBox1.TabIndex = 1
        ' 
        ' Fanwei
        ' 
        Fanwei.BackColor = SystemColors.Info
        Fanwei.BorderStyle = BorderStyle.FixedSingle
        Fanwei.Enabled = False
        Fanwei.Font = New Font("Microsoft YaHei UI", 12F)
        Fanwei.Location = New Point(153, 132)
        Fanwei.Name = "Fanwei"
        Fanwei.Size = New Size(224, 33)
        Fanwei.TabIndex = 2
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(153, 175)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 3
        Button1.Text = "清除"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft YaHei UI", 12F)
        Label1.Location = New Point(36, 132)
        Label1.Name = "Label1"
        Label1.Size = New Size(92, 27)
        Label1.TabIndex = 4
        Label1.Text = "指令范围"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft YaHei UI", 12F)
        Label2.Location = New Point(36, 232)
        Label2.Name = "Label2"
        Label2.Size = New Size(92, 27)
        Label2.TabIndex = 5
        Label2.Text = "开始时间"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft YaHei UI", 12F)
        Label3.Location = New Point(36, 44)
        Label3.Name = "Label3"
        Label3.Size = New Size(92, 27)
        Label3.TabIndex = 6
        Label3.Text = "指令名称"
        ' 
        ' Zhilingname
        ' 
        Zhilingname.Font = New Font("Microsoft YaHei UI", 12F)
        Zhilingname.Location = New Point(153, 44)
        Zhilingname.Name = "Zhilingname"
        Zhilingname.Size = New Size(250, 33)
        Zhilingname.TabIndex = 7
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft YaHei UI", 12F)
        Label4.Location = New Point(36, 307)
        Label4.Name = "Label4"
        Label4.Size = New Size(92, 27)
        Label4.TabIndex = 8
        Label4.Text = "声音文件"
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Microsoft YaHei UI", 10F)
        Button2.Location = New Point(153, 346)
        Button2.Name = "Button2"
        Button2.Size = New Size(129, 29)
        Button2.TabIndex = 9
        Button2.Text = "打开声音文件"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Fp
        ' 
        Fp.AutoSize = True
        Fp.Font = New Font("Microsoft YaHei UI", 12F)
        Fp.Location = New Point(153, 307)
        Fp.Name = "Fp"
        Fp.Size = New Size(72, 27)
        Fp.TabIndex = 10
        Fp.Text = "未选择"
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(900, 84)
        Button3.Name = "Button3"
        Button3.Size = New Size(150, 33)
        Button3.TabIndex = 11
        Button3.Text = "新建excel表格"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Reset
        ' 
        Reset.Location = New Point(900, 48)
        Reset.Name = "Reset"
        Reset.Size = New Size(150, 29)
        Reset.TabIndex = 12
        Reset.Text = "Reset"
        Reset.UseVisualStyleBackColor = True
        ' 
        ' Addrecord
        ' 
        Addrecord.Location = New Point(900, 126)
        Addrecord.Name = "Addrecord"
        Addrecord.Size = New Size(150, 29)
        Addrecord.TabIndex = 13
        Addrecord.Text = "添加记录"
        Addrecord.UseVisualStyleBackColor = True
        ' 
        ' BindingSource1
        ' 
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(36, 410)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1011, 454)
        DataGridView1.TabIndex = 14
        ' 
        ' Getdata
        ' 
        Getdata.Location = New Point(900, 165)
        Getdata.Name = "Getdata"
        Getdata.Size = New Size(150, 29)
        Getdata.TabIndex = 15
        Getdata.Text = "刷新获取文件"
        Getdata.UseVisualStyleBackColor = True
        ' 
        ' Datasave
        ' 
        Datasave.Location = New Point(797, 338)
        Datasave.Name = "Datasave"
        Datasave.Size = New Size(250, 46)
        Datasave.TabIndex = 16
        Datasave.Text = "以下数据写入excel文件"
        Datasave.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1157, 890)
        Controls.Add(Datasave)
        Controls.Add(Getdata)
        Controls.Add(DataGridView1)
        Controls.Add(Addrecord)
        Controls.Add(Reset)
        Controls.Add(Button3)
        Controls.Add(Fp)
        Controls.Add(Button2)
        Controls.Add(Label4)
        Controls.Add(Zhilingname)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Controls.Add(Fanwei)
        Controls.Add(ListBox1)
        Controls.Add(DateTimePicker1)
        Name = "Form1"
        Text = "广播系统指令填写"
        CType(BindingSource1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Fanwei As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Zhilingname As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Button2 As Button
    Friend WithEvents Fp As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Reset As Button
    Friend WithEvents Addrecord As Button
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Getdata As Button
    Friend WithEvents Datasave As Button

End Class
