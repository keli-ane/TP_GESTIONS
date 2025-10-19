'Public Class Form2
'    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load



Imports System.Collections

Public Class Form2

        Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Configurer le DataGridView
            dgvPersonnes.Columns.Clear()
            dgvPersonnes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            dgvPersonnes.Columns.Add("Nom", "Nom")
            dgvPersonnes.Columns.Add("Prenom", "Prénom")
            dgvPersonnes.Columns.Add("Sexe", "Sexe")
        dgvPersonnes.Columns.Add("Nationalite", "Nationalité")
        dgvPersonnes.Columns.Add("Telephone", "Téléphone")
        dgvPersonnes.Columns.Add("Action1", "Action1")

        ' Colonne d’action
        Dim colAction As New DataGridViewButtonColumn()
        colAction.HeaderText = "Action2"
        colAction.Text = "Modifier/Supprimer"
            colAction.UseColumnTextForButtonValue = True
            dgvPersonnes.Columns.Add(colAction)

            ' Charger les données
            ChargerTable()
        End Sub

        Private Sub ChargerTable()
            dgvPersonnes.Rows.Clear()

            For Each p As Personne In Form1.personnes
            dgvPersonnes.Rows.Add(p.Nom, p.Prenom, p.Sexe, p.Nationalite, p.Telephone)
        Next
        End Sub

    Private Sub dgvPersonnes_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = dgvPersonnes.Columns("Action").Index Then
            Dim choix = MessageBox.Show("Souhaitez-vous modifier (Oui) ou supprimer (Non) cette personne ?", "Action", MessageBoxButtons.YesNoCancel)

            If choix = DialogResult.Yes Then
                ' Modifier
                Dim f As New Form1()
                Dim p As Personne = CType(Form1.personnes(e.RowIndex), Personne)
                f.nom.Text = p.Nom
                f.prenom.Text = p.Prenom
                If p.Sexe = "homme" Then
                    f.maxculin.Checked = True
                Else
                    f.feminin.Checked = True
                End If
                f.nationalite.Text = p.Nationalite
                f.telephone.Text = p.Telephone

                ' Retirer la personne actuelle
                Form1.personnes.RemoveAt(e.RowIndex)

                f.Show()
                Me.Hide()

            ElseIf choix = DialogResult.No Then
                ' Supprimer
                Form1.personnes.RemoveAt(e.RowIndex)
                ChargerTable()
            End If
        End If
    End Sub

    Private Sub add_Click(sender As Object, e As EventArgs)
        Dim f As New Form1()
        f.Show()
        Me.Hide()
    End Sub
End Class