namespace mon_app
{
    partial class FormEnregistrerEmprunt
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
            durationLabel = new Label();
            membreLabel = new Label();
            livreLabel = new Label();
            dateEmpruntLabel = new Label();
            dateRetourLabel = new Label();
            membreComboBox = new ComboBox();
            livreComboBox = new ComboBox();
            dateEmpruntPicker = new DateTimePicker();
            dateRetourPicker = new DateTimePicker();
            confirmerButton = new Button();
            cardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // libraryLabel
            // 
            libraryLabel.AutoSize = true;
            libraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            libraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            libraryLabel.Location = new Point(49, 20);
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
            titleLabel.Size = new Size(704, 72);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Enregistrer un emprunt";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(30, 135);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(530, 32);
            descriptionLabel.TabIndex = 2;
            descriptionLabel.Text = "Gérez la circulation des livres de la bibliothèque.";
            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Controls.Add(formTitleLabel);
            cardPanel.Controls.Add(durationLabel);
            cardPanel.Controls.Add(membreLabel);
            cardPanel.Controls.Add(livreLabel);
            cardPanel.Controls.Add(dateEmpruntLabel);
            cardPanel.Controls.Add(dateRetourLabel);
            cardPanel.Controls.Add(membreComboBox);
            cardPanel.Controls.Add(livreComboBox);
            cardPanel.Controls.Add(dateEmpruntPicker);
            cardPanel.Controls.Add(dateRetourPicker);
            cardPanel.Controls.Add(confirmerButton);
            cardPanel.Location = new Point(30, 180);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(950, 475);
            cardPanel.TabIndex = 3;
            // 
            // formTitleLabel
            // 
            formTitleLabel.AutoSize = true;
            formTitleLabel.Font = new Font("Georgia", 24F);
            formTitleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            formTitleLabel.Location = new Point(30, 24);
            formTitleLabel.Name = "formTitleLabel";
            formTitleLabel.Size = new Size(373, 56);
            formTitleLabel.TabIndex = 0;
            formTitleLabel.Text = "Nouvel emprunt";
            // 
            // durationLabel
            // 
            durationLabel.AutoSize = true;
            durationLabel.Font = new Font("Segoe UI", 12F);
            durationLabel.ForeColor = Color.FromArgb(70, 77, 73);
            durationLabel.Location = new Point(33, 91);
            durationLabel.Name = "durationLabel";
            durationLabel.Size = new Size(371, 32);
            durationLabel.TabIndex = 1;
            durationLabel.Text = "Durée standard de prêt : 14 jours.";
            // 
            // membreLabel
            // 
            membreLabel.AutoSize = true;
            membreLabel.Font = new Font("Segoe UI", 11F);
            membreLabel.ForeColor = Color.FromArgb(45, 50, 47);
            membreLabel.Location = new Point(32, 145);
            membreLabel.Name = "membreLabel";
            membreLabel.Size = new Size(97, 30);
            membreLabel.TabIndex = 2;
            membreLabel.Text = "Membre";
            // 
            // livreLabel
            // 
            livreLabel.AutoSize = true;
            livreLabel.Font = new Font("Segoe UI", 11F);
            livreLabel.ForeColor = Color.FromArgb(45, 50, 47);
            livreLabel.Location = new Point(495, 145);
            livreLabel.Name = "livreLabel";
            livreLabel.Size = new Size(59, 30);
            livreLabel.TabIndex = 3;
            livreLabel.Text = "Livre";
            // 
            // dateEmpruntLabel
            // 
            dateEmpruntLabel.AutoSize = true;
            dateEmpruntLabel.Font = new Font("Segoe UI", 11F);
            dateEmpruntLabel.ForeColor = Color.FromArgb(45, 50, 47);
            dateEmpruntLabel.Location = new Point(32, 260);
            dateEmpruntLabel.Name = "dateEmpruntLabel";
            dateEmpruntLabel.Size = new Size(165, 30);
            dateEmpruntLabel.TabIndex = 4;
            dateEmpruntLabel.Text = "Date d’emprunt";
            // 
            // dateRetourLabel
            // 
            dateRetourLabel.AutoSize = true;
            dateRetourLabel.Font = new Font("Segoe UI", 11F);
            dateRetourLabel.ForeColor = Color.FromArgb(45, 50, 47);
            dateRetourLabel.Location = new Point(495, 260);
            dateRetourLabel.Name = "dateRetourLabel";
            dateRetourLabel.Size = new Size(139, 30);
            dateRetourLabel.TabIndex = 5;
            dateRetourLabel.Text = "Retour prévu";
            // 
            // membreComboBox
            // 
            membreComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            membreComboBox.Font = new Font("Segoe UI", 12F);
            membreComboBox.FormattingEnabled = true;
            membreComboBox.Location = new Point(32, 180);
            membreComboBox.Name = "membreComboBox";
            membreComboBox.Size = new Size(420, 40);
            membreComboBox.TabIndex = 6;
            // 
            // livreComboBox
            // 
            livreComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            livreComboBox.Font = new Font("Segoe UI", 12F);
            livreComboBox.FormattingEnabled = true;
            livreComboBox.Location = new Point(495, 180);
            livreComboBox.Name = "livreComboBox";
            livreComboBox.Size = new Size(420, 40);
            livreComboBox.TabIndex = 7;
            // 
            // dateEmpruntPicker
            // 
            dateEmpruntPicker.CustomFormat = "dd/MM/yyyy";
            dateEmpruntPicker.Font = new Font("Segoe UI", 11F);
            dateEmpruntPicker.Format = DateTimePickerFormat.Custom;
            dateEmpruntPicker.Location = new Point(32, 295);
            dateEmpruntPicker.Name = "dateEmpruntPicker";
            dateEmpruntPicker.Size = new Size(420, 37);
            dateEmpruntPicker.TabIndex = 8;
            dateEmpruntPicker.ValueChanged += dateEmpruntPicker_ValueChanged;
            // 
            // dateRetourPicker
            // 
            dateRetourPicker.CustomFormat = "dd/MM/yyyy";
            dateRetourPicker.Font = new Font("Segoe UI", 11F);
            dateRetourPicker.Format = DateTimePickerFormat.Custom;
            dateRetourPicker.Location = new Point(495, 295);
            dateRetourPicker.Name = "dateRetourPicker";
            dateRetourPicker.Size = new Size(420, 37);
            dateRetourPicker.TabIndex = 9;
            // 
            // confirmerButton
            // 
            confirmerButton.BackColor = Color.FromArgb(36, 63, 54);
            confirmerButton.FlatAppearance.BorderSize = 0;
            confirmerButton.FlatStyle = FlatStyle.Flat;
            confirmerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            confirmerButton.ForeColor = Color.White;
            confirmerButton.Location = new Point(32, 375);
            confirmerButton.Name = "confirmerButton";
            confirmerButton.Size = new Size(260, 55);
            confirmerButton.TabIndex = 10;
            confirmerButton.Text = "Confirmer l’emprunt";
            confirmerButton.UseVisualStyleBackColor = false;
            confirmerButton.Click += confirmerButton_Click;
            // 
            // FormEnregistrerEmprunt
            // 
            AcceptButton = confirmerButton;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(1010, 700);
            Controls.Add(cardPanel);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(libraryLabel);
            MinimumSize = new Size(1026, 739);
            Name = "FormEnregistrerEmprunt";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enregistrer un emprunt";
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
        private Label durationLabel;
        private Label membreLabel;
        private Label livreLabel;
        private Label dateEmpruntLabel;
        private Label dateRetourLabel;
        private ComboBox membreComboBox;
        private ComboBox livreComboBox;
        private DateTimePicker dateEmpruntPicker;
        private DateTimePicker dateRetourPicker;
        private Button confirmerButton;
    }
}
