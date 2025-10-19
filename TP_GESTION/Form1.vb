'Public Class Form1
'    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

'    End Sub

'Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)
'        DataGridView1.Visible = False
'    End Sub

'Private Sub annuler_Click(sender As Object, e As EventArgs) Handles annuler.Click
'    Me.Close()
'End Sub














Imports System.Collections

    Public Class Form1

        ' 🔁 Liste partagée des personnes
        Public Shared personnes As New ArrayList()

        Private Sub btnEnvoyer_Click(sender As Object, e As EventArgs) Handles envoyer.Click
            ' Vérifier que les mots de passe correspondent
            If mdp.Text <> confirmmdp.Text Then
                MessageBox.Show("Les mots de passe ne correspondent pas !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Déterminer le sexe
            Dim sexe As String = ""
            If maxculin.Checked Then
            sexe = "homme"
        ElseIf feminin.Checked Then
            sexe = "femme"
        End If

        ' Créer une nouvelle personne
        Dim p As New Personne(nom.Text, prenom.Text, sexe, nationalite.Text, telephone.Text)

        ' Ajouter à la liste
        personnes.Add(p)

            ' Ouvrir le tableau
            Dim f As New Form2()
            f.Show()
            Me.Hide()
        End Sub

        Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles annuler.Click
            Me.Close()
        End Sub
    End Class















'If mdp.Text = confirmmpd.Text Then
'    If feminin.Checked Then
'        MsgBox($"Bonjour Mne {nom.Text} vous etes de nationalite {nationalite.SelectedItem} ")
'    Else
'        MsgBox($"Bonjour M. {nom.Text }vous etes de nationalite {nationalite.SelectedItem}")
'    End If
'    DataGridView1.Rows.Add(nom.Text, prenom.Text, sexe.cheket, nationalite.Text, telephone.Text)
'    Me.Hide()
'    Form2.Show()

'Else
'    MsgBox("mot de passe incorrect")
'End If


'    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

'    End Sub
'End Class
