using Microsoft.Data.SqlClient;
using System.Data;

namespace mon_app
{
    public partial class FormLivre : Form
    {
        private bool filtresCharges;
        private readonly PaginationGrille pagination;

        public FormLivre()
        {
            InitializeComponent();
            pagination = new PaginationGrille(this, dataGridlivre);
            pagination.PageChanged += async (_, _) => await ChargerGrilleAsync();
            RaccourcisClavier.ConfigurerListe(this, () => textBox1.Focus(),
                () => addBookButton.PerformClick(), () => _ = ChargerGrilleAsync());
            filterPanel.SizeChanged += OrganiserFiltres;
            OrganiserFiltres(this, EventArgs.Empty);
            Load += async (_, _) =>
            {
                await ChargerFiltresAsync();
                filtresCharges = true;
                await ChargerGrilleAsync();
            };
        }

        private void OrganiserFiltres(object? sender, EventArgs e)
        {
            const int marge = 24;
            const int espacement = 10;
            const int positionLigne1 = 23;
            const int positionLigne2 = 100;
            int largeurDisponible = filterPanel.ClientSize.Width - marge * 2 - espacement * 2;
            int largeurColonne = largeurDisponible / 3;
            int largeurDerniereColonne = largeurDisponible - largeurColonne * 2;

            textBox1.SetBounds(marge, positionLigne1, largeurColonne, 32);
            authorFilter.SetBounds(marge + largeurColonne + espacement, positionLigne1, largeurColonne, 33);
            categoryFilter.SetBounds(marge + (largeurColonne + espacement) * 2,
                                     positionLigne1, largeurDerniereColonne, 33);
            yearFilter.SetBounds(marge, positionLigne2, largeurColonne, 33);
            availableOnlyCheckBox.Location = new Point(marge + largeurColonne + espacement, positionLigne2 + 4);
        }

        private async Task ChargerFiltresAsync()
        {
            try
            {
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    (DataTable auteurs, DataTable categories, DataTable annees) = await Task.Run(() =>
                        (Data.ListeAuteurs(), Data.ListeCategories(), Data.ListeAnneesLivres()));
                    ChargerCombo(authorFilter, auteurs, "id_Auteur", "auteur", "Tous les auteurs");
                    ChargerCombo(categoryFilter, categories, "id_categorie", "categorie", "Toutes les catégories");

                    yearFilter.Items.Clear();
                    yearFilter.Items.Add("Toutes les années");
                    foreach (DataRow ligne in annees.Rows)
                    {
                        if (!ligne.IsNull("annee_publication"))
                        {
                            yearFilter.Items.Add(Convert.ToInt32(ligne["annee_publication"]));
                        }
                    }
                    yearFilter.SelectedIndex = 0;
                });
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ChargerCombo(ComboBox comboBox, DataTable donnees,
                                         string colonneId, string colonneTexte, string optionTout)
        {
            DataRow option = donnees.NewRow();
            option[colonneId] = DBNull.Value;
            option[colonneTexte] = optionTout;
            donnees.Rows.InsertAt(option, 0);
            comboBox.DataSource = donnees;
            comboBox.DisplayMember = colonneTexte;
            comboBox.ValueMember = colonneId;
            comboBox.SelectedIndex = 0;
        }

        private async Task ChargerGrilleAsync()
        {
            try
            {
                int? annee = yearFilter.SelectedIndex > 0
                    ? Convert.ToInt32(yearFilter.SelectedItem)
                    : null;
                string recherche = textBox1.Text.Trim();
                int? idAuteur = IdFiltre(authorFilter);
                int? idCategorie = IdFiltre(categoryFilter);
                bool disponiblesUniquement = availableOnlyCheckBox.Checked;

                PageDonnees page = default!;
                await IndicateurChargement.ExecuterAsync(this, async () =>
                {
                    page = await Task.Run(() => Data.ListeLivresPage(
                        recherche, idAuteur, idCategorie, annee, disponiblesUniquement,
                        pagination.PageIndex, PaginationGrille.TaillePage));
                });
                if (pagination.DefinirTotal(page.Total))
                {
                    page = await Task.Run(() => Data.ListeLivresPage(
                        recherche, idAuteur, idCategorie, annee, disponiblesUniquement,
                        pagination.PageIndex, PaginationGrille.TaillePage));
                    pagination.DefinirTotal(page.Total);
                }
                dataGridlivre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridlivre.DataSource = page.Donnees;

                dataGridlivre.Columns["id_livre"].Visible = false;
                dataGridlivre.Columns["titre"].HeaderText = "Titre";
                dataGridlivre.Columns["auteur"].HeaderText = "Auteur";
                dataGridlivre.Columns["categorie"].HeaderText = "Catégorie";
                dataGridlivre.Columns["annee_publication"].HeaderText = "Année";
                dataGridlivre.Columns["prix"].HeaderText = "Prix";
                dataGridlivre.Columns["prix"].DefaultCellStyle.Format = "0.00 €";
                dataGridlivre.Columns["nb_exemplaires"].HeaderText = "Exemplaires";

                AjouterColonnesActions();

                dataGridlivre.Columns["titre"].FillWeight = 180;
                dataGridlivre.Columns["auteur"].FillWeight = 130;
                dataGridlivre.Columns["categorie"].FillWeight = 120;
                dataGridlivre.Columns["annee_publication"].FillWeight = 70;
                dataGridlivre.Columns["prix"].FillWeight = 75;
                dataGridlivre.Columns["nb_exemplaires"].FillWeight = 95;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AjouterColonnesActions()
        {
            if (!dataGridlivre.Columns.Contains("modifierAction"))
            {
                dataGridlivre.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "modifierAction",
                    HeaderText = "Actions",
                    Text = "Modifier",
                    UseColumnTextForButtonValue = true,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Width = 120
                });
                dataGridlivre.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "supprimerAction",
                    HeaderText = "",
                    Text = "Supprimer",
                    UseColumnTextForButtonValue = true,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Width = 120
                });
            }
        }

        private static int? IdFiltre(ComboBox comboBox)
        {
            object? valeur = comboBox.SelectedValue;
            return valeur == null || valeur == DBNull.Value ? null : Convert.ToInt32(valeur);
        }

        private async void addBookButton_Click(object sender, EventArgs e)
        {
            using FormAjouterLivre formulaire = new FormAjouterLivre();
            if (formulaire.ShowDialog(this) == DialogResult.OK)
            {
                await ChargerGrilleAsync();
            }
        }

        private async void dataGridlivre_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            int idLivre = Convert.ToInt32(dataGridlivre.Rows[e.RowIndex].Cells["id_livre"].Value);
            if (dataGridlivre.Columns[e.ColumnIndex].Name == "modifierAction")
            {
                try
                {
                    using FormModifierlivre formulaire = new FormModifierlivre(idLivre);
                    if (formulaire.ShowDialog(this) == DialogResult.OK)
                    {
                        await ChargerGrilleAsync();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Erreur base de données :\n" + ex.Message, "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (dataGridlivre.Columns[e.ColumnIndex].Name == "supprimerAction")
            {
                await SupprimerLivreAsync(idLivre);
            }
        }

        private async Task SupprimerLivreAsync(int idLivre)
        {
            DialogResult confirmation = MessageBox.Show(
                this, "Voulez-vous vraiment supprimer ce livre ?", "Confirmer la suppression",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!Data.SupprimerLivre(idLivre))
                {
                    MessageBox.Show("Ce livre n'existe plus.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                await ChargerGrilleAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Impossible de supprimer ce livre :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void filters_Changed(object? sender, EventArgs e)
        {
            if (filtresCharges)
            {
                pagination.Reinitialiser();
                await ChargerGrilleAsync();
            }
        }

        private void dataGridlivre_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dataGridlivre.Columns.Contains("modifierAction"))
            {
                return;
            }
            AjouterColonnesActions();
        }
    }
}