Public Class Personne
    Public Property Nom As String
    Public Property Prenom As String
    Public Property Sexe As String
    Public Property Nationalite As String
    Public Property Telephone As String

    Public Sub New(nom As String, prenom As String, sexe As String, nationalite As String, telephone As String)
        Me.Nom = nom
        Me.Prenom = prenom
        Me.Sexe = sexe
        Me.Nationalite = nationalite
        Me.Telephone = telephone
    End Sub

End Class
