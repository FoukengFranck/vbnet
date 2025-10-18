Imports System.Collections

Imports System.Text.RegularExpressions
Imports System.Windows.Forms

Public Class Form1

    'TRAVAIL DE L'ETUDIANT FOUKENG KEMAYOU BAVEL FRANCK

    Dim u As New utilisateurs()
    Private listeUtilisateurs As New ArrayList()

    Private isEditing As Boolean = False
    Private indexToEdit As Integer = -1


    Private Sub email_TextChanged(sender As Object, e As EventArgs) Handles email.TextChanged

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With DataGridViewPersonnes
            .Columns.Clear()
            .Columns.Add("Nom", "Nom")
            .Columns.Add("Prenom", "Prénom")
            .Columns.Add("DateNaissance", "Date Naissance")
            .Columns("DateNaissance").DefaultCellStyle.Format = "dd/MM/yyyy"
            .Columns.Add("Email", "Email")
            .Columns.Add("Telephone", "Téléphone")
            .Columns.Add("Genre", "Genre")
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With

        If listeUtilisateurs.Count = 0 Then
            DataGridViewPersonnes.Visible = False
        Else
            DataGridViewPersonnes.Visible = True
            RefreshDataGridView()  ' Si tu as cette sub
        End If
    End Sub


    'Buton enregistrer
    Private Sub enregistrer_click(sender As Object, e As EventArgs) Handles enregistrer.Click

        Dim nomValue As String = TextBoxNom.Text.Trim()
        Dim prenomValue As String = TextBoxPrenom.Text.Trim()
        Dim dateValue As Date = DateTimePicker1.Value
        Dim emailValue As String = email.Text.Trim()

        If Not Regex.IsMatch(emailValue, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
            MsgBox("Format d'email invalide ! Exemple : nom@exemple.com")
            email.Focus()
            Exit Sub
        End If

        Dim telValue As String = MaskedTextBoxTelephone.Text.Trim()


        telValue = telValue.Replace(" ", "").Replace("-", "").Replace("+237", "")
        If Not Regex.IsMatch(telValue, "^[6]\d{8}$") Then
            MsgBox("Format de téléphone camerounais invalide ! Exemple : 6755555555 (10 chiffres, commence par 6)")
            MaskedTextBoxTelephone.Focus()
            Exit Sub
        End If

        Dim genreValue As String = "Non spécifié"


        If male.Checked Then
            genreValue = "M"
        ElseIf femele.Checked Then
            genreValue = "F"
        End If


        If String.IsNullOrEmpty(nomValue) Or String.IsNullOrEmpty(prenomValue) Or String.IsNullOrEmpty(emailValue) Or String.IsNullOrEmpty(telValue) Or genreValue = "Non spécifié" Then
            MsgBox("Veuillez remplir tous les champs s'il vous plaît !")
            Exit Sub
        End If


        u = New utilisateurs()
        u.Nom = nomValue
        u.Prenom = prenomValue
        u.DateNaissance = dateValue
        u.Email = emailValue
        u.Telephone = telValue
        u.Genre = genreValue


        listeUtilisateurs.Add(u)


        DataGridViewPersonnes.Rows.Add(u.Nom, u.Prenom, u.DateNaissance, u.Email, u.Telephone, u.Genre)


        MsgBox("Enregistrement réussi pour " & u.Prenom & " " & u.Nom & " !")


        TextBoxNom.Clear()
        TextBoxPrenom.Clear()
        DateTimePicker1.Value = Date.Today.AddYears(-18)
        email.Clear()
        MaskedTextBoxTelephone.Clear()
        male.Checked = False
        femele.Checked = False

        If listeUtilisateurs.Count = 1 Then
            DataGridViewPersonnes.Visible = True
        End If
    End Sub


    'Buton modifier 
    Private Sub modifier_Click(sender As Object, e As EventArgs) Handles modifier.Click
        If DataGridViewPersonnes.CurrentRow IsNot Nothing Then
            Dim index As Integer = DataGridViewPersonnes.CurrentRow.Index


            Dim nomValue As String = TextBoxNom.Text.Trim()
            Dim prenomValue As String = TextBoxPrenom.Text.Trim()
            Dim emailValue As String = email.Text.Trim()
            Dim telValue As String = MaskedTextBoxTelephone.Text.Trim()
            Dim genreValue As String = If(femele.Checked, "F", "M")

            If String.IsNullOrEmpty(nomValue) Or String.IsNullOrEmpty(prenomValue) Then
                MsgBox("Veuillez remplir nom et prénom !")
                Exit Sub
            End If


            If Not Regex.IsMatch(emailValue, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
                MsgBox("Format d'email invalide ! Exemple : nom@exemple.com", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            telValue = telValue.Replace(" ", "").Replace("-", "").Replace("+237", "")
            If Not Regex.IsMatch(telValue, "^[6]\d{8}$") Then
                MsgBox("Format de téléphone camerounais invalide ! Exemple : 6755555555", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If




            DataGridViewPersonnes.Rows(index).Cells(0).Value = nomValue
            DataGridViewPersonnes.Rows(index).Cells(1).Value = prenomValue
            DataGridViewPersonnes.Rows(index).Cells(2).Value = DateTimePicker1.Value.ToString("dd/MM/yyyy")
            DataGridViewPersonnes.Rows(index).Cells(3).Value = emailValue
            DataGridViewPersonnes.Rows(index).Cells(4).Value = MaskedTextBoxTelephone.Text
            DataGridViewPersonnes.Rows(index).Cells(5).Value = genreValue


            Dim u As utilisateurs = CType(listeUtilisateurs(index), utilisateurs)
            u.Nom = nomValue
            u.Prenom = prenomValue
            u.DateNaissance = DateTimePicker1.Value
            u.Email = emailValue
            u.Telephone = telValue
            u.Genre = genreValue

            MessageBox.Show("Modification effectuée avec succès !")


            TextBoxNom.Clear()
            TextBoxPrenom.Clear()
            DateTimePicker1.Value = Date.Today.AddYears(-18)
            email.Clear()
            MaskedTextBoxTelephone.Clear()
            male.Checked = False
            femele.Checked = False
        Else
            MessageBox.Show("Veuillez sélectionner une ligne à modifier.")
        End If
    End Sub


    'buton supprimer 
    Private Sub supprimer_Click(sender As Object, e As EventArgs) Handles supprimer.Click
        If DataGridViewPersonnes.CurrentRow IsNot Nothing Then
            Dim index As Integer = DataGridViewPersonnes.CurrentRow.Index


            If MsgBox("Êtes-vous sûr de vouloir supprimer cet utilisateur sélectionné ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, MsgBoxResult.Yes) = MsgBoxResult.Yes Then

                listeUtilisateurs.RemoveAt(index)


                DataGridViewPersonnes.Rows.RemoveAt(index)

                MsgBox("Suppression effectuée avec succès !")
            End If
        Else
            MsgBox("Veuillez sélectionner un utilisateur dans le tableau pour le supprimer.")
        End If

        If listeUtilisateurs.Count = 0 Then
            DataGridViewPersonnes.Visible = False
        End If


    End Sub

    Private Sub DataGridViewPersonnes_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPersonnes.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridViewPersonnes.Rows(e.RowIndex)

            TextBoxNom.Text = row.Cells(0).Value.ToString()
            TextBoxPrenom.Text = row.Cells(1).Value.ToString()
            DateTimePicker1.Value = CDate(row.Cells(2).Value)
            email.Text = row.Cells(3).Value.ToString()
            MaskedTextBoxTelephone.Text = row.Cells(4).Value.ToString()
            If row.Cells(5).Value.ToString() = "F" Then
                femele.Checked = True
                male.Checked = False
            Else
                male.Checked = True
                femele.Checked = False
            End If
        End If
    End Sub

    Private Sub RefreshDataGridView()

        DataGridViewPersonnes.Rows.Clear()


        For Each user As utilisateurs In listeUtilisateurs
            DataGridViewPersonnes.Rows.Add(
            user.Nom,
            user.Prenom,
            user.DateNaissance.ToString("dd/MM/yyyy"),
            user.Email,
            user.Telephone,
            user.Genre
        )
        Next
    End Sub
End Class
