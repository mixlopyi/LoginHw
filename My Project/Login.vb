Public Class Login

    Private Sub OpenFileDialog1_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk

    End Sub

    Private Sub btnSelectUserPhoto_Click(sender As Object, e As EventArgs) Handles btnSelectUserPhoto.Click
        Try
            OpenFileDialog1.Filter = SupportedPhotoFilter
            OpenFileDialog1.Title = "Select user photo"
            OpenFileDialog1.CheckFileExists = True
            OpenFileDialog1.Multiselect = False

            If OpenFileDialog1.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            SetRegistrationPhoto(OpenFileDialog1.FileName)
            ReplacePicture(PictureBox1, CreatePhotoCopy())
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message,
                            "Invalid Photo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("The photo could not be loaded. Please select another image.",
                            "Photo Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If Not ValidateInput() Then
                Return
            End If

            RegistrationUserName = txtUserName.Text.Trim()
            RegistrationPassword = txtPassWord.Text
            RegistrationConfirmPassword = txtConfirmPassword.Text
            RegistrationFirstName = txtFname.Text.Trim()
            RegistrationLastName = txtLname.Text.Trim()
            RegistrationGender = If(radMale.Checked, "Male", "Female")
            RegistrationIsStudent = chkStudent.Checked

            Using confirmation As New confirmUserInfo()
                If confirmation.ShowDialog(Me) = DialogResult.OK Then
                    Hide()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("The information could not be processed. Please try again.",
                            "Unexpected Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(txtUserName.Text) Then
            Return ShowValidationError(txtUserName, "Please enter a username.")
        End If

        If String.IsNullOrWhiteSpace(txtPassWord.Text) Then
            Return ShowValidationError(txtPassWord, "Please enter a password.")
        End If

        If txtPassWord.Text.Length < 4 Then
            Return ShowValidationError(txtPassWord, "The password must contain at least 4 characters.")
        End If

        If txtPassWord.Text <> txtConfirmPassword.Text Then
            Return ShowValidationError(txtConfirmPassword, "The passwords do not match.")
        End If

        If String.IsNullOrWhiteSpace(txtFname.Text) Then
            Return ShowValidationError(txtFname, "Please enter a first name.")
        End If

        If String.IsNullOrWhiteSpace(txtLname.Text) Then
            Return ShowValidationError(txtLname, "Please enter a last name.")
        End If

        If Not radMale.Checked AndAlso Not radFemale.Checked Then
            MessageBox.Show("Please select a gender.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return False
        End If

        If RegistrationPhoto Is Nothing OrElse String.IsNullOrWhiteSpace(RegistrationPhotoPath) Then
            MessageBox.Show("Please select a user photo.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Function ShowValidationError(control As Control, message As String) As Boolean
        MessageBox.Show(message,
                        "Missing or Invalid Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
        control.Focus()
        Return False
    End Function

    Private Sub ReplacePicture(pictureBox As PictureBox, image As Image)
        Dim oldImage As Image = pictureBox.Image
        pictureBox.Image = image
        If oldImage IsNot Nothing Then
            oldImage.Dispose()
        End If
    End Sub
End Class