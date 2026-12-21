using Microsoft.Data.SqlClient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Data;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;

namespace mon_app
{
    public partial class FormStatistiques : Form
    {
        private static readonly Color[] CouleursBarres =
        {
            Color.FromArgb(52, 88, 73),
            Color.FromArgb(101, 130, 116),
            Color.FromArgb(182, 146, 98),
            Color.FromArgb(157, 91, 70),
            Color.FromArgb(132, 154, 140),
            Color.FromArgb(204, 177, 137)
        };

        private DataSet? _donnees;
        private DataTable? _empruntsEnRetard;

        public FormStatistiques()
        {
            InitializeComponent();
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            scrollPanel.ClientSizeChanged += scrollPanel_ClientSizeChanged;
            AjusterLargeurContenu();
        }

        private void scrollPanel_ClientSizeChanged(object? sender, EventArgs e)
        {
            AjusterLargeurContenu();
        }

        private void AjusterLargeurContenu()
        {
            contentPanel.Width = scrollPanel.ClientSize.Width;
        }

        private async void FormStatistiques_Load(object? sender, EventArgs e)
        {
            await ChargerStatistiquesAsync();
        }

        private async Task ChargerStatistiquesAsync()
        {
            try
            {
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    (DataSet donnees, DataTable empruntsEnRetard) = await Task.Run(() =>
                        (Data.ChargerTableauDeBord(), Data.ListeSuiviEmprunts(null, "En retard", null, null)));
                    _donnees = donnees;
                    _empruntsEnRetard = empruntsEnRetard;
                });

                DataRow indicateurs = _donnees!.Tables["indicateurs"]!.Rows[0];
                AjouterIndicateur("Nombre total de livres", Convert.ToInt32(indicateurs["total_livres"]), "Exemplaires au catalogue", Color.FromArgb(230, 239, 232), CouleursBarres[0]);
                AjouterIndicateur("Nombre de membres", Convert.ToInt32(indicateurs["total_membres"]), "Membres inscrits", Color.FromArgb(243, 234, 215), Color.FromArgb(133, 95, 53));
                AjouterIndicateur("Emprunts en cours", Convert.ToInt32(indicateurs["emprunts_en_cours"]), "Dans le délai de retour", Color.FromArgb(230, 239, 232), CouleursBarres[0]);
                AjouterIndicateur("Emprunts en retard", Convert.ToInt32(indicateurs["emprunts_en_retard"]), "À relancer", Color.FromArgb(248, 229, 221), CouleursBarres[3]);

                AfficherLivresPopulaires(_donnees!.Tables["livres_populaires"]!);
                overdueGrid.DataSource = _empruntsEnRetard;
                categoriesChart.Invalidate();
            }
            catch (SqlException ex)
            {
                statusLabel.Text = "Impossible de charger les statistiques depuis la base de données.";
                statusLabel.Visible = true;
                MessageBox.Show(this,
                    $"Impossible de charger les statistiques depuis la base de données.\n\n{ex.Message}",
                    "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AjouterIndicateur(string titre, int valeur, string sousTitre, Color couleurIcone, Color couleurValeur)
        {
            Panel carte = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 14)
            };

            Label titreLabel = new Label
            {
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(38, 42, 39),
                Location = new Point(24, 24),
                Size = new Size(330, 34),
                Text = titre
            };
            Label valeurLabel = new Label
            {
                Font = new Font("Georgia", 25F),
                ForeColor = couleurValeur,
                Location = new Point(24, 64),
                Size = new Size(280, 62),
                Text = valeur.ToString("N0", CultureInfo.GetCultureInfo("fr-FR"))
            };
            Label sousTitreLabel = new Label
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(91, 91, 86),
                Location = new Point(24, 132),
                Size = new Size(330, 34),
                Text = sousTitre
            };
            Panel iconePanel = new Panel
            {
                BackColor = couleurIcone,
                Location = new Point(370, 20),
                Size = new Size(54, 54)
            };
            Label icone = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Symbol", 16F),
                ForeColor = couleurValeur,
                Text = "▤",
                TextAlign = ContentAlignment.MiddleCenter
            };

            iconePanel.Controls.Add(icone);
            carte.Controls.Add(titreLabel);
            carte.Controls.Add(valeurLabel);
            carte.Controls.Add(sousTitreLabel);
            carte.Controls.Add(iconePanel);
            indicatorsTable.Controls.Add(carte);
        }

        private void AfficherLivresPopulaires(DataTable livres)
        {
            topBooksList.Controls.Clear();
            for (int i = 0; i < livres.Rows.Count; i++)
            {
                DataRow livre = livres.Rows[i];
                Panel ligne = new Panel
                {
                    BackColor = Color.White,
                    Margin = new Padding(0),
                    Size = new Size(topBooksList.ClientSize.Width - 8, 54)
                };
                Label rang = new Label
                {
                    BackColor = Color.FromArgb(245, 239, 226),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Location = new Point(0, 7),
                    Size = new Size(38, 38),
                    Text = (i + 1).ToString(CultureInfo.GetCultureInfo("fr-FR")),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                Label titre = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Location = new Point(52, 1),
                    Size = new Size(Math.Max(180, ligne.Width - 270), 26),
                    Text = Convert.ToString(livre["titre"]) ?? string.Empty
                };
                Label auteur = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Location = new Point(52, 27),
                    Size = new Size(Math.Max(180, ligne.Width - 270), 24),
                    Text = Convert.ToString(livre["auteur"]) ?? string.Empty
                };
                Label nombre = new Label
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(70, 77, 73),
                    Location = new Point(ligne.Width - 205, 9),
                    Size = new Size(195, 34),
                    Text = $"{Convert.ToInt32(livre["nombre_emprunts"]).ToString("N0", CultureInfo.GetCultureInfo("fr-FR"))} emprunts",
                    TextAlign = ContentAlignment.MiddleRight
                };
                ligne.Controls.Add(rang);
                ligne.Controls.Add(titre);
                ligne.Controls.Add(auteur);
                ligne.Controls.Add(nombre);
                if (i < livres.Rows.Count - 1)
                {
                    ligne.Paint += (_, e) =>
                    {
                        using Pen pen = new Pen(Color.FromArgb(232, 226, 216));
                        e.Graphics.DrawLine(pen, 0, ligne.Height - 1, ligne.Width, ligne.Height - 1);
                    };
                }
                topBooksList.Controls.Add(ligne);
            }

            if (livres.Rows.Count == 0)
            {
                topBooksList.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(91, 91, 86),
                    Text = "Aucun emprunt enregistré."
                });
            }
        }

        private void overdueGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= overdueGrid.Columns.Count)
            {
                return;
            }

            if (overdueGrid.Columns[e.ColumnIndex].Name == "statut")
            {
                e.CellStyle.ForeColor = Color.FromArgb(145, 62, 43);
                e.CellStyle.BackColor = Color.FromArgb(248, 229, 221);
                e.CellStyle.SelectionForeColor = Color.FromArgb(145, 62, 43);
                e.CellStyle.SelectionBackColor = Color.FromArgb(248, 229, 221);
            }
        }

        private void categoriesChart_Paint(object? sender, PaintEventArgs e)
        {
            if (_donnees?.Tables["categories"] is not DataTable categories)
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = categoriesChart.ClientRectangle;
            int left = 54;
            int top = 18;
            int bottom = bounds.Height - 48;
            int right = bounds.Width - 10;
            int plotHeight = Math.Max(1, bottom - top);
            int plotWidth = Math.Max(1, right - left);
            int maximum = 0;
            foreach (DataRow row in categories.Rows)
            {
                maximum = Math.Max(maximum, Convert.ToInt32(row["nombre_exemplaires"]));
            }

            maximum = Math.Max(1, maximum);
            using Font axisFont = new Font("Segoe UI", 8.5F);
            using Font categoryFont = new Font("Segoe UI", 9F);
            using Brush axisBrush = new SolidBrush(Color.FromArgb(91, 91, 86));
            using Pen gridPen = new Pen(Color.FromArgb(232, 226, 216));
            for (int tick = 0; tick <= 4; tick++)
            {
                int y = bottom - (plotHeight * tick / 4);
                int value = maximum * tick / 4;
                graphics.DrawLine(gridPen, left, y, right, y);
                string label = value.ToString(CultureInfo.GetCultureInfo("fr-FR"));
                SizeF size = graphics.MeasureString(label, axisFont);
                graphics.DrawString(label, axisFont, axisBrush, left - size.Width - 10, y - size.Height / 2);
            }

            if (categories.Rows.Count == 0)
            {
                graphics.DrawString("Aucune catégorie enregistrée.", axisFont, axisBrush, left, top + 12);
                return;
            }

            float slotWidth = plotWidth / (float)categories.Rows.Count;
            float barWidth = Math.Min(82, slotWidth * 0.55F);
            for (int i = 0; i < categories.Rows.Count; i++)
            {
                DataRow row = categories.Rows[i];
                int quantity = Convert.ToInt32(row["nombre_exemplaires"]);
                float height = quantity == 0 ? 2 : plotHeight * quantity / maximum;
                float x = left + slotWidth * i + (slotWidth - barWidth) / 2;
                float y = bottom - height;
                using Brush barBrush = new SolidBrush(CouleursBarres[i % CouleursBarres.Length]);
                using GraphicsPath path = new GraphicsPath();
                path.AddArc(x, y, 10, 10, 180, 90);
                path.AddArc(x + barWidth - 10, y, 10, 10, 270, 90);
                path.AddLine(x + barWidth, y + 5, x + barWidth, bottom);
                path.AddLine(x + barWidth, bottom, x, bottom);
                path.CloseFigure();
                graphics.FillPath(barBrush, path);

                string categorie = Convert.ToString(row["categorie"]) ?? string.Empty;
                SizeF labelSize = graphics.MeasureString(categorie, categoryFont);
                float labelX = left + slotWidth * i + (slotWidth - labelSize.Width) / 2;
                graphics.DrawString(categorie, categoryFont, axisBrush, labelX, bottom + 8);
            }
        }

        private void exportCsvButton_Click(object? sender, EventArgs e)
        {
            if (_donnees is null || _empruntsEnRetard is null)
            {
                MessageBox.Show(this, "Les statistiques doivent être chargées avant l’export.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialogue = new SaveFileDialog
            {
                AddExtension = true,
                DefaultExt = "csv",
                FileName = $"statistiques_bibliotheque_{DateTime.Now:yyyyMMdd}.csv",
                Filter = "Fichier CSV (*.csv)|*.csv",
                Title = "Exporter les statistiques en CSV"
            };

            if (dialogue.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                File.WriteAllText(dialogue.FileName, ConstruireCsv(), new UTF8Encoding(true));
                AfficherStatut("Export CSV enregistré.");
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"Impossible d’écrire le fichier CSV.\n\n{ex.Message}", "Erreur d’export", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"L’accès au fichier CSV a été refusé.\n\n{ex.Message}", "Erreur d’export", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ConstruireCsv()
        {
            StringBuilder csv = new StringBuilder();
            csv.AppendLine("Section;Libellé;Valeur");
            DataRow indicateurs = _donnees!.Tables["indicateurs"]!.Rows[0];
            AjouterLigneCsv(csv, "Indicateurs", "Nombre total de livres", indicateurs["total_livres"]);
            AjouterLigneCsv(csv, "Indicateurs", "Nombre de membres", indicateurs["total_membres"]);
            AjouterLigneCsv(csv, "Indicateurs", "Emprunts en cours", indicateurs["emprunts_en_cours"]);
            AjouterLigneCsv(csv, "Indicateurs", "Emprunts en retard", indicateurs["emprunts_en_retard"]);

            foreach (DataRow row in _donnees.Tables["livres_populaires"]!.Rows)
            {
                AjouterLigneCsv(csv, "Livres populaires", Convert.ToString(row["titre"]), $"{row["nombre_emprunts"]} emprunts — {row["auteur"]}");
            }
            foreach (DataRow row in _empruntsEnRetard!.Rows)
            {
                AjouterLigneCsv(csv, "Emprunts en retard", $"{row["membre"]} — {row["livre"]}", Convert.ToDateTime(row["date_emprunt"]).ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("fr-FR")));
            }
            foreach (DataRow row in _donnees.Tables["categories"]!.Rows)
            {
                AjouterLigneCsv(csv, "Livres par catégorie", Convert.ToString(row["categorie"]), row["nombre_exemplaires"]);
            }

            return csv.ToString();
        }

        private static void AjouterLigneCsv(StringBuilder csv, string section, string? libelle, object? valeur)
        {
            csv.Append(EchapperCsv(section)).Append(';')
                .Append(EchapperCsv(libelle ?? string.Empty)).Append(';')
                .Append(EchapperCsv(Convert.ToString(valeur, CultureInfo.GetCultureInfo("fr-FR")) ?? string.Empty))
                .AppendLine();
        }

        private static string EchapperCsv(string valeur)
        {
            return $"\"{valeur.Replace("\"", "\"\"")}\"";
        }

        private void exportPdfButton_Click(object? sender, EventArgs e)
        {
            if (_empruntsEnRetard is null)
            {
                MessageBox.Show(this, "Les statistiques doivent être chargées avant l’export.",
                    "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialogue = new SaveFileDialog
            {
                AddExtension = true,
                DefaultExt = "pdf",
                FileName = $"emprunts_en_retard_{DateTime.Now:yyyyMMdd}.pdf",
                Filter = "Fichier PDF (*.pdf)|*.pdf",
                Title = "Exporter les emprunts en retard en PDF"
            };

            if (dialogue.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Text("Emprunts en retard")
                            .SemiBold().FontSize(18).FontColor("#243F36");

                        page.Content().PaddingTop(15).Column(column =>
                        {
                            column.Item().Text($"Liste générée le {DateTime.Now:dd/MM/yyyy à HH:mm}")
                                .FontSize(9).FontColor("#5B5B56");

                            if (_empruntsEnRetard.Rows.Count == 0)
                            {
                                column.Item().PaddingTop(20).Text("Aucun emprunt en retard.");
                                return;
                            }

                            column.Item().PaddingTop(15).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CelluleEnTete).Text("Membre");
                                    header.Cell().Element(CelluleEnTete).Text("Livre");
                                    header.Cell().Element(CelluleEnTete).Text("Retour prévu");
                                    header.Cell().Element(CelluleEnTete).Text("Statut");
                                });

                                foreach (DataRow emprunt in _empruntsEnRetard.Rows)
                                {
                                    table.Cell().Element(CelluleTableau)
                                        .Text(Convert.ToString(emprunt["membre"]));
                                    table.Cell().Element(CelluleTableau)
                                        .Text(Convert.ToString(emprunt["livre"]));
                                    table.Cell().Element(CelluleTableau)
                                        .Text(Convert.ToDateTime(emprunt["date_retour_prevue"])
                                            .ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("fr-FR")));
                                    table.Cell().Element(CelluleTableau)
                                        .Text("En retard");
                                }
                            });
                        });

                        page.Footer().AlignCenter().Text(text =>
                        {
                            text.Span("Page ");
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                    });
                }).GeneratePdf(dialogue.FileName);

                AfficherStatut("Export PDF enregistré.");
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"Impossible d’écrire le fichier PDF.\n\n{ex.Message}",
                    "Erreur d’export", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"L’accès au fichier PDF a été refusé.\n\n{ex.Message}",
                    "Erreur d’export", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static QuestPDF.Infrastructure.IContainer CelluleEnTete(QuestPDF.Infrastructure.IContainer container)
        {
            return container.Background("#E7F1E8").Padding(6).BorderBottom(1)
                .BorderColor("#243F36");
        }

        private static QuestPDF.Infrastructure.IContainer CelluleTableau(QuestPDF.Infrastructure.IContainer container)
        {
            return container.BorderBottom(1).BorderColor("#E8E2D8").Padding(6);
        }

        private void AfficherStatut(string message)
        {
            statusLabel.Text = message;
            statusLabel.Visible = true;
            indicatorsTable.Top = 340;
            contentPanel.ScrollControlIntoView(statusLabel);
        }
    }
}
