using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormEnregistrerEmprunt : Form
    {
        private bool chargementTermine;

        public FormEnregistrerEmprunt()
        {
            InitializeComponent();
            dateEmpruntPicker.Value = DateTime.Today;
            dateRetourPicker.Value = DateTime.Today.AddDays(14);
            Load += async (_, _) => await ChargerListesAsync();
        }

        private async Task ChargerListesAsync()
        {
            try
            {
                (DataTable membres, DataTable livres) listes = default;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    listes = await Task.Run(() =>
                        (Data.ListeMembres(), Data.ListeLivres("", disponiblesUniquement: true)));
                });
                DataTable membres = listes.membres;
                DataTable livres = listes.livres;
                membres.Columns.Add("nomComplet", typeof(string));
                foreach (DataRow membre in membres.Rows)
                {
                    membre["nomComplet"] = Convert.ToString(membre["prenom"]) + " " +
                        Convert.ToString(membre["nom"]) + " — " + Convert.ToString(membre["email"]);
                }

                membreComboBox.DataSource = membres;
                membreComboBox.DisplayMember = "nomComplet";
                membreComboBox.ValueMember = "id_membre";
                membreComboBox.SelectedIndex = -1;

                livreComboBox.DataSource = livres;
                livreComboBox.DisplayMember = "titre";
                livreComboBox.ValueMember = "id_livre";
                livreComboBox.SelectedIndex = -1;

                chargementTermine = true;
                confirmerButton.Enabled = membres.Rows.Count > 0 && livres.Rows.Count > 0;
                if (membres.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Aucun membre n'est disponible. Ajoutez d'abord un membre.",
                                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (livres.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Aucun livre disponible pour un emprunt.",
                                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dateEmpruntPicker_ValueChanged(object? sender, EventArgs e)
        {
            if (chargementTermine)
            {
                dateRetourPicker.Value = dateEmpruntPicker.Value.Date.AddDays(14);
            }
        }

        private async void confirmerButton_Click(object? sender, EventArgs e)
        {
            if (membreComboBox.SelectedValue == null || livreComboBox.SelectedValue == null)
            {
                MessageBox.Show(this, "Sélectionnez un membre et un livre.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime dateEmprunt = dateEmpruntPicker.Value.Date;
            DateTime dateRetour = dateRetourPicker.Value.Date;
            if (dateRetour < dateEmprunt)
            {
                MessageBox.Show(this, "La date de retour prévue ne peut pas être antérieure à la date d'emprunt.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dateRetourPicker.Focus();
                return;
            }

            try
            {
                ResultatEnregistrementEmprunt resultat = Data.EnregistrerEmprunt(
                    Convert.ToInt32(membreComboBox.SelectedValue),
                    Convert.ToInt32(livreComboBox.SelectedValue),
                    dateEmprunt,
                    dateRetour);

                switch (resultat)
                {
                    case ResultatEnregistrementEmprunt.LivreIndisponible:
                        MessageBox.Show(this, "Ce livre n'est plus disponible. Choisissez un autre livre.",
                                        "Indisponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        await ChargerListesAsync();
                        return;
                    case ResultatEnregistrementEmprunt.MembreEnRetard:
                        MessageBox.Show(this, "Ce membre a un emprunt en retard. Il doit rendre le livre avant d'en emprunter un autre.",
                                        "Emprunt refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    case ResultatEnregistrementEmprunt.LimiteEmpruntsAtteinte:
                        MessageBox.Show(this, "Ce membre a déjà atteint la limite de 3 emprunts en cours.",
                                        "Limite atteinte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    case ResultatEnregistrementEmprunt.MembreIntrouvable:
                        MessageBox.Show(this, "Ce membre n'existe plus. Actualisez la liste et réessayez.",
                                        "Emprunt refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        await ChargerListesAsync();
                        return;
                    case ResultatEnregistrementEmprunt.DateRetourInvalide:
                        MessageBox.Show(this, "La date de retour prévue ne peut pas être antérieure à la date d'emprunt.",
                                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    case ResultatEnregistrementEmprunt.Enregistre:
                        break;
                }

                MessageBox.Show(this, "L'emprunt a été enregistré avec succès.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
