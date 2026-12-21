using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormSuiviEmprunts : Form
    {
        private bool filtresInitialises;
        private readonly PaginationGrille pagination;

        public FormSuiviEmprunts()
        {
            InitializeComponent();
            pagination = new PaginationGrille(contentPanel, empruntsGrid);
            pagination.PageChanged += async (_, _) => await ChargerEmpruntsAsync();
            RaccourcisClavier.ConfigurerListe(this, () => membreFilter.Focus(), null,
                () => _ = ChargerEmpruntsAsync());
            contentPanel.SizeChanged += OrganiserFiltres;
            OrganiserFiltres(this, EventArgs.Empty);
            Load += async (_, _) =>
            {
                await ChargerFiltresAsync();
                await ChargerEmpruntsAsync();
            };
        }

        private void OrganiserFiltres(object? sender, EventArgs e)
        {
            const int marge = 24;
            const int espacement = 10;
            int largeurDisponible = contentPanel.ClientSize.Width - marge * 2 - espacement * 2;
            int largeurColonne = largeurDisponible / 3;
            int largeurDerniereColonne = largeurDisponible - largeurColonne * 2;

            membreFilter.SetBounds(marge, 22, largeurColonne, 38);
            statutFilter.SetBounds(marge + largeurColonne + espacement, 22, largeurColonne, 38);
            periodeFilter.SetBounds(marge + (largeurColonne + espacement) * 2, 22, largeurDerniereColonne, 38);
        }

        private async Task ChargerFiltresAsync()
        {
            try
            {
                DataTable? membresChargees = null;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    membresChargees = await Task.Run(() => Data.ListeMembres());
                });
                DataTable membres = membresChargees!;
                membres.Columns.Add("nomComplet", typeof(string));
                foreach (DataRow membre in membres.Rows)
                {
                    membre["nomComplet"] = Convert.ToString(membre["prenom"]) + " " +
                        Convert.ToString(membre["nom"]);
                }

                DataRow tousLesMembres = membres.NewRow();
                tousLesMembres["id_membre"] = DBNull.Value;
                tousLesMembres["nomComplet"] = "Tous les membres";
                membres.Rows.InsertAt(tousLesMembres, 0);
                membreFilter.Items.Clear();
                membreFilter.DataSource = membres;
                membreFilter.DisplayMember = "nomComplet";
                membreFilter.ValueMember = "id_membre";
                membreFilter.SelectedIndex = 0;
                filtresInitialises = true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ChargerEmpruntsAsync()
        {
            try
            {
                int? idMembre = membreFilter.SelectedValue == null || membreFilter.SelectedValue == DBNull.Value
                    ? null
                    : Convert.ToInt32(membreFilter.SelectedValue);
                string statut = Convert.ToString(statutFilter.SelectedItem) ?? "Tous les statuts";
                (DateTime? dateDebut, DateTime? dateFin) = PeriodeSelectionnee();

                PageDonnees page = default!;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    page = await Task.Run(() => Data.ListeSuiviEmpruntsPage(
                        idMembre, statut, dateDebut, dateFin,
                        pagination.PageIndex, PaginationGrille.TaillePage));
                });
                if (pagination.DefinirTotal(page.Total))
                {
                    page = await Task.Run(() => Data.ListeSuiviEmpruntsPage(
                        idMembre, statut, dateDebut, dateFin,
                        pagination.PageIndex, PaginationGrille.TaillePage));
                    pagination.DefinirTotal(page.Total);
                }
                empruntsGrid.DataSource = page.Donnees;
                empruntsGrid.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (DateTime? dateDebut, DateTime? dateFin) PeriodeSelectionnee()
        {
            DateTime aujourdHui = DateTime.Today;
            return Convert.ToString(periodeFilter.SelectedItem) switch
            {
                "30 derniers jours" => (aujourdHui.AddDays(-29), aujourdHui.AddDays(1)),
                "90 derniers jours" => (aujourdHui.AddDays(-89), aujourdHui.AddDays(1)),
                "Cette année" => (new DateTime(aujourdHui.Year, 1, 1), aujourdHui.AddDays(1)),
                _ => (null, null)
            };
        }

        private async void filters_Changed(object? sender, EventArgs e)
        {
            if (filtresInitialises && membreFilter.SelectedIndex >= 0 && statutFilter.SelectedIndex >= 0 && periodeFilter.SelectedIndex >= 0)
            {
                pagination.Reinitialiser();
                await ChargerEmpruntsAsync();
            }
        }

        private void empruntsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (empruntsGrid.Columns[e.ColumnIndex].Name == "date_retour_effective" && e.Value == DBNull.Value)
            {
                e.Value = "—";
                e.FormattingApplied = true;
            }

            if (empruntsGrid.Columns[e.ColumnIndex].Name != "statut" || e.Value == null)
            {
                return;
            }

            string statut = Convert.ToString(e.Value) ?? "";
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            e.CellStyle.SelectionBackColor = empruntsGrid.DefaultCellStyle.SelectionBackColor;
            e.CellStyle.SelectionForeColor = empruntsGrid.DefaultCellStyle.SelectionForeColor;
            if (statut == "Retourné")
            {
                e.CellStyle.ForeColor = Color.FromArgb(36, 90, 62);
                e.CellStyle.BackColor = Color.FromArgb(231, 241, 232);
            }
            else if (statut == "En retard")
            {
                e.CellStyle.ForeColor = Color.FromArgb(145, 55, 35);
                e.CellStyle.BackColor = Color.FromArgb(250, 232, 224);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(133, 82, 25);
                e.CellStyle.BackColor = Color.FromArgb(250, 239, 218);
            }
        }
    }
}
