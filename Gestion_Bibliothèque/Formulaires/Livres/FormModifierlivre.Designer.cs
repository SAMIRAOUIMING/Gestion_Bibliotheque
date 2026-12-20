namespace mon_app
{
    partial class FormModifierlivre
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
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
            headingLabel.Text = "Modifier une fiche";
            headingLabel.Click += headingLabel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(40, 105);
            label1.Name = "label1";
            label1.Size = new Size(57, 30);
            label1.TabIndex = 1;
            label1.Text = "Titre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(40, 197);
            label2.Name = "label2";
            label2.Size = new Size(78, 30);
            label2.TabIndex = 2;
            label2.Text = "Auteur";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(40, 289);
            label3.Name = "label3";
            label3.Size = new Size(108, 30);
            label3.TabIndex = 3;
            label3.Text = "Catégorie";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(40, 381);
            label4.Name = "label4";
            label4.Size = new Size(75, 30);
            label4.TabIndex = 4;
            label4.Text = "Année";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(40, 473);
            label5.Name = "label5";
            label5.Size = new Size(48, 30);
            label5.TabIndex = 5;
            label5.Text = "Prix";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(40, 565);
            label6.Name = "label6";
            label6.Size = new Size(128, 30);
            label6.TabIndex = 6;
            label6.Text = "Exemplaires";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Location = new Point(40, 134);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(860, 37);
            textBox1.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.Location = new Point(40, 226);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(860, 38);
            comboBox1.TabIndex = 8;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 11F);
            comboBox2.Location = new Point(40, 318);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(860, 38);
            comboBox2.TabIndex = 9;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 11F);
            textBox4.Location = new Point(40, 410);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(860, 37);
            textBox4.TabIndex = 10;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 11F);
            textBox5.Location = new Point(40, 502);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(860, 37);
            textBox5.TabIndex = 11;
            // 
            // textBox6
            // 
            textBox6.Font = new Font("Segoe UI", 11F);
            textBox6.Location = new Point(40, 594);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(860, 37);
            textBox6.TabIndex = 12;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.BackColor = Color.FromArgb(36, 63, 54);
            btnEnregistrer.FlatAppearance.BorderSize = 0;
            btnEnregistrer.FlatStyle = FlatStyle.Flat;
            btnEnregistrer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEnregistrer.ForeColor = Color.White;
            btnEnregistrer.Location = new Point(770, 670);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(130, 52);
            btnEnregistrer.TabIndex = 14;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = false;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.DialogResult = DialogResult.Cancel;
            btnAnnuler.Font = new Font("Segoe UI", 10F);
            btnAnnuler.Location = new Point(620, 670);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(130, 52);
            btnAnnuler.TabIndex = 13;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // FormModifierlivre
            // 
            AcceptButton = btnEnregistrer;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnAnnuler;
            ClientSize = new Size(940, 750);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(headingLabel);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModifierlivre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajouter une fiche";
            Load += FormModifierlivre_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headingLabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}