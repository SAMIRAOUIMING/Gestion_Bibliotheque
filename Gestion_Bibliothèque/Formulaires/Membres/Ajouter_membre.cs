using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class Ajouter_membre : Form
    {
        private readonly int? idMembre;

        public Ajouter_membre()
        {
            InitializeComponent();
            dateInscription.Value = DateTime.Today;
            Text = "Ajouter un membre";
            label4.Text = "Ajouter une fiche";
            button1.Text = "Ajouter";
            Load += async (_, _) => await ChargerMembreAsync();
        }

        public Ajouter_membre(int idMembre) : this()
        {
            this.idMembre = idMembre;
            Text = "Modifier un membre";
            label4.Text = "Modifier une fiche";
            button1.Text = "Enregistrer";
        }

        private async Task ChargerMembreAsync()
        {
            if (!idMembre.HasValue)
            {
                return;
            }

            try
            {
                DataTable? membreCharge = null;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    membreCharge = await Task.Run(() => Data.MembreParId(idMembre.Value));
                });
                DataTable membre = membreCharge!;
                if (membre.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Ce membre n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow ligne = membre.Rows[0];
                textnom.Text = Convert.ToString(ligne["nom"]);
                textprenom.Text = Convert.ToString(ligne["prenom"]);
                textemail.Text = Convert.ToString(ligne["email"]);
                dateInscription.Value = Convert.ToDateTime(ligne["date_inscription"]);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nom = textnom.Text.Trim();
            string prenom = textprenom.Text.Trim();
            string mail = textemail.Text.Trim();

            if (nom == "" || prenom == "" || mail == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // la formule de email
            if (!mail.Contains("@") || !mail.Contains("."))
            {
                MessageBox.Show("Adresse email invalide.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                textemail.Focus();
                return;
            }

            try
            {
                bool enregistre = idMembre.HasValue
                    ? Data.ModifierMembre(idMembre.Value, nom, prenom, mail, dateInscription.Value)
                    : Data.AjouterMembre(nom, prenom, mail, dateInscription.Value);

                if (enregistre)
                {
                    MessageBox.Show(idMembre.HasValue ? "Membre modifié avec succès." : "Membre ajouté avec succès.",
                                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Un membre avec cet email existe déjà ou le membre n'existe plus.", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton "annuler"
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ViderChamps()
        {
            textnom.Clear();
            textprenom.Clear();
            textemail.Clear();
            dateInscription.Value = DateTime.Today;
            textnom.Focus();
        }

        // Ces méthodes sont référencées par le Designer : ne les supprimez pas
        // (ou supprimez aussi la ligne "+= ..." correspondante dans le Designer).
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textprenom_TextChanged(object sender, EventArgs e) { }
    }
}