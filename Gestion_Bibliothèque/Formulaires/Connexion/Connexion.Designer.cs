namespace mon_app
{
    partial class Connexion
    {
        private System.ComponentModel.IContainer components = null;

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

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textpassword = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            Bibliothèque = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("SimSun", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(68, 104);
            label1.Name = "label1";
            label1.Size = new Size(130, 20);
            label1.TabIndex = 0;
            label1.Text = "Identifiant";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("SimSun", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(68, 213);
            label2.Name = "label2";
            label2.Size = new Size(141, 20);
            label2.TabIndex = 1;
            label2.Text = "Mot de passe";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(68, 146);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(273, 31);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textpassword
            // 
            textpassword.Location = new Point(68, 248);
            textpassword.Name = "textpassword";
            textpassword.Size = new Size(273, 31);
            textpassword.TabIndex = 3;
            textpassword.TextChanged += textBox2_TextChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Bibliothèque);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textpassword);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(244, 36);
            panel1.Name = "panel1";
            panel1.Size = new Size(436, 377);
            panel1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(68, 71);
            label3.Name = "label3";
            label3.Size = new Size(293, 25);
            label3.TabIndex = 6;
            label3.Text = "Accès à la session de démonstration";
            // 
            // Bibliothèque
            // 
            Bibliothèque.AutoSize = true;
            Bibliothèque.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Bibliothèque.ForeColor = Color.FromArgb(0, 64, 0);
            Bibliothèque.Location = new Point(68, 32);
            Bibliothèque.Name = "Bibliothèque";
            Bibliothèque.Size = new Size(159, 64);
            Bibliothèque.TabIndex = 5;
            Bibliothèque.Text = "Bibliothèque\r\n\r\n";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 64, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(125, 315);
            button1.Name = "button1";
            button1.Size = new Size(163, 34);
            button1.TabIndex = 4;
            button1.Text = "Se connecter";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Connexion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 0);
            ClientSize = new Size(924, 450);
            Controls.Add(panel1);
            Name = "Connexion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connexion";
            SizeChanged += Connexion_SizeChanged;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textpassword;
        private Panel panel1;
        private Button button1;
        private Label Bibliothèque;
        private Label label3;
    }
}