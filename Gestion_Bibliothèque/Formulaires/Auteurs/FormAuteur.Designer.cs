namespace mon_app
{
    partial class FormAuteur
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            libraryLabel = new Label();
            titleLabel = new Label();
            descriptionLabel = new Label();
            ajouterButton = new Button();
            cardPanel = new Panel();
            rechercheTextBox = new TextBox();
            auteursGrid = new DataGridView();
            idAuteurColumn = new DataGridViewTextBoxColumn();
            nomColumn = new DataGridViewTextBoxColumn();
            prenomColumn = new DataGridViewTextBoxColumn();
            nationaliteColumn = new DataGridViewTextBoxColumn();
            livresColumn = new DataGridViewTextBoxColumn();
            modifierAction = new DataGridViewButtonColumn();
            supprimerAction = new DataGridViewButtonColumn();
            cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)auteursGrid).BeginInit();
            SuspendLayout();
            // 
            // libraryLabel
            // 
            libraryLabel.AutoSize = true;
            libraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            libraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            libraryLabel.Location = new Point(30, 20);
            libraryLabel.Name = "libraryLabel";
            libraryLabel.Size = new Size(350, 23);
            libraryLabel.TabIndex = 0;
            libraryLabel.Text = "B I B L I O T H È Q U E  M U N I C I P A L E";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Georgia", 32F);
            titleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            titleLabel.Location = new Point(28, 48);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(520, 60);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Gestion des auteurs";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(30, 118);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(520, 28);
            descriptionLabel.TabIndex = 2;
            descriptionLabel.Text = "Consultez et mettez à jour les informations du registre.";
            // 
            // ajouterButton
            // 
            ajouterButton.BackColor = Color.FromArgb(36, 63, 54);
            ajouterButton.FlatAppearance.BorderSize = 0;
            ajouterButton.FlatStyle = FlatStyle.Flat;
            ajouterButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ajouterButton.ForeColor = Color.White;
            ajouterButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ajouterButton.Location = new Point(735, 86);
            ajouterButton.Name = "ajouterButton";
            ajouterButton.Size = new Size(245, 58);
            ajouterButton.TabIndex = 3;
            ajouterButton.Text = "+  Ajouter un auteur";
            ajouterButton.UseVisualStyleBackColor = false;
            ajouterButton.Click += ajouterButton_Click;
            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Controls.Add(rechercheTextBox);
            cardPanel.Controls.Add(auteursGrid);
            cardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardPanel.Location = new Point(30, 180);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(950, 540);
            cardPanel.TabIndex = 4;
            // 
            // rechercheTextBox
            // 
            rechercheTextBox.Font = new Font("Segoe UI", 12F);
            rechercheTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rechercheTextBox.Location = new Point(24, 22);
            rechercheTextBox.Name = "rechercheTextBox";
            rechercheTextBox.PlaceholderText = "Rechercher...";
            rechercheTextBox.Size = new Size(900, 35);
            rechercheTextBox.TabIndex = 0;
            rechercheTextBox.TextChanged += rechercheTextBox_TextChanged;
            // 
            // auteursGrid
            // 
            auteursGrid.AllowUserToAddRows = false;
            auteursGrid.AllowUserToDeleteRows = false;
            auteursGrid.AllowUserToOrderColumns = false;
            auteursGrid.AutoGenerateColumns = false;
            auteursGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            auteursGrid.BackgroundColor = Color.White;
            auteursGrid.BorderStyle = BorderStyle.None;
            auteursGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            auteursGrid.ColumnHeadersHeight = 48;
            auteursGrid.Columns.AddRange(new DataGridViewColumn[] { idAuteurColumn, nomColumn, prenomColumn, nationaliteColumn, livresColumn, modifierAction, supprimerAction });
            auteursGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            auteursGrid.Location = new Point(0, 90);
            auteursGrid.MultiSelect = false;
            auteursGrid.Name = "auteursGrid";
            auteursGrid.ReadOnly = true;
            auteursGrid.RowHeadersVisible = false;
            auteursGrid.RowTemplate.Height = 62;
            auteursGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            auteursGrid.Size = new Size(948, 448);
            auteursGrid.TabIndex = 1;
            auteursGrid.CellContentClick += auteursGrid_CellContentClick;
            // 
            // idAuteurColumn
            // 
            idAuteurColumn.DataPropertyName = "id_Auteur";
            idAuteurColumn.HeaderText = "ID";
            idAuteurColumn.Name = "id_Auteur";
            idAuteurColumn.ReadOnly = true;
            idAuteurColumn.Width = 65;
            // 
            // nomColumn
            // 
            nomColumn.DataPropertyName = "nom";
            nomColumn.HeaderText = "Nom";
            nomColumn.Name = "nom";
            nomColumn.ReadOnly = true;
            nomColumn.Width = 165;
            // 
            // prenomColumn
            // 
            prenomColumn.DataPropertyName = "prenom";
            prenomColumn.HeaderText = "Prénom";
            prenomColumn.Name = "prenom";
            prenomColumn.ReadOnly = true;
            prenomColumn.Width = 150;
            // 
            // nationaliteColumn
            // 
            nationaliteColumn.DataPropertyName = "nationalite";
            nationaliteColumn.HeaderText = "Nationalité";
            nationaliteColumn.Name = "nationalite";
            nationaliteColumn.ReadOnly = true;
            nationaliteColumn.Width = 170;
            // 
            // livresColumn
            // 
            livresColumn.DataPropertyName = "nombre_livres";
            livresColumn.HeaderText = "Livres";
            livresColumn.Name = "nombre_livres";
            livresColumn.ReadOnly = true;
            livresColumn.Width = 85;
            // 
            // modifierAction
            // 
            modifierAction.HeaderText = "Actions";
            modifierAction.Name = "modifierAction";
            modifierAction.ReadOnly = true;
            modifierAction.Text = "Modifier";
            modifierAction.UseColumnTextForButtonValue = true;
            modifierAction.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            modifierAction.Width = 120;
            // 
            // supprimerAction
            // 
            supprimerAction.HeaderText = "";
            supprimerAction.Name = "supprimerAction";
            supprimerAction.ReadOnly = true;
            supprimerAction.Text = "Supprimer";
            supprimerAction.UseColumnTextForButtonValue = true;
            supprimerAction.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            supprimerAction.Width = 120;
            // 
            // FormAuteur
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(1010, 750);
            Controls.Add(cardPanel);
            Controls.Add(ajouterButton);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(libraryLabel);
            MinimumSize = new Size(1026, 789);
            Name = "FormAuteur";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des auteurs";
            cardPanel.ResumeLayout(false);
            cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)auteursGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label libraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Button ajouterButton;
        private Panel cardPanel;
        private TextBox rechercheTextBox;
        private DataGridView auteursGrid;
        private DataGridViewTextBoxColumn idAuteurColumn;
        private DataGridViewTextBoxColumn nomColumn;
        private DataGridViewTextBoxColumn prenomColumn;
        private DataGridViewTextBoxColumn nationaliteColumn;
        private DataGridViewTextBoxColumn livresColumn;
        private DataGridViewButtonColumn modifierAction;
        private DataGridViewButtonColumn supprimerAction;
    }
}
