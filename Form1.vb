Public Class Main

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Public intTry As Integer = 0
    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        intTry = intTry + 1
        If intTry > 3 Then
            MessageBox.Show("You have exceeded the maximum number of login attempts. Please try again later.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        End If

        Dim strusername, strpassword As String

        If String.IsNullOrEmpty(txtusername.Text) Then
            MessageBox.Show("Empty username", "Error Login")
            txtusername.Focus()
            txtusername.Clear()
            Exit Sub
        Else
            strusername = txtusername.Text

        End If

        If String.IsNullOrEmpty(txtpassword.Text) Then
            MessageBox.Show("Empty Password", " Error Login")
            txtpassword.Clear()
            txtpassword.Focus()
            Exit Sub
        Else
            strpassword = txtpassword.Text


        End If

        If strusername = "Taqey" And strpassword = "1234" Then
            ' MessageBox.Show("Welcom  Login " & strusername)'
            userinfo = strusername
            PictureBox1.Image = My.Resources.open_lock
            PictureBox1.Refresh()
            Await System.Threading.Tasks.Task.Delay(700)
            Dim objfrmhome As New frmHome
            objfrmhome.Show()
            Me.Hide()

        Else
            MessageBox.Show("Invalid user name or password")

        End If

    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Close()

    End Sub

End Class
