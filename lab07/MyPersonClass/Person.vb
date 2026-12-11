Public Class Person
    Private firstNameValue As String = String.Empty
    Private lastNameValue As String = String.Empty
    Private birthdayValue As Date

    Public Property FirstName As String
        Get
            Return firstNameValue
        End Get
        Set(value As String)
            firstNameValue = value
        End Set
    End Property

    Public Property LastName As String
        Get
            Return lastNameValue
        End Get
        Set(value As String)
            lastNameValue = value
        End Set
    End Property

    Public Property Birthday As Date
        Get
            Return birthdayValue
        End Get
        Set(value As Date)
            birthdayValue = value.Date
        End Set
    End Property

    Public Function Age(birthday As Date) As Integer
        Return Age(birthday, Date.Today)
    End Function

    Public Function Age(birthday As Date, asOfDate As Date) As Integer
        Dim birthDate As Date = birthday.Date
        Dim today As Date = asOfDate.Date
        If birthDate > today Then
            Throw New ArgumentOutOfRangeException(NameOf(birthday), "Дата рождения ещё не наступила.")
        End If

        Dim years As Integer = today.Year - birthDate.Year
        If birthDate.AddYears(years) > today Then
            years -= 1
        End If

        Return years
    End Function
End Class
