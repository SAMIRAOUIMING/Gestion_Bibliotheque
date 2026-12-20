using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace mon_app
{
    public partial class Connexion : Form
    {
        public Connexion()
        {
            InitializeComponent();
            textpassword.UseSystemPasswordChar = true;
            CentrerPanneau();
        }

        private void Connexion_SizeChanged(object? sender, EventArgs e)
        {
            CentrerPanneau();
        }

        private void CentrerPanneau()
        {
            panel1.Location = new Point(
                Math.Max(0, (ClientSize.Width - panel1.Width) / 2),
                Math.Max(0, (ClientSize.Height - panel1.Height) / 2));
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textpassword.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string login = textBox1.Text.Trim();
                string motDePasse = textpassword.Text;
                bool authentifie = false;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    authentifie = await Task.Run(() => Data.Connexion(login, motDePasse));
                });

                if (authentifie)
                {
                    this.Hide();                          // cache le formulaire de connexion
                    acceuil f = new acceuil();
                    f.ShowDialog();                       // attend la fermeture du formulaire suivant
                    this.Close();


                }
                else
                {
                    MessageBox.Show("Login ou mot de passe incorrect", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Impossible de se connecter à la base de données :\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}





