Public Class Form1
    Public Sub New()
        InitializeComponent()
        BirthdayPicker.MaxDate = Date.Today
        BirthdayPicker.Value = Date.Today.AddYears(-18)
    End Sub

    Private Sub ShowRecord_Click(sender As Object, e As EventArgs) Handles ShowRecordButton.Click
        Dim firstName As String = FirstNameBox.Text.Trim()
        Dim lastName As String = LastNameBox.Text.Trim()

        If firstName.Length = 0 OrElse lastName.Length = 0 Then
            MessageBox.Show(Me, "Введите имя и фамилию сотрудника.",
                            "Проверка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            If firstName.Length = 0 Then
                FirstNameBox.Focus()
            Else
                LastNameBox.Focus()
            End If
            Return
        End If

        Dim employee As New Person With {
            .FirstName = firstName,
            .LastName = lastName,
            .Birthday = BirthdayPicker.Value.Date
        }
        Dim years As Integer = employee.Age(employee.Birthday)
        Dim record As String = $"Сотрудник: {employee.FirstName} {employee.LastName}{Environment.NewLine}" &
                               $"Дата рождения: {employee.Birthday:dd.MM.yyyy}{Environment.NewLine}" &
                               $"Возраст (полных лет): {years}"
        MessageBox.Show(Me, record, "Данные сотрудника", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
