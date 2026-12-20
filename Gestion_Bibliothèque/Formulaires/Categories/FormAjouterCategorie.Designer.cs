namespace mon_app
{
    partial class FormAjouterCategorie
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
            libelleLabel = new Label();
            libelleTextBox = new TextBox();
            annulerButton = new Button();
            enregistrerButton = new Button();
            SuspendLayout();
            // 
            // headingLabel
            // 
            headingLabel.AutoSize = true;
            headingLabel.Font = new Font("Georgia", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headingLabel.ForeColor = Color.FromArgb(36, 63, 54);
            headingLabel.Location = new Point(40, 35);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(447, 60);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Ajouter une fiche";
            // 
            // libelleLabel
            // 
            libelleLabel.AutoSize = true;
            libelleLabel.Font = new Font("Segoe UI", 11F);
            libelleLabel.ForeColor = Color.FromArgb(70, 77, 73);
            libelleLabel.Location = new Point(40, 130);
            libelleLabel.Name = "libelleLabel";
            libelleLabel.Size = new Size(80, 30);
            libelleLabel.TabIndex = 1;
            libelleLabel.Text = "Libellé";
            // 
            // libelleTextBox
            // 
            libelleTextBox.Font = new Font("Segoe UI", 12F);
            libelleTextBox.Location = new Point(40, 165);
            libelleTextBox.Name = "libelleTextBox";
            libelleTextBox.Size = new Size(860, 39);
            libelleTextBox.TabIndex = 2;
            // 
            // annulerButton
            // 
            annulerButton.DialogResult = DialogResult.Cancel;
            annulerButton.FlatAppearance.BorderColor = Color.FromArgb(218, 210, 196);
            annulerButton.FlatStyle = FlatStyle.Flat;
            annulerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            annulerButton.ForeColor = Color.FromArgb(55, 60, 56);
            annulerButton.Location = new Point(650, 255);
            annulerButton.Name = "annulerButton";
            annulerButton.Size = new Size(130, 58);
            annulerButton.TabIndex = 3;
            annulerButton.Text = "Annuler";
            annulerButton.UseVisualStyleBackColor = true;
            // 
            // enregistrerButton
            // 
            enregistrerButton.BackColor = Color.FromArgb(36, 63, 54);
            enregistrerButton.FlatAppearance.BorderSize = 0;
            enregistrerButton.FlatStyle = FlatStyle.Flat;
            enregistrerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            enregistrerButton.ForeColor = Color.White;
            enregistrerButton.Location = new Point(800, 255);
            enregistrerButton.Name = "enregistrerButton";
            enregistrerButton.Size = new Size(130, 58);
            enregistrerButton.TabIndex = 4;
            enregistrerButton.Text = "Enregistrer";
            enregistrerButton.UseVisualStyleBackColor = false;
            enregistrerButton.Click += enregistrerButton_Click;
            // 
            // FormAjouterCategorie
            // 
            AcceptButton = enregistrerButton;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = annulerButton;
            ClientSize = new Size(980, 360);
            Controls.Add(enregistrerButton);
            Controls.Add(annulerButton);
            Controls.Add(libelleTextBox);
            Controls.Add(libelleLabel);
            Controls.Add(headingLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAjouterCategorie";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajouter une catégorie";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headingLabel;
        private Label libelleLabel;
        private TextBox libelleTextBox;
        private Button annulerButton;
        private Button enregistrerButton;
    }
}
