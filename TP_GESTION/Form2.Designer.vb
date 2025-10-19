<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.delete = New System.Windows.Forms.Button()
        Me.add = New System.Windows.Forms.Button()
        Me.dgvPersonnes = New System.Windows.Forms.DataGridView()
        Me.N = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.P = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.S = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NT = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.T = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ajout = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.suprimer = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPersonnes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.TP_GESTION.My.Resources.Resources.WhatsApp_Image_2025_10_18_à_07_55_43_b076ea87
        Me.PictureBox1.Location = New System.Drawing.Point(-1, 1)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(818, 477)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'delete
        '
        Me.delete.BackColor = System.Drawing.Color.IndianRed
        Me.delete.Location = New System.Drawing.Point(670, 78)
        Me.delete.Name = "delete"
        Me.delete.Size = New System.Drawing.Size(87, 20)
        Me.delete.TabIndex = 103
        Me.delete.Text = "Suprimer"
        Me.delete.UseVisualStyleBackColor = False
        '
        'add
        '
        Me.add.BackColor = System.Drawing.Color.LightGreen
        Me.add.Location = New System.Drawing.Point(575, 77)
        Me.add.Name = "add"
        Me.add.Size = New System.Drawing.Size(89, 21)
        Me.add.TabIndex = 102
        Me.add.Text = "Ajouter"
        Me.add.UseVisualStyleBackColor = False
        '
        'dgvPersonnes
        '
        Me.dgvPersonnes.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvPersonnes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPersonnes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.N, Me.P, Me.S, Me.NT, Me.T, Me.ajout, Me.suprimer})
        Me.dgvPersonnes.Location = New System.Drawing.Point(24, 55)
        Me.dgvPersonnes.Name = "dgvPersonnes"
        Me.dgvPersonnes.Size = New System.Drawing.Size(733, 150)
        Me.dgvPersonnes.TabIndex = 101
        '
        'N
        '
        Me.N.HeaderText = "Nom"
        Me.N.Name = "N"
        '
        'P
        '
        Me.P.HeaderText = "Prenom"
        Me.P.Name = "P"
        '
        'S
        '
        Me.S.HeaderText = "Sexe"
        Me.S.Name = "S"
        '
        'NT
        '
        Me.NT.HeaderText = "Nationalite"
        Me.NT.Name = "NT"
        '
        'T
        '
        Me.T.HeaderText = "Telephone"
        Me.T.Name = "T"
        '
        'ajout
        '
        Me.ajout.HeaderText = "Ajouter"
        Me.ajout.Name = "ajout"
        '
        'suprimer
        '
        Me.suprimer.HeaderText = "Suprimer"
        Me.suprimer.Name = "suprimer"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ClientSize = New System.Drawing.Size(816, 479)
        Me.Controls.Add(Me.delete)
        Me.Controls.Add(Me.add)
        Me.Controls.Add(Me.dgvPersonnes)
        Me.Controls.Add(Me.PictureBox1)
        Me.Name = "Form2"
        Me.Text = "Form2"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPersonnes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents delete As Button
    Friend WithEvents add As Button
    Friend WithEvents dgvPersonnes As DataGridView
    Friend WithEvents N As DataGridViewTextBoxColumn
    Friend WithEvents P As DataGridViewTextBoxColumn
    Friend WithEvents S As DataGridViewTextBoxColumn
    Friend WithEvents NT As DataGridViewTextBoxColumn
    Friend WithEvents T As DataGridViewTextBoxColumn
    Friend WithEvents ajout As DataGridViewTextBoxColumn
    Friend WithEvents suprimer As DataGridViewTextBoxColumn
End Class
