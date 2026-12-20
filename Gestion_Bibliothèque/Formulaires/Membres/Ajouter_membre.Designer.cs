namespace mon_app
{
    partial class Ajouter_membre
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
            nom = new Label();
            prenom = new Label();
            textnom = new TextBox();
            textprenom = new TextBox();
            email = new Label();
            textemail = new TextBox();
            date = new Label();
            dateInscription = new DateTimePicker();
            pictureAdd = new PictureBox();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureAdd).BeginInit();
            SuspendLayout();
            // 
            // nom
            // 
            nom.AutoSize = true;
            nom.Font = new Font("Segoe UI", 11F);
            nom.Location = new Point(30, 95);
            nom.Name = "nom";
            nom.Size = new Size(70, 30);
            nom.TabIndex = 0;
            nom.Text = "Nom";
            // 
            // prenom
            // 
            prenom.AutoSize = true;
            prenom.Font = new Font("Segoe UI", 11F);
            prenom.Location = new Point(30, 205);
            prenom.Name = "prenom";
            prenom.Size = new Size(90, 30);
            prenom.TabIndex = 1;
            prenom.Text = "Prénom";
            // 
            // textnom
            // 
            textnom.BackColor = SystemColors.ButtonHighlight;
            textnom.Font = new Font("Segoe UI", 11F);
            textnom.Location = new Point(30, 125);
            textnom.Name = "textnom";
            textnom.Size = new Size(860, 37);
            textnom.TabIndex = 2;
            // 
            // textprenom
            // 
            textprenom.Font = new Font("Segoe UI", 11F);
            textprenom.Location = new Point(30, 235);
            textprenom.Name = "textprenom";
            textprenom.Size = new Size(860, 37);
            textprenom.TabIndex = 3;
            // 
            // email
            // 
            email.AutoSize = true;
            email.Font = new Font("Segoe UI", 11F);
            email.Location = new Point(30, 315);
            email.Name = "email";
            email.Size = new Size(80, 30);
            email.TabIndex = 4;
            email.Text = "Email";
            // 
            // textemail
            // 
            textemail.Font = new Font("Segoe UI", 11F);
            textemail.Location = new Point(30, 345);
            textemail.Name = "textemail";
            textemail.Size = new Size(860, 37);
            textemail.TabIndex = 5;
            // 
            // date
            // 
            date.AutoSize = true;
            date.Font = new Font("Segoe UI", 11F);
            date.Location = new Point(30, 425);
            date.Name = "date";
            date.Size = new Size(220, 30);
            date.TabIndex = 6;
            date.Text = "Date d’inscription";
            // 
            // dateInscription
            // 
            dateInscription.Font = new Font("Segoe UI", 11F);
            dateInscription.Format = DateTimePickerFormat.Custom;
            dateInscription.CustomFormat = "dd/MM/yyyy";
            dateInscription.Location = new Point(30, 455);
            dateInscription.Name = "dateInscription";
            dateInscription.Size = new Size(860, 37);
            dateInscription.TabIndex = 7;
            // 
            // pictureAdd
            // 
            pictureAdd.Visible = false;
            pictureAdd.BackColor = Color.White;
            pictureAdd.Image = global::Gestion_Bibliothèque.Properties.Resources.ajouter;
            pictureAdd.Location = new Point(-3, 0);
            pictureAdd.Name = "pictureAdd";
            pictureAdd.Size = new Size(1, 1);
            pictureAdd.SizeMode = PictureBoxSizeMode.Zoom;
            pictureAdd.TabIndex = 8;
            pictureAdd.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(36, 63, 54);
            label4.Location = new Point(30, 20);
            label4.Name = "label4";
            label4.Size = new Size(420, 60);
            label4.TabIndex = 9;
            label4.Text = "Ajouter une fiche";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(36, 63, 54);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(760, 535);
            button1.Name = "button1";
            button1.Size = new Size(130, 48);
            button1.TabIndex = 10;
            button1.Text = "Ajouter";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Location = new Point(610, 535);
            button2.Name = "button2";
            button2.Size = new Size(130, 48);
            button2.TabIndex = 11;
            button2.Text = "annuler";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Ajouter_membre
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(920, 610);
            AcceptButton = button1;
            CancelButton = button2;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(pictureAdd);
            Controls.Add(dateInscription);
            Controls.Add(date);
            Controls.Add(textemail);
            Controls.Add(email);
            Controls.Add(textprenom);
            Controls.Add(textnom);
            Controls.Add(prenom);
            Controls.Add(nom);
            Name = "Ajouter_membre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajouter un membre";
            ((System.ComponentModel.ISupportInitialize)pictureAdd).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nom;
        private Label prenom    ;
        private TextBox textnom;
        private TextBox textprenom;
        private Label email;
        private TextBox textemail;
        private Label date;
        private DateTimePicker dateInscription;
        private PictureBox pictureAdd;
        private Label label4;
        private Button button1;
        private Button button2;
    }
}