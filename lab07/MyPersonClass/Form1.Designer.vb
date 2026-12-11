<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        InstructionLabel = New Label()
        FirstNameLabel = New Label()
        LastNameLabel = New Label()
        BirthdayLabel = New Label()
        FirstNameBox = New TextBox()
        LastNameBox = New TextBox()
        BirthdayPicker = New DateTimePicker()
        ShowRecordButton = New Button()
        SuspendLayout()

        InstructionLabel.AutoSize = True
        InstructionLabel.Location = New Point(22, 21)
        InstructionLabel.Text = "Введите имя, фамилию и дату рождения сотрудника."

        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New Point(22, 69)
        FirstNameLabel.Text = "Имя"

        LastNameLabel.AutoSize = True
        LastNameLabel.Location = New Point(22, 111)
        LastNameLabel.Text = "Фамилия"

        BirthdayLabel.AutoSize = True
        BirthdayLabel.Location = New Point(22, 153)
        BirthdayLabel.Text = "Дата рождения"

        FirstNameBox.Location = New Point(165, 65)
        FirstNameBox.Size = New Size(260, 25)
        FirstNameBox.MaxLength = 100
        FirstNameBox.AccessibleName = "Имя"
        FirstNameBox.TabIndex = 0

        LastNameBox.Location = New Point(165, 107)
        LastNameBox.Size = New Size(260, 25)
        LastNameBox.MaxLength = 100
        LastNameBox.AccessibleName = "Фамилия"
        LastNameBox.TabIndex = 1

        BirthdayPicker.CustomFormat = "dd.MM.yyyy"
        BirthdayPicker.Format = DateTimePickerFormat.Custom
        BirthdayPicker.Location = New Point(165, 149)
        BirthdayPicker.Size = New Size(160, 25)
        BirthdayPicker.AccessibleName = "Дата рождения"
        BirthdayPicker.TabIndex = 2

        ShowRecordButton.Location = New Point(235, 199)
        ShowRecordButton.Size = New Size(190, 37)
        ShowRecordButton.Text = "Отобразить запись"
        ShowRecordButton.TabIndex = 3
        ShowRecordButton.UseVisualStyleBackColor = True

        AcceptButton = ShowRecordButton
        AutoScaleDimensions = New SizeF(7.0!, 17.0!)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(452, 258)
        Controls.AddRange(New Control() {
            InstructionLabel, FirstNameLabel, LastNameLabel, BirthdayLabel,
            FirstNameBox, LastNameBox, BirthdayPicker, ShowRecordButton
        })
        Font = New Font("Segoe UI", 10.0!)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "Класс Person"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents InstructionLabel As Label
    Friend WithEvents FirstNameLabel As Label
    Friend WithEvents LastNameLabel As Label
    Friend WithEvents BirthdayLabel As Label
    Friend WithEvents FirstNameBox As TextBox
    Friend WithEvents LastNameBox As TextBox
    Friend WithEvents BirthdayPicker As DateTimePicker
    Friend WithEvents ShowRecordButton As Button
End Class
