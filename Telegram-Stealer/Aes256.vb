Imports System
Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Text
Namespace Server.Algorithm
    Public Class Aes256
        Public Sub New(masterKey As String)
            If String.IsNullOrEmpty(masterKey) Then
                Throw New ArgumentException("masterKey can not be null or empty.")
            End If
            Using rfc2898DeriveBytes As Rfc2898DeriveBytes = New Rfc2898DeriveBytes(masterKey, Aes256.Salt, 50000)
                Me._key = rfc2898DeriveBytes.GetBytes(32)
                Me._authKey = rfc2898DeriveBytes.GetBytes(64)
            End Using
        End Sub
        Public Function Encrypt(input As String) As String
            Return Convert.ToBase64String(Me.Encrypt(Encoding.UTF8.GetBytes(input)))
        End Function
        Public Function Encrypt(input As Byte()) As Byte()
            If input Is Nothing Then
                Throw New ArgumentNullException("input can not be null.")
            End If
            Dim result As Byte()
            Using memoryStream As MemoryStream = New MemoryStream()
                memoryStream.Position = 32L
                Using aesCryptoServiceProvider As AesCryptoServiceProvider = New AesCryptoServiceProvider()
                    aesCryptoServiceProvider.KeySize = 256
                    aesCryptoServiceProvider.BlockSize = 128
                    aesCryptoServiceProvider.Mode = CipherMode.CBC
                    aesCryptoServiceProvider.Padding = PaddingMode.PKCS7
                    aesCryptoServiceProvider.Key = Me._key
                    aesCryptoServiceProvider.GenerateIV()
                    Using cryptoStream As CryptoStream = New CryptoStream(memoryStream, aesCryptoServiceProvider.CreateEncryptor(), CryptoStreamMode.Write)
                        memoryStream.Write(aesCryptoServiceProvider.IV, 0, aesCryptoServiceProvider.IV.Length)
                        cryptoStream.Write(input, 0, input.Length)
                        cryptoStream.FlushFinalBlock()
                        Using hMACSHA As HMACSHA256 = New HMACSHA256(Me._authKey)
                            Dim array As Byte() = hMACSHA.ComputeHash(memoryStream.ToArray(), 32, memoryStream.ToArray().Length - 32)
                            memoryStream.Position = 0L
                            memoryStream.Write(array, 0, array.Length)
                        End Using
                    End Using
                End Using
                result = memoryStream.ToArray()
            End Using
            Return result
        End Function
        Public Function Decrypt(input As String) As String
            Return Encoding.UTF8.GetString(Me.Decrypt(Convert.FromBase64String(input)))
        End Function
        Public Function Decrypt(input As Byte()) As Byte()
            If input Is Nothing Then
                Throw New ArgumentNullException("input can not be null.")
            End If
            Dim result As Byte()
            Using memoryStream As MemoryStream = New MemoryStream(input)
                Using aesCryptoServiceProvider As AesCryptoServiceProvider = New AesCryptoServiceProvider()
                    aesCryptoServiceProvider.KeySize = 256
                    aesCryptoServiceProvider.BlockSize = 128
                    aesCryptoServiceProvider.Mode = CipherMode.CBC
                    aesCryptoServiceProvider.Padding = PaddingMode.PKCS7
                    aesCryptoServiceProvider.Key = Me._key
                    Using hMACSHA As HMACSHA256 = New HMACSHA256(Me._authKey)
                        Dim a As Byte() = hMACSHA.ComputeHash(memoryStream.ToArray(), 32, memoryStream.ToArray().Length - 32)
                        Dim array As Byte() = New Byte(31) {}
                        memoryStream.Read(array, 0, array.Length)
                        If Not Me.AreEqual(a, array) Then
                            Throw New CryptographicException("Invalid message authentication code (MAC).")
                        End If
                    End Using
                    Dim array2 As Byte() = New Byte(15) {}
                    memoryStream.Read(array2, 0, 16)
                    aesCryptoServiceProvider.IV = array2
                    Using cryptoStream As CryptoStream = New CryptoStream(memoryStream, aesCryptoServiceProvider.CreateDecryptor(), CryptoStreamMode.Read)
                        Dim array3 As Byte() = New Byte(memoryStream.Length - 16L + 1L - 1) {}
                        Dim array4 As Byte() = New Byte(cryptoStream.Read(array3, 0, array3.Length) - 1) {}
                        Buffer.BlockCopy(array3, 0, array4, 0, array4.Length)
                        result = array4
                    End Using
                End Using
            End Using
            Return result
        End Function
        <MethodImpl(MethodImplOptions.NoInlining Or MethodImplOptions.NoOptimization)>
        Private Function AreEqual(a1 As Byte(), a2 As Byte()) As Boolean
            Dim result As Boolean = True
            For i As Integer = 0 To a1.Length - 1
                If a1(i) <> a2(i) Then
                    result = False
                End If
            Next
            Return result
        End Function
        Private Const KeyLength As Integer = 32
        Private Const AuthKeyLength As Integer = 64
        Private Const IvLength As Integer = 16
        Private Const HmacSha256Length As Integer = 32
        Private _key As Byte()
        Private _authKey As Byte()
        Private Shared Salt As Byte() = New Byte() {191, 235, 30, 86, 251, 205, 151, 59, 178, 25, 2, 36, 48, 165, 120, 67, 0, 61, 86, 68, 210, 30, 98, 185, 212, 241, 128, 231, 230, 195, 57, 65}
    End Class
End Namespace
