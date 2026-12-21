using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormCategorie : Form
    {
        private readonly PaginationGrille pagination;

        public FormCategorie()
        {
            InitializeComponent();
            pagination = new PaginationGrille(contentPanel, categoriesGrid);
            pagination.PageChanged += async (_, _) => await ChargerCategoriesAsync();
            RaccourcisClavier.ConfigurerListe(this, () => rechercheTextBox.Focus(),
                () => ajouterButton.PerformClick(), () => _ = ChargerCategoriesAsync());
            Load += async (_, _) => await ChargerCategoriesAsync();
        }

        private async Task ChargerCategoriesAsync()
        {
            try
            {
                string recherche = rechercheTextBox.Text.Trim();
                PageDonnees page = default!;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    page = await Task.Run(() => Data.ListeCategoriesGestionPage(
                        recherche, pagination.PageIndex, PaginationGrille.TaillePage));
                });
                if (pagination.DefinirTotal(page.Total))
                {
                    page = await Task.Run(() => Data.ListeCategoriesGestionPage(
                        recherche, pagination.PageIndex, PaginationGrille.TaillePage));
                    pagination.DefinirTotal(page.Total);
                }
                categoriesGrid.DataSource = page.Donnees;
                categoriesGrid.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ajouterButton_Click(object? sender, EventArgs e)
        {
            using FormAjouterCategorie formulaire = new FormAjouterCategorie();
            if (formulaire.ShowDialog(this) == DialogResult.OK)
            {
                await ChargerCategoriesAsync();
            }
        }

        private async void rechercheTextBox_TextChanged(object? sender, EventArgs e)
        {
            pagination.Reinitialiser();
            await ChargerCategoriesAsync();
        }

        private async void categoriesGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            int idCategorie = Convert.ToInt32(categoriesGrid.Rows[e.RowIndex].Cells["id_categorie"].Value);
            string action = categoriesGrid.Columns[e.ColumnIndex].Name;
            if (action == "modifierAction")
            {
                using FormAjouterCategorie formulaire = new FormAjouterCategorie(idCategorie);
                if (formulaire.ShowDialog(this) == DialogResult.OK)
                {
                    await ChargerCategoriesAsync();
                }
            }
            else if (action == "supprimerAction")
            {
                await SupprimerCategorieAsync(idCategorie);
            }
        }

        private async Task SupprimerCategorieAsync(int idCategorie)
        {
            if (MessageBox.Show(this, "Voulez-vous vraiment supprimer cette catégorie ?", "Confirmer la suppression",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!Data.SupprimerCategorie(idCategorie))
                {
                    MessageBox.Show(this, "Cette catégorie n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                await ChargerCategoriesAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Impossible de supprimer cette catégorie. Vérifiez qu'elle n'est pas utilisée par un livre.\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
