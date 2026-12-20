using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormAjouterCategorie : Form
    {
        private readonly int? idCategorie;

        public FormAjouterCategorie()
        {
            InitializeComponent();
            Text = "Ajouter une catégorie";
            headingLabel.Text = "Ajouter une fiche";
            enregistrerButton.Text = "Enregistrer";
            Load += async (_, _) => await ChargerCategorieAsync();
        }

        public FormAjouterCategorie(int idCategorie) : this()
        {
            this.idCategorie = idCategorie;
            Text = "Modifier une catégorie";
            headingLabel.Text = "Modifier une fiche";
        }

        private async Task ChargerCategorieAsync()
        {
            if (!idCategorie.HasValue)
            {
                return;
            }

            try
            {
                DataTable? categorieChargee = null;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    categorieChargee = await Task.Run(() => Data.CategorieParId(idCategorie.Value));
                });
                DataTable categorie = categorieChargee!;
                if (categorie.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Cette catégorie n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }
                libelleTextBox.Text = Convert.ToString(categorie.Rows[0]["libelle"]);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void enregistrerButton_Click(object? sender, EventArgs e)
        {
            string libelle = libelleTextBox.Text.Trim();
            if (libelle.Length == 0)
            {
                MessageBox.Show(this, "Le libellé est obligatoire.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                libelleTextBox.Focus();
                return;
            }

            try
            {
                bool enregistre;
                if (idCategorie.HasValue)
                {
                    enregistre = Data.ModifierCategorie(idCategorie.Value, libelle);
                }
                else
                {
                    enregistre = Data.AjouterCategorie(libelle);
                }

                if (!enregistre)
                {
                    MessageBox.Show(this, "La catégorie n'a pas pu être enregistrée.", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
