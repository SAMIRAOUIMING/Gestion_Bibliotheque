using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormRetourLivre : Form
    {
        public FormRetourLivre()
        {
            InitializeComponent();
            Load += async (_, _) => await ChargerEmpruntsActifsAsync();
        }

        private async Task ChargerEmpruntsActifsAsync()
        {
            try
            {
                DataTable? empruntsChargees = null;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    empruntsChargees = await Task.Run(() => Data.ListeEmpruntsActifs());
                });
                DataTable emprunts = empruntsChargees!;
                empruntComboBox.DataSource = emprunts;
                empruntComboBox.DisplayMember = "description";
                empruntComboBox.ValueMember = "id_Emprunt";
                empruntComboBox.SelectedIndex = -1;
                confirmerButton.Enabled = emprunts.Rows.Count > 0;

                if (emprunts.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Aucun emprunt actif à retourner.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void confirmerButton_Click(object? sender, EventArgs e)
        {
            if (empruntComboBox.SelectedValue == null)
            {
                MessageBox.Show(this, "Sélectionnez un emprunt actif.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                empruntComboBox.Focus();
                return;
            }

            try
            {
                bool retourne = Data.EnregistrerRetour(
                    Convert.ToInt32(empruntComboBox.SelectedValue), DateTime.Today);
                if (!retourne)
                {
                    MessageBox.Show(this, "Cet emprunt a déjà été retourné ou n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ChargerEmpruntsActifsAsync();
                    return;
                }

                MessageBox.Show(this, "Le retour du livre a été enregistré.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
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
    }
}
