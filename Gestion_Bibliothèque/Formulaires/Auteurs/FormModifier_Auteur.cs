using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormModifier_Auteur : Form
    {
        private readonly int? idAuteur;

        public FormModifier_Auteur()
        {
            InitializeComponent();
            Text = "Ajouter un auteur";
            headingLabel.Text = "Ajouter une fiche";
            Modifier.Text = "Ajouter";
            Load += async (_, _) => await ChargerAuteurAsync();
        }

        public FormModifier_Auteur(int idAuteur) : this()
        {
            this.idAuteur = idAuteur;
            Text = "Modifier un auteur";
            headingLabel.Text = "Modifier une fiche";
            Modifier.Text = "Enregistrer";
        }

        private async Task ChargerAuteurAsync()
        {
            if (!idAuteur.HasValue)
            {
                return;
            }

            try
            {
                DataTable? auteursChargees = null;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    auteursChargees = await Task.Run(() => Data.AuteurParId(idAuteur.Value));
                });
                DataTable auteurs = auteursChargees!;
                if (auteurs.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Cet auteur n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow auteur = auteurs.Rows[0];
                textBox1.Text = Convert.ToString(auteur["nom"]);
                textBox2.Text = Convert.ToString(auteur["prenom"]);
                textBox3.Text = Convert.ToString(auteur["nationalite"]);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void Modifier_Click(object sender, EventArgs e)
        {
            string nom = textBox1.Text.Trim();
            string prenom = textBox2.Text.Trim();
            string nationalite = textBox3.Text.Trim();

            if (nom.Length == 0 || prenom.Length == 0)
            {
                MessageBox.Show("Le nom et le prénom sont obligatoires.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (idAuteur.HasValue)
                {
                    if (!Data.ModifierAuteur(idAuteur.Value, nom, prenom, nationalite))
                    {
                        MessageBox.Show("L'auteur n'a pas pu être modifié.", "Erreur",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    Data.AjouterAuteur(nom, prenom, nationalite);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
