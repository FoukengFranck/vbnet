<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.supprimer = New System.Windows.Forms.Button()
        Me.modifier = New System.Windows.Forms.Button()
        Me.enregistrer = New System.Windows.Forms.Button()
        Me.femele = New System.Windows.Forms.RadioButton()
        Me.male = New System.Windows.Forms.RadioButton()
        Me.genre = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.MaskedTextBoxTelephone = New System.Windows.Forms.MaskedTextBox()
        Me.email = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.datenaissance = New System.Windows.Forms.Label()
        Me.TextBoxPrenom = New System.Windows.Forms.TextBox()
        Me.TextBoxNom = New System.Windows.Forms.TextBox()
        Me.prenom = New System.Windows.Forms.Label()
        Me.nom = New System.Windows.Forms.Label()
        Me.DataGridViewPersonnes = New System.Windows.Forms.DataGridView()
        Me.header = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1.SuspendLayout()
        CType(Me.DataGridViewPersonnes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.header.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.BackgroundImage = Global.Foukeng.My.Resources.Resources.télécharger__3_
        Me.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.supprimer)
        Me.Panel1.Controls.Add(Me.modifier)
        Me.Panel1.Controls.Add(Me.enregistrer)
        Me.Panel1.Controls.Add(Me.femele)
        Me.Panel1.Controls.Add(Me.male)
        Me.Panel1.Controls.Add(Me.genre)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.MaskedTextBoxTelephone)
        Me.Panel1.Controls.Add(Me.email)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.DateTimePicker1)
        Me.Panel1.Controls.Add(Me.datenaissance)
        Me.Panel1.Controls.Add(Me.TextBoxPrenom)
        Me.Panel1.Controls.Add(Me.TextBoxNom)
        Me.Panel1.Controls.Add(Me.prenom)
        Me.Panel1.Controls.Add(Me.nom)
        Me.Panel1.Location = New System.Drawing.Point(46, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1084, 934)
        Me.Panel1.TabIndex = 0
        '
        'supprimer
        '
        Me.supprimer.BackColor = System.Drawing.Color.Transparent
        Me.supprimer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.supprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.supprimer.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.supprimer.ForeColor = System.Drawing.Color.Red
        Me.supprimer.Location = New System.Drawing.Point(739, 693)
        Me.supprimer.Name = "supprimer"
        Me.supprimer.Size = New System.Drawing.Size(269, 54)
        Me.supprimer.TabIndex = 15
        Me.supprimer.Text = "Supprimer 🗑️"
        Me.supprimer.UseVisualStyleBackColor = False
        '
        'modifier
        '
        Me.modifier.BackColor = System.Drawing.Color.Transparent
        Me.modifier.Cursor = System.Windows.Forms.Cursors.Hand
        Me.modifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.modifier.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.modifier.ForeColor = System.Drawing.Color.Yellow
        Me.modifier.Location = New System.Drawing.Point(405, 693)
        Me.modifier.Name = "modifier"
        Me.modifier.Size = New System.Drawing.Size(213, 54)
        Me.modifier.TabIndex = 14
        Me.modifier.Text = "Modifier ✏️"
        Me.modifier.UseVisualStyleBackColor = False
        '
        'enregistrer
        '
        Me.enregistrer.BackColor = System.Drawing.Color.Transparent
        Me.enregistrer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.enregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.enregistrer.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.enregistrer.ForeColor = System.Drawing.Color.Lime
        Me.enregistrer.Location = New System.Drawing.Point(40, 693)
        Me.enregistrer.Name = "enregistrer"
        Me.enregistrer.Size = New System.Drawing.Size(263, 54)
        Me.enregistrer.TabIndex = 13
        Me.enregistrer.Text = "Enregistrer 💾"
        Me.enregistrer.UseVisualStyleBackColor = False
        '
        'femele
        '
        Me.femele.AutoSize = True
        Me.femele.BackColor = System.Drawing.Color.Transparent
        Me.femele.Cursor = System.Windows.Forms.Cursors.Hand
        Me.femele.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.femele.ForeColor = System.Drawing.Color.Transparent
        Me.femele.Location = New System.Drawing.Point(828, 504)
        Me.femele.Name = "femele"
        Me.femele.Size = New System.Drawing.Size(64, 43)
        Me.femele.TabIndex = 12
        Me.femele.TabStop = True
        Me.femele.Text = "F"
        Me.femele.UseVisualStyleBackColor = False
        '
        'male
        '
        Me.male.AutoSize = True
        Me.male.BackColor = System.Drawing.Color.Transparent
        Me.male.Cursor = System.Windows.Forms.Cursors.Hand
        Me.male.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.875!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.male.ForeColor = System.Drawing.Color.Transparent
        Me.male.Location = New System.Drawing.Point(604, 504)
        Me.male.Name = "male"
        Me.male.Size = New System.Drawing.Size(78, 43)
        Me.male.TabIndex = 11
        Me.male.TabStop = True
        Me.male.Text = "M"
        Me.male.UseVisualStyleBackColor = False
        '
        'genre
        '
        Me.genre.AutoSize = True
        Me.genre.BackColor = System.Drawing.Color.Transparent
        Me.genre.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.genre.ForeColor = System.Drawing.Color.White
        Me.genre.Location = New System.Drawing.Point(554, 434)
        Me.genre.Name = "genre"
        Me.genre.Size = New System.Drawing.Size(115, 42)
        Me.genre.TabIndex = 10
        Me.genre.Text = "Genre"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(33, 434)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(381, 42)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Numero de Telephone"
        '
        'MaskedTextBoxTelephone
        '
        Me.MaskedTextBoxTelephone.Location = New System.Drawing.Point(72, 504)
        Me.MaskedTextBoxTelephone.Mask = "00 00 00 00 00 00"
        Me.MaskedTextBoxTelephone.Name = "MaskedTextBoxTelephone"
        Me.MaskedTextBoxTelephone.Size = New System.Drawing.Size(384, 31)
        Me.MaskedTextBoxTelephone.TabIndex = 8
        '
        'email
        '
        Me.email.Location = New System.Drawing.Point(604, 372)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(384, 31)
        Me.email.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(554, 304)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(117, 42)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "E-mail"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(72, 370)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(384, 31)
        Me.DateTimePicker1.TabIndex = 5
        '
        'datenaissance
        '
        Me.datenaissance.AutoSize = True
        Me.datenaissance.BackColor = System.Drawing.Color.Transparent
        Me.datenaissance.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.datenaissance.ForeColor = System.Drawing.Color.White
        Me.datenaissance.Location = New System.Drawing.Point(33, 304)
        Me.datenaissance.Name = "datenaissance"
        Me.datenaissance.Size = New System.Drawing.Size(314, 42)
        Me.datenaissance.TabIndex = 4
        Me.datenaissance.Text = "Date de Naissance"
        '
        'TextBoxPrenom
        '
        Me.TextBoxPrenom.Location = New System.Drawing.Point(604, 217)
        Me.TextBoxPrenom.Name = "TextBoxPrenom"
        Me.TextBoxPrenom.Size = New System.Drawing.Size(384, 31)
        Me.TextBoxPrenom.TabIndex = 3
        '
        'TextBoxNom
        '
        Me.TextBoxNom.Location = New System.Drawing.Point(72, 217)
        Me.TextBoxNom.Name = "TextBoxNom"
        Me.TextBoxNom.Size = New System.Drawing.Size(384, 31)
        Me.TextBoxNom.TabIndex = 2
        '
        'prenom
        '
        Me.prenom.AutoSize = True
        Me.prenom.BackColor = System.Drawing.Color.Transparent
        Me.prenom.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prenom.ForeColor = System.Drawing.Color.White
        Me.prenom.Location = New System.Drawing.Point(554, 151)
        Me.prenom.Name = "prenom"
        Me.prenom.Size = New System.Drawing.Size(145, 42)
        Me.prenom.TabIndex = 1
        Me.prenom.Text = "Prénom"
        '
        'nom
        '
        Me.nom.AutoSize = True
        Me.nom.BackColor = System.Drawing.Color.Transparent
        Me.nom.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nom.ForeColor = System.Drawing.Color.White
        Me.nom.Location = New System.Drawing.Point(33, 151)
        Me.nom.Name = "nom"
        Me.nom.Size = New System.Drawing.Size(97, 42)
        Me.nom.TabIndex = 0
        Me.nom.Text = "Nom"
        '
        'DataGridViewPersonnes
        '
        Me.DataGridViewPersonnes.BackgroundColor = System.Drawing.Color.RoyalBlue
        Me.DataGridViewPersonnes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPersonnes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6})
        Me.DataGridViewPersonnes.Location = New System.Drawing.Point(1177, 15)
        Me.DataGridViewPersonnes.Name = "DataGridViewPersonnes"
        Me.DataGridViewPersonnes.RowTemplate.Height = 33
        Me.DataGridViewPersonnes.Size = New System.Drawing.Size(1544, 931)
        Me.DataGridViewPersonnes.TabIndex = 5
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.Transparent
        Me.header.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.header.Controls.Add(Me.Label4)
        Me.header.ForeColor = System.Drawing.Color.White
        Me.header.Location = New System.Drawing.Point(46, 15)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(1084, 132)
        Me.header.TabIndex = 16
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Stencil", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.Label4.Location = New System.Drawing.Point(62, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(940, 57)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "👤 Enregistrement d'une Personne"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.ForeColor = System.Drawing.Color.White
        Me.Panel2.Location = New System.Drawing.Point(43, 814)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1084, 132)
        Me.Panel2.TabIndex = 17
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Stencil", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(67, 71)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(910, 32)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "© 2025 FKBF Tech • Version 1.0 | Contact : support@exemple.com"
        '
        'Column1
        '
        Me.Column1.HeaderText = "Nom"
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 250
        '
        'Column2
        '
        Me.Column2.HeaderText = "Prenom"
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 250
        '
        'Column3
        '
        Me.Column3.HeaderText = "Date Naissance"
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 250
        '
        'Column4
        '
        Me.Column4.HeaderText = "Email"
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 250
        '
        'Column5
        '
        Me.Column5.HeaderText = "Telephone"
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 250
        '
        'Column6
        '
        Me.Column6.HeaderText = "Genre"
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 250
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.BackgroundImage = Global.Foukeng.My.Resources.Resources.télécharger__2_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(2740, 1300)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.DataGridViewPersonnes)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataGridViewPersonnes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.header.ResumeLayout(False)
        Me.header.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents nom As Label
    Friend WithEvents email As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents datenaissance As Label
    Friend WithEvents TextBoxPrenom As TextBox
    Friend WithEvents TextBoxNom As TextBox
    Friend WithEvents prenom As Label
    Friend WithEvents DataGridViewPersonnes As DataGridView
    Friend WithEvents enregistrer As Button
    Friend WithEvents femele As RadioButton
    Friend WithEvents male As RadioButton
    Friend WithEvents genre As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents MaskedTextBoxTelephone As MaskedTextBox
    Friend WithEvents supprimer As Button
    Friend WithEvents modifier As Button
    Friend WithEvents header As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
End Class
