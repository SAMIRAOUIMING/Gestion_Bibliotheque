using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormMembre : Form
    {
        private readonly PaginationGrille pagination;

        public FormMembre()
        {
            InitializeComponent();
            pagination = new PaginationGrille(contentPanel, membresGrid);
            pagination.PageChanged += async (_, _) => await ChargerMembresAsync();
            RaccourcisClavier.ConfigurerListe(this, () => rechercheTextBox.Focus(),
                () => ajouterButton.PerformClick(), () => _ = ChargerMembresAsync());
            Load += async (_, _) => await ChargerMembresAsync();
        }

        private async Task ChargerMembresAsync()
        {
            try
            {
                string recherche = rechercheTextBox.Text.Trim();
                PageDonnees page = default!;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    page = await Task.Run(() => Data.ListeMembresPage(
                        recherche, pagination.PageIndex, PaginationGrille.TaillePage));
                });
                if (pagination.DefinirTotal(page.Total))
                {
                    page = await Task.Run(() => Data.ListeMembresPage(
                        recherche, pagination.PageIndex, PaginationGrille.TaillePage));
                    pagination.DefinirTotal(page.Total);
                }
                DataTable membres = page.Donnees;
                membresGrid.DataSource = membres;

                int dernierIndex = membresGrid.Columns.Count - 1;
                membresGrid.Columns["supprimerAction"].DisplayIndex = dernierIndex;
                membresGrid.Columns["modifierAction"].DisplayIndex = dernierIndex - 1;
                membresGrid.Columns["historiqueAction"].DisplayIndex = dernierIndex - 2;

                membresGrid.Columns["id_membre"].Visible = false;
                membresGrid.Columns["nom"].HeaderText = "Nom";
                membresGrid.Columns["prenom"].HeaderText = "Prénom";
                membresGrid.Columns["email"].HeaderText = "Email";
                membresGrid.Columns["date_inscription"].HeaderText = "Date d’inscription";
                membresGrid.Columns["date_inscription"].DefaultCellStyle.Format = "dd/MM/yyyy";
                membresGrid.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ajouterButton_Click(object? sender, EventArgs e)
        {
            using Ajouter_membre formulaire = new Ajouter_membre();
            if (formulaire.ShowDialog(this) == DialogResult.OK)
            {
                await ChargerMembresAsync();
            }
        }

        private async void rechercheTextBox_TextChanged(object? sender, EventArgs e)
        {
            pagination.Reinitialiser();
            await ChargerMembresAsync();
        }

        private async void membresGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            int idMembre = Convert.ToInt32(membresGrid.Rows[e.RowIndex].Cells["id_membre"].Value);
            string action = membresGrid.Columns[e.ColumnIndex].Name;
            if (action == "historiqueAction")
            {
                using FormEmprunt formulaire = new FormEmprunt(idMembre);
                formulaire.ShowDialog(this);
            }
            else if (action == "modifierAction")
            {
                try
                {
                    using Ajouter_membre formulaire = new Ajouter_membre(idMembre);
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        await ChargerMembresAsync();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(this, ex.Message, "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (action == "supprimerAction")
            {
                await SupprimerMembreAsync(idMembre);
            }
        }

        private async Task SupprimerMembreAsync(int idMembre)
        {
            if (MessageBox.Show(this, "Voulez-vous vraiment supprimer ce membre ?", "Confirmer la suppression",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!Data.SupprimerMembre(idMembre))
                {
                    MessageBox.Show(this, "Ce membre n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await ChargerMembresAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Impossible de supprimer ce membre. Vérifiez qu'il n'a pas d'emprunt associé.\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
