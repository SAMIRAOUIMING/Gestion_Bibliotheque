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
        private readonly Panel welcomeBannerPanel = new Panel();
        private readonly Panel upcomingReturnsPanel = new Panel();
        private readonly FlowLayoutPanel recentActivityList = new FlowLayoutPanel();
        private readonly FlowLayoutPanel upcomingReturnsList = new FlowLayoutPanel();

        public acceuil()
        {
            InitializeComponent();
            CreerBanniereBienvenue();
            CreerPanneauProchainsRetours();
            recentLoansGrid.Visible = false;
            recentActivityList.BackColor = Color.White;
            recentActivityList.FlowDirection = FlowDirection.TopDown;
            recentActivityList.WrapContents = false;
            recentActivityList.AutoScroll = true;
            recentActivityList.SizeChanged += (_, _) => AjusterLargeurLignes(recentActivityList);
            upcomingReturnsList.BackColor = Color.White;
            upcomingReturnsList.FlowDirection = FlowDirection.TopDown;
            upcomingReturnsList.WrapContents = false;
            upcomingReturnsList.AutoScroll = true;
            upcomingReturnsList.SizeChanged += (_, _) => AjusterLargeurLignes(upcomingReturnsList);
            recentActivityPanel.Controls.Add(recentActivityList);
            recentActivityPanel.SizeChanged += (_, _) => PositionnerListesActivite();
            upcomingReturnsPanel.SizeChanged += (_, _) => PositionnerListesActivite();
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
            dashboardHeaderPanel.SetBounds(0, 0, largeurContenu, 145);
            dashboardBrandLabel.Visible = false;
            dashboardWelcomeLabel.Visible = false;
            welcomeBannerPanel.SetBounds(0, 155, largeurContenu, 108);
            statisticsTable.Top = 279;
            int largeurDate = Math.Min(225, Math.Max(170, largeurContenu / 3));
            dashboardDatePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dashboardDatePanel.SetBounds(Math.Max(18, largeurContenu - largeurDate - 18), 18, largeurDate, 52);
            dashboardDatePanel.Visible = true;
            dashboardTitleLabel.Width = Math.Max(120,
                dashboardDatePanel.Left - dashboardTitleLabel.Left - 12);
            dashboardBrandLabel.Width = Math.Max(120,
                dashboardDatePanel.Left - dashboardBrandLabel.Left - 12);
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
                popularBooksPanel.Top = 1134;
                recentActivityPanel.Top = 1504;
                recentActivityPanel.Width = largeurContenu;
                upcomingReturnsPanel.SetBounds(0, 1859, largeurContenu, 340);
                categoryChartPanel.Top = 2214;
                dashboardContentPanel.Height = 2589;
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
                popularBooksPanel.Top = 714;
                recentActivityPanel.Top = 1084;
                if (largeurContenu >= 1100)
                {
                    int espace = 16;
                    int largeurActivite = (largeurContenu - espace) * 62 / 100;
                    recentActivityPanel.SetBounds(0, 1084, largeurActivite, 340);
                    upcomingReturnsPanel.SetBounds(largeurActivite + espace, 1084,
                                                   largeurContenu - largeurActivite - espace, 340);
                    categoryChartPanel.Top = 1439;
                    dashboardContentPanel.Height = 1814;
                }
                else
                {
                    recentActivityPanel.SetBounds(0, 1084, largeurContenu, 340);
                    upcomingReturnsPanel.SetBounds(0, 1439, largeurContenu, 340);
                    categoryChartPanel.Top = 1794;
                    dashboardContentPanel.Height = 2169;
                }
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
                valeurs[i].SetBounds(18, 44, largeurTexte, 62);
                sousTitres[i].SetBounds(18, 112, Math.Max(80, largeur - 36), 28);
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

                AfficherActiviteRecente(donnees.Tables["activite_recente"]!);
                AfficherProchainsRetours(donnees.Tables["prochains_retours"]!);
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

        private void CreerBanniereBienvenue()
        {
            welcomeBannerPanel.BackColor = Color.FromArgb(18, 68, 42);
            welcomeBannerPanel.Name = "welcomeBannerPanel";
            welcomeBannerPanel.Paint += (_, e) =>
            {
                using SolidBrush bande = new SolidBrush(Color.FromArgb(65, 255, 255, 255));
                using SolidBrush bandeClaire = new SolidBrush(Color.FromArgb(38, 255, 255, 255));
                Point[] premiereBande =
                {
                    new Point(welcomeBannerPanel.Width * 58 / 100, 0),
                    new Point(welcomeBannerPanel.Width * 65 / 100, 0),
                    new Point(welcomeBannerPanel.Width * 58 / 100, welcomeBannerPanel.Height),
                    new Point(welcomeBannerPanel.Width * 51 / 100, welcomeBannerPanel.Height)
                };
                Point[] secondeBande =
                {
                    new Point(welcomeBannerPanel.Width * 64 / 100, 0),
                    new Point(welcomeBannerPanel.Width * 68 / 100, 0),
                    new Point(welcomeBannerPanel.Width * 61 / 100, welcomeBannerPanel.Height),
                    new Point(welcomeBannerPanel.Width * 57 / 100, welcomeBannerPanel.Height)
                };
                e.Graphics.FillPolygon(bande, premiereBande);
                e.Graphics.FillPolygon(bandeClaire, secondeBande);
            };

            Label titre = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 20),
                Text = "Bienvenue dans votre bibliothèque"
            };
            Label sousTitre = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(218, 231, 220),
                Location = new Point(24, 66),
                Text = "Gérez votre bibliothèque en toute simplicité"
            };
            welcomeBannerPanel.Controls.Add(titre);
            welcomeBannerPanel.Controls.Add(sousTitre);
            dashboardContentPanel.Controls.Add(welcomeBannerPanel);
            welcomeBannerPanel.SendToBack();
        }

        private void CreerPanneauProchainsRetours()
        {
            upcomingReturnsPanel.BackColor = Color.White;
            upcomingReturnsPanel.BorderStyle = BorderStyle.FixedSingle;
            upcomingReturnsPanel.Name = "upcomingReturnsPanel";

            Label titre = new Label
            {
                Font = new Font("Georgia", 19F),
                ForeColor = Color.FromArgb(39, 67, 57),
                Location = new Point(22, 16),
                Size = new Size(320, 42),
                Text = "Prochains retours"
            };
            Label sousTitre = new Label
            {
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(91, 91, 86),
                Location = new Point(23, 57),
                Size = new Size(320, 28),
                Text = "Échéances des emprunts en cours"
            };
            Button voirTout = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 96, 130),
                Location = new Point(220, 24),
                Size = new Size(120, 32),
                Text = "Voir tout  →",
                UseVisualStyleBackColor = false
            };
            voirTout.FlatAppearance.BorderSize = 0;
            voirTout.Click += voirTousEmpruntsButton_Click;

            upcomingReturnsPanel.Controls.Add(titre);
            upcomingReturnsPanel.Controls.Add(sousTitre);
            upcomingReturnsPanel.Controls.Add(voirTout);
            upcomingReturnsPanel.Controls.Add(upcomingReturnsList);
            dashboardContentPanel.Controls.Add(upcomingReturnsPanel);
            PositionnerListesActivite();
        }

        private void PositionnerListesActivite()
        {
            recentActivityList.SetBounds(18, 96, Math.Max(0, recentActivityPanel.ClientSize.Width - 36),
                                         Math.Max(0, recentActivityPanel.ClientSize.Height - 108));
            upcomingReturnsList.SetBounds(18, 96, Math.Max(0, upcomingReturnsPanel.ClientSize.Width - 36),
                                          Math.Max(0, upcomingReturnsPanel.ClientSize.Height - 108));
        }

        private static void AjusterLargeurLignes(FlowLayoutPanel liste)
        {
            int largeur = Math.Max(0, liste.ClientSize.Width - 24);
            foreach (Control ligne in liste.Controls)
            {
                ligne.Width = largeur;
            }
        }

        private void AfficherActiviteRecente(DataTable activites)
        {
            recentActivityList.SuspendLayout();
            recentActivityList.Controls.Clear();
            foreach (DataRow activite in activites.Rows)
            {
                string statut = Convert.ToString(activite["statut"]) ?? string.Empty;
                string livre = Convert.ToString(activite["livre"]) ?? string.Empty;
                string membre = Convert.ToString(activite["membre"]) ?? string.Empty;
                DateTime date = Convert.ToDateTime(activite["date_activite"]);
                Panel ligne = new Panel
                {
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 0, 2),
                    Size = new Size(Math.Max(200, recentActivityList.ClientSize.Width - 24), 54)
                };
                Panel iconeFond = new Panel
                {
                    BackColor = Color.FromArgb(230, 239, 232),
                    Location = new Point(2, 11),
                    Size = new Size(32, 32)
                };
                Label icone = new Label
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI Symbol", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(39, 87, 59),
                    Text = statut == "Retourné" ? "↶" : "↗",
                    TextAlign = ContentAlignment.MiddleCenter
                };
                iconeFond.Controls.Add(icone);
                Label action = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(38, 42, 39),
                    Location = new Point(48, 4),
                    Size = new Size(Math.Max(100, ligne.Width - 160), 22),
                    Text = Convert.ToString(activite["type_activite"]) ?? "Emprunt"
                };
                Label detail = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Location = new Point(48, 27),
                    Size = new Size(Math.Max(100, ligne.Width - 160), 22),
                    Text = $"{livre} · {membre} · {statut}"
                };
                Label dateLabel = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Location = new Point(ligne.Width - 105, 13),
                    Size = new Size(98, 28),
                    Text = date.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("fr-FR")),
                    TextAlign = ContentAlignment.MiddleRight
                };
                ligne.Controls.Add(iconeFond);
                ligne.Controls.Add(action);
                ligne.Controls.Add(detail);
                ligne.Controls.Add(dateLabel);
                recentActivityList.Controls.Add(ligne);
            }

            if (activites.Rows.Count == 0)
            {
                recentActivityList.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Margin = new Padding(4, 12, 0, 0),
                    Text = "Aucune activité enregistrée."
                });
            }

            AjusterLargeurLignes(recentActivityList);
            recentActivityList.ResumeLayout(true);
        }

        private void AfficherProchainsRetours(DataTable retours)
        {
            upcomingReturnsList.SuspendLayout();
            upcomingReturnsList.Controls.Clear();
            CultureInfo francais = CultureInfo.GetCultureInfo("fr-FR");
            DateTime aujourdHui = DateTime.Today;

            foreach (DataRow retour in retours.Rows)
            {
                string livre = Convert.ToString(retour["livre"]) ?? string.Empty;
                string membre = Convert.ToString(retour["membre"]) ?? string.Empty;
                DateTime echeance = Convert.ToDateTime(retour["date_retour_prevue"]);
                string badge = echeance.Date == aujourdHui
                    ? "Aujourd’hui"
                    : echeance.Date == aujourdHui.AddDays(1)
                        ? "Demain"
                        : echeance.ToString("dd/MM/yyyy", francais);
                Panel ligne = new Panel
                {
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 0, 2),
                    Size = new Size(Math.Max(200, upcomingReturnsList.ClientSize.Width - 24), 48)
                };
                Label titre = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(38, 42, 39),
                    Location = new Point(4, 2),
                    Size = new Size(Math.Max(100, ligne.Width - 142), 22),
                    Text = livre
                };
                Label sousTitre = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Location = new Point(4, 24),
                    Size = new Size(Math.Max(100, ligne.Width - 142), 20),
                    Text = membre
                };
                Color couleurFond = echeance.Date == aujourdHui
                    ? Color.FromArgb(230, 239, 232)
                    : echeance.Date == aujourdHui.AddDays(1)
                        ? Color.FromArgb(225, 238, 247)
                        : Color.FromArgb(239, 231, 250);
                Color couleurTexte = echeance.Date == aujourdHui
                    ? Color.FromArgb(49, 85, 68)
                    : echeance.Date == aujourdHui.AddDays(1)
                        ? Color.FromArgb(39, 96, 130)
                        : Color.FromArgb(101, 69, 150);
                Label dateLabel = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    BackColor = couleurFond,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = couleurTexte,
                    Location = new Point(ligne.Width - 112, 9),
                    Size = new Size(106, 30),
                    Text = badge,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                ligne.Controls.Add(titre);
                ligne.Controls.Add(sousTitre);
                ligne.Controls.Add(dateLabel);
                upcomingReturnsList.Controls.Add(ligne);
            }

            if (retours.Rows.Count == 0)
            {
                upcomingReturnsList.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Margin = new Padding(4, 12, 0, 0),
                    Text = "Aucun retour à venir."
                });
            }

            AjusterLargeurLignes(upcomingReturnsList);
            upcomingReturnsList.ResumeLayout(true);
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
   
