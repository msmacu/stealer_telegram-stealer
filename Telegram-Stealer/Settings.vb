Imports System
Imports System.CodeDom.Compiler
Imports System.Configuration
Imports System.Diagnostics
Imports System.Runtime.CompilerServices

Namespace Server.Properties
    <CompilerGenerated, GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.8.1.0")> _
    Friend NotInheritable Class Settings
        Inherits ApplicationSettingsBase
        ' Properties
        Public Shared ReadOnly Property [Default] As Settings
            Get
                Return Settings.defaultInstance
            End Get
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property Filename As String
            Get
                Return CStr(Me.Item("Filename"))
            End Get
            Set(ByVal value As String)
                Me.Item("Filename") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("Default")> _
        Public Property Group As String
            Get
                Return CStr(Me.Item("Group"))
            End Get
            Set(ByVal value As String)
                Me.Item("Group") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property IP As String
            Get
                Return CStr(Me.Item("IP"))
            End Get
            Set(ByVal value As String)
                Me.Item("IP") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("AsyncMutex_6SI8OkPnk")> _
        Public Property Mutex As String
            Get
                Return CStr(Me.Item("Mutex"))
            End Get
            Set(ByVal value As String)
                Me.Item("Mutex") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("False")> _
        Public Property Notification As Boolean
            Get
                Return CBool(Me.Item("Notification"))
            End Get
            Set(ByVal value As Boolean)
                Me.Item("Notification") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("https://pastebin.com/raw/s14cUU5G")> _
        Public Property Pastebin As String
            Get
                Return CStr(Me.Item("Pastebin"))
            End Get
            Set(ByVal value As String)
                Me.Item("Pastebin") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property Ports As String
            Get
                Return CStr(Me.Item("Ports"))
            End Get
            Set(ByVal value As String)
                Me.Item("Ports") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property ProductName As String
            Get
                Return CStr(Me.Item("ProductName"))
            End Get
            Set(ByVal value As String)
                Me.Item("ProductName") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtBlocked As String
            Get
                Return CStr(Me.Item("txtBlocked"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtBlocked") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtCompany As String
            Get
                Return CStr(Me.Item("txtCompany"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtCompany") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtCopyright As String
            Get
                Return CStr(Me.Item("txtCopyright"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtCopyright") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtDescription As String
            Get
                Return CStr(Me.Item("txtDescription"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtDescription") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("0.0.0.0")> _
        Public Property txtFileVersion As String
            Get
                Return CStr(Me.Item("txtFileVersion"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtFileVersion") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtOriginalFilename As String
            Get
                Return CStr(Me.Item("txtOriginalFilename"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtOriginalFilename") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtPool As String
            Get
                Return CStr(Me.Item("txtPool"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtPool") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("0.0.0.0")> _
        Public Property txtProductVersion As String
            Get
                Return CStr(Me.Item("txtProductVersion"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtProductVersion") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtTrademarks As String
            Get
                Return CStr(Me.Item("txtTrademarks"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtTrademarks") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtWallet As String
            Get
                Return CStr(Me.Item("txtWallet"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtWallet") = value
            End Set
        End Property

        <UserScopedSetting, DebuggerNonUserCode, DefaultSettingValue("")> _
        Public Property txtxmrPass As String
            Get
                Return CStr(Me.Item("txtxmrPass"))
            End Get
            Set(ByVal value As String)
                Me.Item("txtxmrPass") = value
            End Set
        End Property


        ' Fields
        Private Shared defaultInstance As Settings = DirectCast(SettingsBase.Synchronized(New Settings), Settings)
    End Class
End Namespace

