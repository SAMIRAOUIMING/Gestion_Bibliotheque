using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace mon_app
{
    public partial class FormAjouterLivre : Form
    {
        public FormAjouterLivre()
        {
            InitializeComponent();
            Load += async (_, _) => await ChargerListesAsync();
        }

        private async Task ChargerListesAsync()
        {
            try
            {
                (DataTable auteurs, DataTable categories) listes = default;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    listes = await Task.Run(() => (Data.ListeAuteurs(), Data.ListeCategories()));
                });

                DataRow aucunAuteur = listes.auteurs.NewRow();
                aucunAuteur["id_Auteur"] = DBNull.Value;
                aucunAuteur["auteur"] = "(Aucun)";
                listes.auteurs.Rows.InsertAt(aucunAuteur, 0);
                auteurComboBox.DataSource = listes.auteurs;
                auteurComboBox.DisplayMember = "auteur";
                auteurComboBox.ValueMember = "id_Auteur";
                auteurComboBox.SelectedIndex = 0;

                DataRow aucuneCategorie = listes.categories.NewRow();
                aucuneCategorie["id_categorie"] = DBNull.Value;
                aucuneCategorie["categorie"] = "(Aucune)";
                listes.categories.Rows.InsertAt(aucuneCategorie, 0);
                categorieComboBox.DataSource = listes.categories;
                categorieComboBox.DisplayMember = "categorie";
                categorieComboBox.ValueMember = "id_categorie";
                categorieComboBox.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ajouterButton_Click(object? sender, EventArgs e)
        {
            string titre = titreTextBox.Text.Trim();
            if (titre.Length == 0)
            {
                MessageBox.Show("Le titre est obligatoire.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                titreTextBox.Focus();
                return;
            }

            if (!int.TryParse(anneeTextBox.Text.Trim(), out int annee))
            {
                MessageBox.Show("Saisissez une année valide.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                anneeTextBox.Focus();
                return;
            }

            if (!decimal.TryParse(prixTextBox.Text.Trim(), NumberStyles.Number,
                                  CultureInfo.CurrentCulture, out decimal prix) || prix < 0)
            {
                MessageBox.Show("Saisissez un prix valide et positif ou nul.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                prixTextBox.Focus();
                return;
            }

            if (!int.TryParse(exemplairesTextBox.Text.Trim(), out int exemplaires) || exemplaires < 0)
            {
                MessageBox.Show("Saisissez un nombre d'exemplaires valide et positif ou nul.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                exemplairesTextBox.Focus();
                return;
            }

            try
            {
                bool ajoute = Data.AjouterLivre(titre, IdSelectionne(auteurComboBox),
                                                IdSelectionne(categorieComboBox), annee, prix, exemplaires);
                if (!ajoute)
                {
                    MessageBox.Show("Le livre n'a pas pu être ajouté.", "Erreur",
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
    }
}
