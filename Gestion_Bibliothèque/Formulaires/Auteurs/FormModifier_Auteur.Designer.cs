namespace mon_app
{
    partial class FormModifier_Auteur
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            headingLabel = new Label();
            this.label1 = new Label();
            this.prenom = new Label();
            this.Nationalite = new Label();
            this.textBox1 = new TextBox();
            this.textBox2 = new TextBox();
            this.textBox3 = new TextBox();
            this.Modifier = new Button();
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
            headingLabel.Text = "Ajouter une fiche";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 11F);
            this.label1.Location = new Point(40, 105);
            this.label1.Name = "label1";
            this.label1.Size = new Size(70, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nom";
            // 
            // prenom
            // 
            this.prenom.AutoSize = true;
            this.prenom.Font = new Font("Segoe UI", 11F);
            this.prenom.Location = new Point(40, 205);
            this.prenom.Name = "prenom";
            this.prenom.Size = new Size(90, 30);
            this.prenom.TabIndex = 1;
            this.prenom.Text = "Prénom";
            // 
            // Nationalite
            // 
            this.Nationalite.AutoSize = true;
            this.Nationalite.Font = new Font("Segoe UI", 11F);
            this.Nationalite.Location = new Point(40, 305);
            this.Nationalite.Name = "Nationalite";
            this.Nationalite.Size = new Size(120, 30);
            this.Nationalite.TabIndex = 2;
            this.Nationalite.Text = "Nationalité";
            // 
            // textBox1
            // 
            this.textBox1.Font = new Font("Segoe UI", 11F);
            this.textBox1.Location = new Point(40, 134);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(860, 37);
            this.textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            this.textBox2.Font = new Font("Segoe UI", 11F);
            this.textBox2.Location = new Point(40, 234);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Size(860, 37);
            this.textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            this.textBox3.Font = new Font("Segoe UI", 11F);
            this.textBox3.Location = new Point(40, 334);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new Size(860, 37);
            this.textBox3.TabIndex = 6;
            // 
            // Modifier
            // 
            this.Modifier.BackColor = Color.FromArgb(36, 63, 54);
            this.Modifier.FlatAppearance.BorderSize = 0;
            this.Modifier.FlatStyle = FlatStyle.Flat;
            this.Modifier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.Modifier.ForeColor = Color.White;
            this.Modifier.Location = new Point(770, 430);
            this.Modifier.Name = "Modifier";
            this.Modifier.Size = new Size(130, 52);
            this.Modifier.TabIndex = 7;
            this.Modifier.Text = "Modifier";
            this.Modifier.UseVisualStyleBackColor = false;
            this.Modifier.Click += Modifier_Click;
            // 
            // FormModifier_Auteur
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(940, 520);
            Controls.Add(this.Modifier);
            Controls.Add(this.textBox3);
            Controls.Add(this.textBox2);
            Controls.Add(this.textBox1);
            Controls.Add(this.Nationalite);
            Controls.Add(this.prenom);
            Controls.Add(this.label1);
            Controls.Add(headingLabel);
            AcceptButton = this.Modifier;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModifier_Auteur";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajouter un auteur";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headingLabel;
        private Label label1;
        private Label prenom;
        private Label Nationalite;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button Modifier;
    }
}