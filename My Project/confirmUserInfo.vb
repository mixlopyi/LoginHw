Public Class confirmUserInfo

    Public Sub New()
        InitializeComponent()

        txtUserName.Text = RegistrationUserName
        txtPassWord.Text = RegistrationPassword
        txtConfirmPassword.Text = RegistrationConfirmPassword
        txtFname.Text = RegistrationFirstName
        txtLname.Text = RegistrationLastName
        radMale.Checked = String.Equals(RegistrationGender, "Male", StringComparison.OrdinalIgnoreCase)
        radFemale.Checked = String.Equals(RegistrationGender, "Female", StringComparison.OrdinalIgnoreCase)
        chkStudent.Checked = RegistrationIsStudent
        ReplacePicture(PictureBox1, CreatePhotoCopy())

        txtUserName.ReadOnly = True
        txtPassWord.ReadOnly = True
        txtConfirmPassword.ReadOnly = True
        txtPassWord.UseSystemPasswordChar = True
        txtConfirmPassword.UseSystemPasswordChar = True
        txtFname.ReadOnly = True
        txtLname.ReadOnly = True
        radMale.Enabled = False
        radFemale.Enabled = False
        chkStudent.Enabled = False
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        Try
            Dim registrationFolder As String = SaveRegistration()
            MessageBox.Show("The registration was saved successfully in:" & Environment.NewLine & registrationFolder,
                            "Registration Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            MessageBox.Show("The registration could not be saved. Please try again.",
                            "Save Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ReplacePicture(pictureBox As PictureBox, image As Image)
        Dim oldImage As Image = pictureBox.Image
        pictureBox.Image = image
        If oldImage IsNot Nothing Then
            oldImage.Dispose()
        End If
    End Sub
End Class