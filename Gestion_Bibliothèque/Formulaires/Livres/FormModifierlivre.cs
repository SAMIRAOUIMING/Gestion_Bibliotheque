using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace mon_app
{
    public partial class FormModifierlivre : Form
    {
        private readonly int idLivre;

        public FormModifierlivre(int idLivre)
        {
            InitializeComponent();
            this.idLivre = idLivre;
            Text = "Modifier un livre";
            headingLabel.Text = "Modifier une fiche";
            btnEnregistrer.Text = "Enregistrer";
            Load += async (_, _) => await ChargerLivreAsync();
        }

        private async Task ChargerLivreAsync()
        {
            try
            {
                (DataTable livre, DataTable auteurs, DataTable categories) donnees = default;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    donnees = await Task.Run(() =>
                        (Data.LivreParId(idLivre), Data.ListeAuteurs(), Data.ListeCategories()));
                });

                if (donnees.livre.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Ce livre n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow livre = donnees.livre.Rows[0];
                textBox1.Text = Convert.ToString(livre["titre"]);
                textBox4.Text = Convert.ToString(livre["annee_publication"]);
                textBox5.Text = Convert.ToString(livre["prix"], CultureInfo.CurrentCulture);
                textBox6.Text = Convert.ToString(livre["nb_exemplaires"]);

                DataRow aucunAuteur = donnees.auteurs.NewRow();
                aucunAuteur["id_Auteur"] = DBNull.Value;
                aucunAuteur["auteur"] = "(Aucun)";
                donnees.auteurs.Rows.InsertAt(aucunAuteur, 0);
                comboBox1.DataSource = donnees.auteurs;
                comboBox1.DisplayMember = "auteur";
                comboBox1.ValueMember = "id_Auteur";
                comboBox1.SelectedValue = livre.IsNull("id_auteur") ? DBNull.Value : livre["id_auteur"];

                DataRow aucuneCategorie = donnees.categories.NewRow();
                aucuneCategorie["id_categorie"] = DBNull.Value;
                aucuneCategorie["categorie"] = "(Aucune)";
                donnees.categories.Rows.InsertAt(aucuneCategorie, 0);
                comboBox2.DataSource = donnees.categories;
                comboBox2.DisplayMember = "categorie";
                comboBox2.ValueMember = "id_categorie";
                comboBox2.SelectedValue = livre.IsNull("id_categorie") ? DBNull.Value : livre["id_categorie"];
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void btnEnregistrer_Click(object? sender, EventArgs e)
        {
            string titre = textBox1.Text.Trim();
            if (titre.Length == 0)
            {
                MessageBox.Show("Le titre est obligatoire.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            if (!int.TryParse(textBox4.Text.Trim(), out int annee))
            {
                MessageBox.Show("Saisissez une année valide.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }

            if (!decimal.TryParse(textBox5.Text.Trim(), NumberStyles.Number,
                                  CultureInfo.CurrentCulture, out decimal prix) || prix < 0)
            {
                MessageBox.Show("Saisissez un prix valide et positif ou nul.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Focus();
                return;
            }

            if (!int.TryParse(textBox6.Text.Trim(), out int exemplaires) || exemplaires < 0)
            {
                MessageBox.Show("Saisissez un nombre d'exemplaires valide et positif ou nul.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox6.Focus();
                return;
            }

            try
            {
                bool enregistre = Data.ModifierLivre(idLivre, titre, IdSelectionne(comboBox1),
                                                     IdSelectionne(comboBox2), annee, prix, exemplaires);

                if (!enregistre)
                {
                    MessageBox.Show("Le livre n'a pas pu être enregistré.", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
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

        private static int? IdSelectionne(ComboBox comboBox)
        {
            object? valeur = comboBox.SelectedValue;
            return valeur == null || valeur == DBNull.Value ? null : Convert.ToInt32(valeur);
        }

        private void FormModifierlivre_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void headingLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
