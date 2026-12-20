using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormAuteur : Form
    {
        public FormAuteur()
        {
            InitializeComponent();
            Load += async (_, _) => await ChargerAuteursAsync();
        }

        private async Task ChargerAuteursAsync()
        {
            try
            {
                string recherche = rechercheTextBox.Text.Trim();
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    DataTable auteurs = await Task.Run(() => Data.ListeAuteursGestion(recherche));
                    auteursGrid.DataSource = auteurs;
                    auteursGrid.ClearSelection();
                });
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ajouterButton_Click(object? sender, EventArgs e)
        {
            using FormModifier_Auteur formulaire = new FormModifier_Auteur();
            if (formulaire.ShowDialog(this) == DialogResult.OK)
            {
                await ChargerAuteursAsync();
            }
        }

        private async void rechercheTextBox_TextChanged(object? sender, EventArgs e)
        {
            await ChargerAuteursAsync();
        }

        private async void auteursGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            int idAuteur = Convert.ToInt32(auteursGrid.Rows[e.RowIndex].Cells["id_Auteur"].Value);
            string action = auteursGrid.Columns[e.ColumnIndex].Name;
            if (action == "modifierAction")
            {
                try
                {
                    using FormModifier_Auteur formulaire = new FormModifier_Auteur(idAuteur);
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        await ChargerAuteursAsync();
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
                await SupprimerAuteurAsync(idAuteur);
            }
        }

        private async Task SupprimerAuteurAsync(int idAuteur)
        {
            if (MessageBox.Show(this, "Voulez-vous vraiment supprimer cet auteur ?", "Confirmer la suppression",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!Data.SupprimerAuteur(idAuteur))
                {
                    MessageBox.Show(this, "Cet auteur n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                await ChargerAuteursAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Impossible de supprimer cet auteur. Vérifiez qu'il n'est pas associé à un livre.\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
