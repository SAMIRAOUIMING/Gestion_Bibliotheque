namespace mon_app
{
    partial class FormCategorie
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
            contentPanel = new Panel();
            rechercheTextBox = new TextBox();
            categoriesGrid = new DataGridView();
            modifierAction = new DataGridViewButtonColumn();
            supprimerAction = new DataGridViewButtonColumn();
            contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesGrid).BeginInit();
            SuspendLayout();
            // 
            // libraryLabel
            // 
            libraryLabel.AutoSize = true;
            libraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            libraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            libraryLabel.Location = new Point(30, 20);
            libraryLabel.Name = "libraryLabel";
            libraryLabel.Size = new Size(405, 28);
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
            titleLabel.Size = new Size(661, 72);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Gestion des catégories";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(40, 132);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(601, 32);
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
            ajouterButton.Location = new Point(700, 86);
            ajouterButton.Name = "ajouterButton";
            ajouterButton.Size = new Size(280, 58);
            ajouterButton.TabIndex = 3;
            ajouterButton.Text = "+  Ajouter une catégorie";
            ajouterButton.UseVisualStyleBackColor = false;
            ajouterButton.Click += ajouterButton_Click;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.White;
            contentPanel.BorderStyle = BorderStyle.FixedSingle;
            contentPanel.Controls.Add(rechercheTextBox);
            contentPanel.Controls.Add(categoriesGrid);
            contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            contentPanel.Location = new Point(30, 180);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(950, 540);
            contentPanel.TabIndex = 4;
            // 
            // rechercheTextBox
            // 
            rechercheTextBox.Font = new Font("Segoe UI", 12F);
            rechercheTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rechercheTextBox.Location = new Point(24, 22);
            rechercheTextBox.Name = "rechercheTextBox";
            rechercheTextBox.PlaceholderText = "Rechercher...";
            rechercheTextBox.Size = new Size(900, 39);
            rechercheTextBox.TabIndex = 0;
            rechercheTextBox.TextChanged += rechercheTextBox_TextChanged;
            // 
            // categoriesGrid
            // 
            categoriesGrid.AllowUserToAddRows = false;
            categoriesGrid.AllowUserToDeleteRows = false;
            categoriesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            categoriesGrid.BackgroundColor = Color.White;
            categoriesGrid.BorderStyle = BorderStyle.None;
            categoriesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            categoriesGrid.ColumnHeadersHeight = 48;
            categoriesGrid.Columns.AddRange(new DataGridViewColumn[] { modifierAction, supprimerAction });
            categoriesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            categoriesGrid.Location = new Point(0, 90);
            categoriesGrid.MultiSelect = false;
            categoriesGrid.Name = "categoriesGrid";
            categoriesGrid.ReadOnly = true;
            categoriesGrid.RowHeadersVisible = false;
            categoriesGrid.RowHeadersWidth = 62;
            categoriesGrid.RowTemplate.Height = 62;
            categoriesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            categoriesGrid.Size = new Size(948, 448);
            categoriesGrid.TabIndex = 1;
            categoriesGrid.CellContentClick += categoriesGrid_CellContentClick;
            // 
            // modifierAction
            // 
            modifierAction.HeaderText = "Actions";
            modifierAction.MinimumWidth = 8;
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
            supprimerAction.MinimumWidth = 8;
            supprimerAction.Name = "supprimerAction";
            supprimerAction.ReadOnly = true;
            supprimerAction.Text = "Supprimer";
            supprimerAction.UseColumnTextForButtonValue = true;
            supprimerAction.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            supprimerAction.Width = 120;
            // 
            // FormCategorie
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(1010, 750);
            Controls.Add(contentPanel);
            Controls.Add(ajouterButton);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(libraryLabel);
            MinimumSize = new Size(1026, 789);
            Name = "FormCategorie";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des catégories";
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label libraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Button ajouterButton;
        private Panel contentPanel;
        private TextBox rechercheTextBox;
        private DataGridView categoriesGrid;
        private DataGridViewTextBoxColumn idCategorieColumn;
        private DataGridViewTextBoxColumn libelleColumn;
        private DataGridViewButtonColumn modifierAction;
        private DataGridViewButtonColumn supprimerAction;
    }
}
