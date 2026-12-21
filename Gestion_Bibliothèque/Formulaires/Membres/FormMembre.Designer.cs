namespace mon_app
{
    partial class FormMembre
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
            titleLibraryLabel = new Label();
            titleLabel = new Label();
            descriptionLabel = new Label();
            ajouterButton = new Button();
            contentPanel = new Panel();
            rechercheTextBox = new TextBox();
            membresGrid = new DataGridView();
            historiqueAction = new DataGridViewButtonColumn();
            modifierAction = new DataGridViewButtonColumn();
            supprimerAction = new DataGridViewButtonColumn();
            contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)membresGrid).BeginInit();
            SuspendLayout();
            // 
            // titleLibraryLabel
            // 
            titleLibraryLabel.AutoSize = true;
            titleLibraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            titleLibraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            titleLibraryLabel.Location = new Point(30, 20);
            titleLibraryLabel.Name = "titleLibraryLabel";
            titleLibraryLabel.Size = new Size(405, 28);
            titleLibraryLabel.TabIndex = 0;
            titleLibraryLabel.Text = "B I B L I O T H È Q U E";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Georgia", 32F);
            titleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            titleLabel.Location = new Point(28, 48);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(639, 72);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Gestion des membres";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(30, 118);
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
            ajouterButton.Location = new Point(755, 86);
            ajouterButton.Name = "ajouterButton";
            ajouterButton.Size = new Size(245, 58);
            ajouterButton.TabIndex = 3;
            ajouterButton.Text = "+  Ajouter un membre";
            ajouterButton.UseVisualStyleBackColor = false;
            ajouterButton.Click += ajouterButton_Click;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.White;
            contentPanel.BorderStyle = BorderStyle.FixedSingle;
            contentPanel.Controls.Add(rechercheTextBox);
            contentPanel.Controls.Add(membresGrid);
            contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            contentPanel.Location = new Point(30, 180);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(970, 540);
            contentPanel.TabIndex = 4;
            // 
            // rechercheTextBox
            // 
            rechercheTextBox.Font = new Font("Segoe UI", 12F);
            rechercheTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rechercheTextBox.Location = new Point(21, 20);
            rechercheTextBox.Name = "rechercheTextBox";
            rechercheTextBox.PlaceholderText = "Rechercher...";
            rechercheTextBox.Size = new Size(920, 39);
            rechercheTextBox.TabIndex = 0;
            rechercheTextBox.TextChanged += rechercheTextBox_TextChanged;
            // 
            // membresGrid
            // 
            membresGrid.AllowUserToAddRows = false;
            membresGrid.AllowUserToDeleteRows = false;
            membresGrid.AllowUserToResizeColumns = false;
            membresGrid.AllowUserToResizeRows = false;
            membresGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            membresGrid.BackgroundColor = Color.White;
            membresGrid.BorderStyle = BorderStyle.None;
            membresGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            membresGrid.ColumnHeadersHeight = 60;
            membresGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            membresGrid.Columns.AddRange(new DataGridViewColumn[] { historiqueAction, modifierAction, supprimerAction });
            membresGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            membresGrid.Location = new Point(0, 90);
            membresGrid.MultiSelect = false;
            membresGrid.Name = "membresGrid";
            membresGrid.ReadOnly = true;
            membresGrid.RowHeadersVisible = false;
            membresGrid.RowHeadersWidth = 62;
            membresGrid.RowTemplate.Height = 62;
            membresGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            membresGrid.Size = new Size(968, 448);
            membresGrid.TabIndex = 1;
            membresGrid.CellContentClick += membresGrid_CellContentClick;
            // 
            // historiqueAction
            // 
            historiqueAction.HeaderText = "Actions";
            historiqueAction.MinimumWidth = 8;
            historiqueAction.Name = "historiqueAction";
            historiqueAction.ReadOnly = true;
            historiqueAction.Text = "Historique";
            historiqueAction.UseColumnTextForButtonValue = true;
            historiqueAction.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            historiqueAction.Width = 120;
            // 
            // modifierAction
            // 
            modifierAction.HeaderText = "";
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
            // FormMembre
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(1030, 750);
            Controls.Add(contentPanel);
            Controls.Add(ajouterButton);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(titleLibraryLabel);
            MinimumSize = new Size(1046, 789);
            Name = "FormMembre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des membres";
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)membresGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLibraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Button ajouterButton;
        private Panel contentPanel;
        private TextBox rechercheTextBox;
        private DataGridView membresGrid;
        private DataGridViewTextBoxColumn idMembreColumn;
        private DataGridViewTextBoxColumn nomColumn;
        private DataGridViewTextBoxColumn prenomColumn;
        private DataGridViewTextBoxColumn emailColumn;
        private DataGridViewTextBoxColumn dateInscriptionColumn;
        private DataGridViewButtonColumn historiqueAction;
        private DataGridViewButtonColumn modifierAction;
        private DataGridViewButtonColumn supprimerAction;
    }
}
