namespace mon_app
{
    partial class FormRetourLivre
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
            cardPanel = new Panel();
            formTitleLabel = new Label();
            instructionLabel = new Label();
            empruntLabel = new Label();
            empruntComboBox = new ComboBox();
            confirmerButton = new Button();
            cardPanel.SuspendLayout();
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
            titleLabel.Size = new Size(620, 60);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Retour d’un livre";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(30, 118);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(500, 28);
            descriptionLabel.TabIndex = 2;
            descriptionLabel.Text = "Gérez la circulation des livres de la bibliothèque.";
            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Controls.Add(formTitleLabel);
            cardPanel.Controls.Add(instructionLabel);
            cardPanel.Controls.Add(empruntLabel);
            cardPanel.Controls.Add(empruntComboBox);
            cardPanel.Controls.Add(confirmerButton);
            cardPanel.Location = new Point(30, 180);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(950, 370);
            cardPanel.TabIndex = 3;
            // 
            // formTitleLabel
            // 
            formTitleLabel.AutoSize = true;
            formTitleLabel.Font = new Font("Georgia", 24F);
            formTitleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            formTitleLabel.Location = new Point(30, 25);
            formTitleLabel.Name = "formTitleLabel";
            formTitleLabel.Size = new Size(450, 54);
            formTitleLabel.TabIndex = 0;
            formTitleLabel.Text = "Enregistrer un retour";
            // 
            // instructionLabel
            // 
            instructionLabel.AutoSize = true;
            instructionLabel.Font = new Font("Segoe UI", 12F);
            instructionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            instructionLabel.Location = new Point(30, 85);
            instructionLabel.Name = "instructionLabel";
            instructionLabel.Size = new Size(550, 28);
            instructionLabel.TabIndex = 1;
            instructionLabel.Text = "Sélectionnez un emprunt actif pour vérifier les informations.";
            // 
            // empruntLabel
            // 
            empruntLabel.AutoSize = true;
            empruntLabel.Font = new Font("Segoe UI", 11F);
            empruntLabel.ForeColor = Color.FromArgb(45, 50, 47);
            empruntLabel.Location = new Point(30, 150);
            empruntLabel.Name = "empruntLabel";
            empruntLabel.Size = new Size(130, 30);
            empruntLabel.TabIndex = 2;
            empruntLabel.Text = "Emprunt actif";
            // 
            // empruntComboBox
            // 
            empruntComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            empruntComboBox.Font = new Font("Segoe UI", 12F);
            empruntComboBox.FormattingEnabled = true;
            empruntComboBox.Location = new Point(30, 185);
            empruntComboBox.Name = "empruntComboBox";
            empruntComboBox.Size = new Size(885, 40);
            empruntComboBox.TabIndex = 3;
            // 
            // confirmerButton
            // 
            confirmerButton.BackColor = Color.FromArgb(36, 63, 54);
            confirmerButton.FlatAppearance.BorderSize = 0;
            confirmerButton.FlatStyle = FlatStyle.Flat;
            confirmerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            confirmerButton.ForeColor = Color.White;
            confirmerButton.Location = new Point(30, 275);
            confirmerButton.Name = "confirmerButton";
            confirmerButton.Size = new Size(235, 58);
            confirmerButton.TabIndex = 4;
            confirmerButton.Text = "Confirmer le retour";
            confirmerButton.UseVisualStyleBackColor = false;
            confirmerButton.Click += confirmerButton_Click;
            // 
            // FormRetourLivre
            // 
            AcceptButton = confirmerButton;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(1010, 600);
            Controls.Add(cardPanel);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(libraryLabel);
            MinimumSize = new Size(1026, 639);
            Name = "FormRetourLivre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Retour d’un livre";
            cardPanel.ResumeLayout(false);
            cardPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label libraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Panel cardPanel;
        private Label formTitleLabel;
        private Label instructionLabel;
        private Label empruntLabel;
        private ComboBox empruntComboBox;
        private Button confirmerButton;
    }
}
