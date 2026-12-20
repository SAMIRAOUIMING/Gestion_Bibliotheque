namespace mon_app
{
    partial class FormAjouterLivre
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
            headingLabel = new Label();
            titreLabel = new Label();
            auteurLabel = new Label();
            categorieLabel = new Label();
            anneeLabel = new Label();
            prixLabel = new Label();
            exemplairesLabel = new Label();
            titreTextBox = new TextBox();
            auteurComboBox = new ComboBox();
            categorieComboBox = new ComboBox();
            anneeTextBox = new TextBox();
            prixTextBox = new TextBox();
            exemplairesTextBox = new TextBox();
            ajouterButton = new Button();
            annulerButton = new Button();
            SuspendLayout();
            // 
            // headingLabel
            // 
            headingLabel.AutoSize = true;
            headingLabel.Font = new Font("Georgia", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headingLabel.ForeColor = Color.FromArgb(36, 63, 54);
            headingLabel.Location = new Point(40, 24);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(447, 60);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Ajouter un livre";
            // 
            // titreLabel
            // 
            titreLabel.AutoSize = true;
            titreLabel.Font = new Font("Segoe UI", 11F);
            titreLabel.Location = new Point(40, 105);
            titreLabel.Name = "titreLabel";
            titreLabel.Size = new Size(57, 30);
            titreLabel.TabIndex = 1;
            titreLabel.Text = "Titre";
            // 
            // auteurLabel
            // 
            auteurLabel.AutoSize = true;
            auteurLabel.Font = new Font("Segoe UI", 11F);
            auteurLabel.Location = new Point(40, 197);
            auteurLabel.Name = "auteurLabel";
            auteurLabel.Size = new Size(78, 30);
            auteurLabel.TabIndex = 2;
            auteurLabel.Text = "Auteur";
            // 
            // categorieLabel
            // 
            categorieLabel.AutoSize = true;
            categorieLabel.Font = new Font("Segoe UI", 11F);
            categorieLabel.Location = new Point(40, 289);
            categorieLabel.Name = "categorieLabel";
            categorieLabel.Size = new Size(108, 30);
            categorieLabel.TabIndex = 3;
            categorieLabel.Text = "Catégorie";
            // 
            // anneeLabel
            // 
            anneeLabel.AutoSize = true;
            anneeLabel.Font = new Font("Segoe UI", 11F);
            anneeLabel.Location = new Point(40, 381);
            anneeLabel.Name = "anneeLabel";
            anneeLabel.Size = new Size(75, 30);
            anneeLabel.TabIndex = 4;
            anneeLabel.Text = "Année";
            // 
            // prixLabel
            // 
            prixLabel.AutoSize = true;
            prixLabel.Font = new Font("Segoe UI", 11F);
            prixLabel.Location = new Point(40, 473);
            prixLabel.Name = "prixLabel";
            prixLabel.Size = new Size(48, 30);
            prixLabel.TabIndex = 5;
            prixLabel.Text = "Prix";
            // 
            // exemplairesLabel
            // 
            exemplairesLabel.AutoSize = true;
            exemplairesLabel.Font = new Font("Segoe UI", 11F);
            exemplairesLabel.Location = new Point(40, 565);
            exemplairesLabel.Name = "exemplairesLabel";
            exemplairesLabel.Size = new Size(128, 30);
            exemplairesLabel.TabIndex = 6;
            exemplairesLabel.Text = "Exemplaires";
            // 
            // titreTextBox
            // 
            titreTextBox.Font = new Font("Segoe UI", 11F);
            titreTextBox.Location = new Point(40, 134);
            titreTextBox.Name = "titreTextBox";
            titreTextBox.Size = new Size(860, 37);
            titreTextBox.TabIndex = 7;
            // 
            // auteurComboBox
            // 
            auteurComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            auteurComboBox.Font = new Font("Segoe UI", 11F);
            auteurComboBox.Location = new Point(40, 226);
            auteurComboBox.Name = "auteurComboBox";
            auteurComboBox.Size = new Size(860, 38);
            auteurComboBox.TabIndex = 8;
            // 
            // categorieComboBox
            // 
            categorieComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categorieComboBox.Font = new Font("Segoe UI", 11F);
            categorieComboBox.Location = new Point(40, 318);
            categorieComboBox.Name = "categorieComboBox";
            categorieComboBox.Size = new Size(860, 38);
            categorieComboBox.TabIndex = 9;
            // 
            // anneeTextBox
            // 
            anneeTextBox.Font = new Font("Segoe UI", 11F);
            anneeTextBox.Location = new Point(40, 410);
            anneeTextBox.Name = "anneeTextBox";
            anneeTextBox.Size = new Size(860, 37);
            anneeTextBox.TabIndex = 10;
            // 
            // prixTextBox
            // 
            prixTextBox.Font = new Font("Segoe UI", 11F);
            prixTextBox.Location = new Point(40, 502);
            prixTextBox.Name = "prixTextBox";
            prixTextBox.Size = new Size(860, 37);
            prixTextBox.TabIndex = 11;
            // 
            // exemplairesTextBox
            // 
            exemplairesTextBox.Font = new Font("Segoe UI", 11F);
            exemplairesTextBox.Location = new Point(40, 594);
            exemplairesTextBox.Name = "exemplairesTextBox";
            exemplairesTextBox.Size = new Size(860, 37);
            exemplairesTextBox.TabIndex = 12;
            // 
            // ajouterButton
            // 
            ajouterButton.BackColor = Color.FromArgb(36, 63, 54);
            ajouterButton.FlatAppearance.BorderSize = 0;
            ajouterButton.FlatStyle = FlatStyle.Flat;
            ajouterButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ajouterButton.ForeColor = Color.White;
            ajouterButton.Location = new Point(770, 670);
            ajouterButton.Name = "ajouterButton";
            ajouterButton.Size = new Size(130, 52);
            ajouterButton.TabIndex = 14;
            ajouterButton.Text = "Ajouter";
            ajouterButton.UseVisualStyleBackColor = false;
            ajouterButton.Click += ajouterButton_Click;
            // 
            // annulerButton
            // 
            annulerButton.DialogResult = DialogResult.Cancel;
            annulerButton.Font = new Font("Segoe UI", 10F);
            annulerButton.Location = new Point(620, 670);
            annulerButton.Name = "annulerButton";
            annulerButton.Size = new Size(130, 52);
            annulerButton.TabIndex = 13;
            annulerButton.Text = "Annuler";
            annulerButton.UseVisualStyleBackColor = true;
            // 
            // FormAjouterLivre
            // 
            AcceptButton = ajouterButton;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = annulerButton;
            ClientSize = new Size(940, 750);
            Controls.Add(annulerButton);
            Controls.Add(ajouterButton);
            Controls.Add(exemplairesTextBox);
            Controls.Add(prixTextBox);
            Controls.Add(anneeTextBox);
            Controls.Add(categorieComboBox);
            Controls.Add(auteurComboBox);
            Controls.Add(titreTextBox);
            Controls.Add(headingLabel);
            Controls.Add(exemplairesLabel);
            Controls.Add(prixLabel);
            Controls.Add(anneeLabel);
            Controls.Add(categorieLabel);
            Controls.Add(auteurLabel);
            Controls.Add(titreLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAjouterLivre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajouter un livre";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headingLabel;
        private Label titreLabel;
        private Label auteurLabel;
        private Label categorieLabel;
        private Label anneeLabel;
        private Label prixLabel;
        private Label exemplairesLabel;
        private TextBox titreTextBox;
        private ComboBox auteurComboBox;
        private ComboBox categorieComboBox;
        private TextBox anneeTextBox;
        private TextBox prixTextBox;
        private TextBox exemplairesTextBox;
        private Button ajouterButton;
        private Button annulerButton;
    }
}
