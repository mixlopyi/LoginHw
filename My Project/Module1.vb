Imports System.Drawing
Imports System.IO

Module Moduserinfo
    Public userinfo As String

    Public RegistrationUserName As String = String.Empty
    Public RegistrationPassword As String = String.Empty
    Public RegistrationConfirmPassword As String = String.Empty
    Public RegistrationFirstName As String = String.Empty
    Public RegistrationLastName As String = String.Empty
    Public RegistrationGender As String = String.Empty
    Public RegistrationIsStudent As Boolean
    Public RegistrationPhotoPath As String = String.Empty
    Public RegistrationPhoto As Image

    Public ReadOnly Property SupportedPhotoFilter As String
        Get
            Return "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        End Get
    End Property

    Public Function IsSupportedPhoto(filePath As String) As Boolean
        If String.IsNullOrWhiteSpace(filePath) Then
            Return False
        End If

        Dim extension As String = Path.GetExtension(filePath).ToLowerInvariant()
        Return extension = ".jpg" OrElse
               extension = ".jpeg" OrElse
               extension = ".png" OrElse
               extension = ".bmp" OrElse
               extension = ".gif"
    End Function

    Public Sub SetRegistrationPhoto(filePath As String)
        If Not IsSupportedPhoto(filePath) OrElse Not File.Exists(filePath) Then
            Throw New ArgumentException("Please select a supported image file.", NameOf(filePath))
        End If

        Using source As Image = Image.FromFile(filePath)
            Dim copy As New Bitmap(source)
            If RegistrationPhoto IsNot Nothing Then
                RegistrationPhoto.Dispose()
            End If
            RegistrationPhoto = copy
        End Using

        RegistrationPhotoPath = filePath
    End Sub

    Public Function CreatePhotoCopy() As Image
        If RegistrationPhoto Is Nothing Then
            Return Nothing
        End If

        Return New Bitmap(RegistrationPhoto)
    End Function

    Public Function SaveRegistration() As String
        If RegistrationPhoto Is Nothing OrElse String.IsNullOrWhiteSpace(RegistrationPhotoPath) Then
            Throw New InvalidOperationException("A user photo is required before saving.")
        End If

        Dim registrationsFolder As String = Path.Combine(Application.LocalUserAppDataPath, "Registrations")
        Dim registrationFolder As String = Path.Combine(registrationsFolder, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"))
        Directory.CreateDirectory(registrationFolder)

        Dim photoExtension As String = Path.GetExtension(RegistrationPhotoPath).ToLowerInvariant()
        Dim photoFileName As String = "UserPhoto" & photoExtension
        Dim photoDestination As String = Path.Combine(registrationFolder, photoFileName)
        File.Copy(RegistrationPhotoPath, photoDestination, True)

        Dim dataFile As String = Path.Combine(registrationFolder, "UserInfo.txt")
        Dim data As String = String.Join(Environment.NewLine, {
            "Username: " & RegistrationUserName,
            "Password: " & RegistrationPassword,
            "First Name: " & RegistrationFirstName,
            "Last Name: " & RegistrationLastName,
            "Gender: " & RegistrationGender,
            "Student: " & RegistrationIsStudent.ToString(),
            "Photo: " & photoFileName
        })
        File.WriteAllText(dataFile, data, System.Text.Encoding.UTF8)

        Return registrationFolder
    End Function
End Module
