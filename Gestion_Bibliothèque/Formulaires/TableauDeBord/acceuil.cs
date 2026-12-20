using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace mon_app
{
    public partial class acceuil : Form
    {
        private bool _dashboardLoaded;

        public acceuil()
        {
            InitializeComponent();
            panel2.ClientSizeChanged += panel2_ClientSizeChanged;
            popularBooksPanel.SizeChanged += (_, _) => AjusterLignesLivresPopulaires();
            popularRowOnePanel.SizeChanged += (_, _) => AjusterLignesLivresPopulaires();
            popularRowTwoPanel.SizeChanged += (_, _) => AjusterLignesLivresPopulaires();
            popularRowThreePanel.SizeChanged += (_, _) => AjusterLignesLivresPopulaires();
            popularRowFourPanel.SizeChanged += (_, _) => AjusterLignesLivresPopulaires();
            popularRowFivePanel.SizeChanged += (_, _) => AjusterLignesLivresPopulaires();
            totalBooksCard.SizeChanged += (_, _) => AjusterCartesStatistiques();
            totalMembersCard.SizeChanged += (_, _) => AjusterCartesStatistiques();
            currentLoansCard.SizeChanged += (_, _) => AjusterCartesStatistiques();
            overdueLoansCard.SizeChanged += (_, _) => AjusterCartesStatistiques();
            AjusterDispositionTableauDeBord();
            AjusterLignesLivresPopulaires();
            AjusterCartesStatistiques();
        }

        private void panel2_ClientSizeChanged(object? sender, EventArgs e)
        {
            AjusterDispositionTableauDeBord();
        }

        private void AjusterDispositionTableauDeBord()
        {
            int largeurContenu = Math.Max(0, panel2.ClientSize.Width - dashboardContentPanel.Left * 2);
            if (dashboardContentPanel.Width != largeurContenu)
            {
                dashboardContentPanel.Width = largeurContenu;
            }

            bool dispositionEtroite = largeurContenu < 760;
            dashboardDatePanel.Visible = !dispositionEtroite;
            dashboardTitleLabel.Width = dispositionEtroite
                ? Math.Max(200, largeurContenu - 12)
                : Math.Max(200, dashboardDatePanel.Left - dashboardTitleLabel.Left - 12);
            dashboardWelcomeLabel.Width = Math.Max(200, largeurContenu - 12);

            statisticsTable.SuspendLayout();
            statisticsTable.ColumnStyles.Clear();
            statisticsTable.RowStyles.Clear();
            if (dispositionEtroite)
            {
                statisticsTable.ColumnCount = 1;
                statisticsTable.RowCount = 4;
                statisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                for (int i = 0; i < 4; i++)
                {
                    statisticsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
                }
                statisticsTable.Height = 840;
                statisticsTable.SetCellPosition(totalBooksCard, new TableLayoutPanelCellPosition(0, 0));
                statisticsTable.SetCellPosition(totalMembersCard, new TableLayoutPanelCellPosition(0, 1));
                statisticsTable.SetCellPosition(currentLoansCard, new TableLayoutPanelCellPosition(0, 2));
                statisticsTable.SetCellPosition(overdueLoansCard, new TableLayoutPanelCellPosition(0, 3));
                popularBooksPanel.Top = 1010;
                recentActivityPanel.Top = 1380;
                categoryChartPanel.Top = 1735;
                dashboardContentPanel.Height = 2110;
            }
            else
            {
                statisticsTable.ColumnCount = 2;
                statisticsTable.RowCount = 2;
                statisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                statisticsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                statisticsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                statisticsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                statisticsTable.Height = 420;
                statisticsTable.SetCellPosition(totalBooksCard, new TableLayoutPanelCellPosition(0, 0));
                statisticsTable.SetCellPosition(totalMembersCard, new TableLayoutPanelCellPosition(1, 0));
                statisticsTable.SetCellPosition(currentLoansCard, new TableLayoutPanelCellPosition(0, 1));
                statisticsTable.SetCellPosition(overdueLoansCard, new TableLayoutPanelCellPosition(1, 1));
                popularBooksPanel.Top = 590;
                recentActivityPanel.Top = 960;
                categoryChartPanel.Top = 1315;
                dashboardContentPanel.Height = 1690;
            }
            statisticsTable.ResumeLayout(true);
            AjusterCartesStatistiques();
        }

        private void AjusterCartesStatistiques()
        {
            Panel[] cartes = { totalBooksCard, totalMembersCard, currentLoansCard, overdueLoansCard };
            Label[] titres = { totalBooksTitleLabel, totalMembersTitleLabel, currentLoansTitleLabel, overdueLoansTitleLabel };
            Label[] valeurs = { totalBooksValueLabel, totalMembersValueLabel, currentLoansValueLabel, overdueLoansValueLabel };
            Label[] sousTitres = { totalBooksSubtitleLabel, totalMembersSubtitleLabel, currentLoansSubtitleLabel, overdueLoansSubtitleLabel };
            Panel[] icones = { totalBooksIconPanel, totalMembersIconPanel, currentLoansIconPanel, overdueLoansIconPanel };

            for (int i = 0; i < cartes.Length; i++)
            {
                int largeur = cartes[i].ClientSize.Width;
                int largeurTexte = Math.Max(80, largeur - 110);
                titres[i].SetBounds(18, 12, largeurTexte, 28);
                valeurs[i].SetBounds(18, 44, largeurTexte, 50);
                sousTitres[i].SetBounds(18, 98, Math.Max(80, largeur - 36), 28);
                icones[i].SetBounds(Math.Max(18, largeur - 64), 16, 46, 46);
            }
        }

        private void AjusterLignesLivresPopulaires()
        {
            Panel[] lignes =
            {
                popularRowOnePanel, popularRowTwoPanel, popularRowThreePanel,
                popularRowFourPanel, popularRowFivePanel
            };
            Label[] titres =
            {
                popularTitleOneLabel, popularTitleTwoLabel, popularTitleThreeLabel,
                popularTitleFourLabel, popularTitleFiveLabel
            };
            Label[] auteurs =
            {
                popularAuthorOneLabel, popularAuthorTwoLabel, popularAuthorThreeLabel,
                popularAuthorFourLabel, popularAuthorFiveLabel
            };
            Label[] nombres =
            {
                popularCountOneLabel, popularCountTwoLabel, popularCountThreeLabel,
                popularCountFourLabel, popularCountFiveLabel
            };

            for (int i = 0; i < lignes.Length; i++)
            {
                int largeurNombre = Math.Min(150, Math.Max(90, lignes[i].ClientSize.Width / 3));
                int largeurTexte = Math.Max(60, lignes[i].ClientSize.Width - 64 - largeurNombre);
                titres[i].SetBounds(50, 2, largeurTexte, 22);
                auteurs[i].SetBounds(50, 24, largeurTexte, 21);
                nombres[i].SetBounds(lignes[i].ClientSize.Width - largeurNombre - 8, 10,
                                     largeurNombre, 28);
            }
        }

        private async void acceuil_Load(object sender, EventArgs e)
        {
            await ChargerTableauDeBordAsync();
            _dashboardLoaded = true;
        }

        private async void acceuil_Activated(object sender, EventArgs e)
        {
            if (_dashboardLoaded)
            {
                await ChargerTableauDeBordAsync();
            }
        }

        private async Task ChargerTableauDeBordAsync()
        {
            CultureInfo francais = CultureInfo.GetCultureInfo("fr-FR");
            dashboardDateLabel.Text = DateTime.Now.ToString("d MMMM yyyy", francais);

            try
            {
                DataSet? donneesChargees = null;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    donneesChargees = await Task.Run(() => Data.ChargerTableauDeBord());
                });
                DataSet donnees = donneesChargees!;
                DataRow indicateurs = donnees.Tables["indicateurs"]!.Rows[0];

                totalBooksValueLabel.Text = Convert.ToInt32(indicateurs["total_livres"]).ToString("N0", francais);
                totalMembersValueLabel.Text = Convert.ToInt32(indicateurs["total_membres"]).ToString("N0", francais);
                currentLoansValueLabel.Text = Convert.ToInt32(indicateurs["emprunts_en_cours"]).ToString("N0", francais);
                overdueLoansValueLabel.Text = Convert.ToInt32(indicateurs["emprunts_en_retard"]).ToString("N0", francais);

                DataTable livresPopulaires = donnees.Tables["livres_populaires"]!;
                Label[] rangs = { rankOneLabel, rankTwoLabel, rankThreeLabel, rankFourLabel, rankFiveLabel };
                Label[] titres = { popularTitleOneLabel, popularTitleTwoLabel, popularTitleThreeLabel, popularTitleFourLabel, popularTitleFiveLabel };
                Label[] auteurs = { popularAuthorOneLabel, popularAuthorTwoLabel, popularAuthorThreeLabel, popularAuthorFourLabel, popularAuthorFiveLabel };
                Label[] nombres = { popularCountOneLabel, popularCountTwoLabel, popularCountThreeLabel, popularCountFourLabel, popularCountFiveLabel };

                for (int i = 0; i < rangs.Length; i++)
                {
                    bool visible = i < livresPopulaires.Rows.Count;
                    rangs[i].Parent!.Visible = visible;
                    if (!visible)
                    {
                        continue;
                    }

                    DataRow livre = livresPopulaires.Rows[i];
                    rangs[i].Text = (i + 1).ToString(francais);
                    titres[i].Text = Convert.ToString(livre["titre"]) ?? string.Empty;
                    auteurs[i].Text = Convert.ToString(livre["auteur"]) ?? string.Empty;
                    nombres[i].Text = $"{Convert.ToInt32(livre["nombre_emprunts"]).ToString("N0", francais)} emprunts";
                }

                recentLoansGrid.DataSource = donnees.Tables["activite_recente"];
                ChargerCategories(donnees.Tables["categories"]!);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this,
                    $"Impossible de charger le tableau de bord depuis la base de données.\n\n{ex.Message}",
                    "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerCategories(DataTable categories)
        {
            Label[] noms = { categoryNameOneLabel, categoryNameTwoLabel, categoryNameThreeLabel, categoryNameFourLabel, categoryNameFiveLabel, categoryNameSixLabel };
            Panel[] pistes = { categoryBarTrackOne, categoryBarTrackTwo, categoryBarTrackThree, categoryBarTrackFour, categoryBarTrackFive, categoryBarTrackSix };
            Panel[] barres = { categoryBarOne, categoryBarTwo, categoryBarThree, categoryBarFour, categoryBarFive, categoryBarSix };
            int maximum = 0;

            foreach (DataRow categorie in categories.Rows)
            {
                maximum = Math.Max(maximum, Convert.ToInt32(categorie["nombre_exemplaires"]));
            }

            for (int i = 0; i < noms.Length; i++)
            {
                bool visible = i < categories.Rows.Count;
                noms[i].Visible = visible;
                pistes[i].Visible = visible;
                if (!visible)
                {
                    continue;
                }

                DataRow categorie = categories.Rows[i];
                int exemplaires = Convert.ToInt32(categorie["nombre_exemplaires"]);
                noms[i].Text = Convert.ToString(categorie["categorie"]) ?? string.Empty;
                barres[i].Width = Math.Max(16, pistes[i].ClientSize.Width - 36);
                int hauteurDisponible = Math.Max(1, pistes[i].ClientSize.Height - 8);
                barres[i].Height = maximum == 0 ? 2 : Math.Max(2, (int)Math.Round(hauteurDisponible * exemplaires / (double)maximum));
                barres[i].Location = new Point(Math.Max(0, (pistes[i].ClientSize.Width - barres[i].Width) / 2), pistes[i].ClientSize.Height - barres[i].Height);
            }
        }

        private void recentLoansGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= recentLoansGrid.Columns.Count)
            {
                return;
            }

            DataGridViewColumn colonne = recentLoansGrid.Columns[e.ColumnIndex];
            if (!string.Equals(colonne.DataPropertyName, "statut", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(colonne.Name, "statut", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string statut = Convert.ToString(e.Value) ?? string.Empty;
            e.CellStyle.ForeColor = Color.FromArgb(110, 67, 25);
            e.CellStyle.BackColor = Color.FromArgb(252, 240, 218);
            if (statut == "En retard")
            {
                e.CellStyle.ForeColor = Color.FromArgb(145, 62, 43);
                e.CellStyle.BackColor = Color.FromArgb(248, 229, 221);
            }
            else if (statut == "Retourné")
            {
                e.CellStyle.ForeColor = Color.FromArgb(49, 85, 68);
                e.CellStyle.BackColor = Color.FromArgb(230, 239, 232);
            }
        }

        private void categoriesButton_Click(object sender, EventArgs e)
        {
            using FormCategorie formulaire = new FormCategorie();
            formulaire.ShowDialog(this);
        }

        private void voirTousEmpruntsButton_Click(object sender, EventArgs e)
        {
            using FormSuiviEmprunts formulaire = new FormSuiviEmprunts();
            formulaire.ShowDialog(this);
        }

        private void statistiquesButton_Click(object sender, EventArgs e)
        {
            using FormStatistiques formulaire = new FormStatistiques();
            formulaire.ShowDialog(this);
        }

        private void livresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormLivre().ShowDialog();
        }

        private void auteursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormAuteur().ShowDialog();      // ouvre et attend la fermeture
        }

        private void membresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormMembre().ShowDialog(this);
        }

        private void empruntsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Name == "borrowButton")
            {
                using FormEnregistrerEmprunt formulaire = new FormEnregistrerEmprunt();
                formulaire.ShowDialog(this);
                return;
            }

            if (sender is Button returnButton && returnButton.Name == "returnButton")
            {
                using FormRetourLivre formulaire = new FormRetourLivre();
                formulaire.ShowDialog(this);
                return;
            }

            if (sender is Button trackingButton && trackingButton.Name == "trackingButton")
            {
                using FormSuiviEmprunts formulaire = new FormSuiviEmprunts();
                formulaire.ShowDialog(this);
                return;
            }

            using FormEmprunt historique = new FormEmprunt();
            historique.ShowDialog(this);
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void totalMembersIconLabel_Click(object sender, EventArgs e)
        {

        }

        private void currentLoansIconLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
   
