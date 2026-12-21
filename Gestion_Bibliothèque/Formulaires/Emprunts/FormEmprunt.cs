using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mon_app
{
    public partial class FormEmprunt : Form
    {
        private readonly int? idMembre;
        private readonly PaginationGrille pagination;

        public FormEmprunt() : this(null)
        {
        }

        public FormEmprunt(int idMembre) : this((int?)idMembre)
        {
        }

        private FormEmprunt(int? idMembre)
        {
            InitializeComponent();
            this.idMembre = idMembre;
            pagination = new PaginationGrille(this, dataGridView1, margeBasse: 60);
            pagination.PageChanged += async (_, _) => await ChargerGrilleAsync();
            RaccourcisClavier.ConfigurerListe(this, null, null,
                () => _ = ChargerGrilleAsync());
            if (idMembre.HasValue)
            {
                Text = "Historique des emprunts du membre";
                lablTitre.Text = "Historique des emprunts";
            }
            Load += async (_, _) => await ChargerGrilleAsync();
        }

        private async Task ChargerGrilleAsync()
        {
            try
            {
                PageDonnees page = default!;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    page = await Task.Run(() => Data.ListeEmpruntsPage(
                        idMembre, pagination.PageIndex, PaginationGrille.TaillePage));
                });
                if (pagination.DefinirTotal(page.Total))
                {
                    page = await Task.Run(() => Data.ListeEmpruntsPage(
                        idMembre, pagination.PageIndex, PaginationGrille.TaillePage));
                    pagination.DefinirTotal(page.Total);
                }
                dataGridView1.DataSource = page.Donnees;

                dataGridView1.Columns["id_Emprunt"].Visible = false;
                dataGridView1.Columns["membre"].HeaderText = "Membre";
                dataGridView1.Columns["livre"].HeaderText = "Livre";
                dataGridView1.Columns["date_emprunt"].HeaderText = "Date d'emprunt";
                dataGridView1.Columns["date_retour_prevue"].HeaderText = "Retour prévu";
                dataGridView1.Columns["date_retour_effective"].HeaderText = "Retourné le";

                // affichage des dates sans l'heure
                dataGridView1.Columns["date_emprunt"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns["date_retour_prevue"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns["date_retour_effective"].DefaultCellStyle.Format = "dd/MM/yyyy";

                // aucune ligne sélectionnée au départ : évite de supprimer la première par erreur
                dataGridView1.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !dataGridView1.CurrentRow.Selected)
            {
                MessageBox.Show("Cliquez d'abord sur l'emprunt à supprimer.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. On récupère l'id de la ligne choisie (colonne cachée)
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_Emprunt"].Value);

            // 3. Confirmation
            if (MessageBox.Show("Voulez-vous vraiment supprimer cet emprunt ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // 4. Suppression
            try
            {
                if (Data.SupprimerEmprunt(id))
                {
                    MessageBox.Show("Emprunt supprimé.", "Succès",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ChargerGrilleAsync();          // la ligne disparaît de la liste
                }
                else
                {
                    MessageBox.Show("Cet emprunt n'existe plus.", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
     
        private void btnFermer_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

