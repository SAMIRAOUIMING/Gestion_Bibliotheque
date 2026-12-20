namespace mon_app
{
    partial class FormSuiviEmprunts
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            libraryLabel = new Label();
            titleLabel = new Label();
            descriptionLabel = new Label();
            contentPanel = new Panel();
            membreFilter = new ComboBox();
            statutFilter = new ComboBox();
            periodeFilter = new ComboBox();
            empruntsGrid = new DataGridView();
            idEmpruntColumn = new DataGridViewTextBoxColumn();
            idMembreColumn = new DataGridViewTextBoxColumn();
            membreColumn = new DataGridViewTextBoxColumn();
            livreColumn = new DataGridViewTextBoxColumn();
            dateEmpruntColumn = new DataGridViewTextBoxColumn();
            dateRetourPrevueColumn = new DataGridViewTextBoxColumn();
            dateRetourEffectiveColumn = new DataGridViewTextBoxColumn();
            statutColumn = new DataGridViewTextBoxColumn();
            contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)empruntsGrid).BeginInit();
            SuspendLayout();
            // 
            // libraryLabel
            // 
            libraryLabel.AutoSize = true;
            libraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            libraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            libraryLabel.Location = new Point(30, 20);
            libraryLabel.Name = "libraryLabel";
            libraryLabel.Size = new Size(405, 28);
            libraryLabel.TabIndex = 0;
            libraryLabel.Text = "B I B L I O T H È Q U E  M U N I C I P A L E";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Georgia", 32F);
            titleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            titleLabel.Location = new Point(28, 48);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(574, 72);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Suivi des emprunts";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(30, 118);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(530, 32);
            descriptionLabel.TabIndex = 2;
            descriptionLabel.Text = "Gérez la circulation des livres de la bibliothèque.";
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.White;
            contentPanel.BorderStyle = BorderStyle.FixedSingle;
            contentPanel.Controls.Add(membreFilter);
            contentPanel.Controls.Add(statutFilter);
            contentPanel.Controls.Add(periodeFilter);
            contentPanel.Controls.Add(empruntsGrid);
            contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            contentPanel.Location = new Point(30, 180);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1120, 550);
            contentPanel.TabIndex = 3;
            // 
            // membreFilter
            // 
            membreFilter.BackColor = Color.White;
            membreFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            membreFilter.Font = new Font("Segoe UI", 11F);
            membreFilter.ForeColor = Color.FromArgb(45, 50, 47);
            membreFilter.FormattingEnabled = true;
            membreFilter.Items.AddRange(new object[] { "Tous les membres" });
            membreFilter.Location = new Point(24, 22);
            membreFilter.Name = "membreFilter";
            membreFilter.Size = new Size(321, 38);
            membreFilter.TabIndex = 0;
            membreFilter.SelectedIndex = 0;
            membreFilter.SelectedIndexChanged += filters_Changed;
            // 
            // statutFilter
            // 
            statutFilter.BackColor = Color.White;
            statutFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            statutFilter.Font = new Font("Segoe UI", 11F);
            statutFilter.ForeColor = Color.FromArgb(45, 50, 47);
            statutFilter.FormattingEnabled = true;
            statutFilter.Items.AddRange(new object[] { "Tous les statuts", "En cours", "En retard", "Retourné" });
            statutFilter.Location = new Point(365, 22);
            statutFilter.Name = "statutFilter";
            statutFilter.Size = new Size(320, 38);
            statutFilter.TabIndex = 1;
            statutFilter.SelectedIndex = 0;
            statutFilter.SelectedIndexChanged += filters_Changed;
            // 
            // periodeFilter
            // 
            periodeFilter.BackColor = Color.White;
            periodeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            periodeFilter.Font = new Font("Segoe UI", 11F);
            periodeFilter.ForeColor = Color.FromArgb(45, 50, 47);
            periodeFilter.FormattingEnabled = true;
            periodeFilter.Items.AddRange(new object[] { "Toute la période", "30 derniers jours", "90 derniers jours", "Cette année" });
            periodeFilter.Location = new Point(706, 22);
            periodeFilter.Name = "periodeFilter";
            periodeFilter.Size = new Size(385, 38);
            periodeFilter.TabIndex = 2;
            periodeFilter.SelectedIndex = 0;
            periodeFilter.SelectedIndexChanged += filters_Changed;
            // 
            // empruntsGrid
            // 
            empruntsGrid.AllowUserToAddRows = false;
            empruntsGrid.AllowUserToDeleteRows = false;
            empruntsGrid.AllowUserToOrderColumns = false;
            empruntsGrid.AutoGenerateColumns = false;
            empruntsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            empruntsGrid.BackgroundColor = Color.White;
            empruntsGrid.BorderStyle = BorderStyle.None;
            empruntsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            empruntsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            empruntsGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            empruntsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(246, 244, 238);
            empruntsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            empruntsGrid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            empruntsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(70, 77, 73);
            empruntsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 244, 238);
            empruntsGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(70, 77, 73);
            empruntsGrid.ColumnHeadersHeight = 48;
            empruntsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            empruntsGrid.Columns.AddRange(new DataGridViewColumn[] { idEmpruntColumn, idMembreColumn, membreColumn, livreColumn, dateEmpruntColumn, dateRetourPrevueColumn, dateRetourEffectiveColumn, statutColumn });
            empruntsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            empruntsGrid.DefaultCellStyle.ForeColor = Color.FromArgb(55, 60, 56);
            empruntsGrid.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            empruntsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(36, 63, 54);
            empruntsGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            empruntsGrid.EnableHeadersVisualStyles = false;
            empruntsGrid.GridColor = Color.FromArgb(232, 226, 216);
            empruntsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 244);
            empruntsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            empruntsGrid.Location = new Point(0, 88);
            empruntsGrid.MultiSelect = false;
            empruntsGrid.Name = "empruntsGrid";
            empruntsGrid.ReadOnly = true;
            empruntsGrid.RowHeadersVisible = false;
            empruntsGrid.RowHeadersWidth = 62;
            empruntsGrid.RowTemplate.Height = 62;
            empruntsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            empruntsGrid.Size = new Size(1118, 460);
            empruntsGrid.TabIndex = 3;
            empruntsGrid.CellFormatting += empruntsGrid_CellFormatting;
            // 
            // idEmpruntColumn
            // 
            idEmpruntColumn.DataPropertyName = "id_Emprunt";
            idEmpruntColumn.Name = "id_Emprunt";
            idEmpruntColumn.ReadOnly = true;
            idEmpruntColumn.Visible = false;
            // 
            // idMembreColumn
            // 
            idMembreColumn.DataPropertyName = "id_membre";
            idMembreColumn.Name = "id_membre";
            idMembreColumn.ReadOnly = true;
            idMembreColumn.Visible = false;
            // 
            // membreColumn
            // 
            membreColumn.DataPropertyName = "membre";
            membreColumn.HeaderText = "Membre";
            membreColumn.Name = "membre";
            membreColumn.ReadOnly = true;
            membreColumn.Width = 150;
            // 
            // livreColumn
            // 
            livreColumn.DataPropertyName = "livre";
            livreColumn.HeaderText = "Livre";
            livreColumn.Name = "livre";
            livreColumn.ReadOnly = true;
            livreColumn.Width = 170;
            // 
            // dateEmpruntColumn
            // 
            dateEmpruntColumn.DataPropertyName = "date_emprunt";
            dateEmpruntColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            dateEmpruntColumn.HeaderText = "Date d’emprunt";
            dateEmpruntColumn.Name = "date_emprunt";
            dateEmpruntColumn.ReadOnly = true;
            dateEmpruntColumn.Width = 170;
            // 
            // dateRetourPrevueColumn
            // 
            dateRetourPrevueColumn.DataPropertyName = "date_retour_prevue";
            dateRetourPrevueColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            dateRetourPrevueColumn.HeaderText = "Retour prévu";
            dateRetourPrevueColumn.Name = "date_retour_prevue";
            dateRetourPrevueColumn.ReadOnly = true;
            dateRetourPrevueColumn.Width = 170;
            // 
            // dateRetourEffectiveColumn
            // 
            dateRetourEffectiveColumn.DataPropertyName = "date_retour_effective";
            dateRetourEffectiveColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            dateRetourEffectiveColumn.HeaderText = "Retour effectif";
            dateRetourEffectiveColumn.Name = "date_retour_effective";
            dateRetourEffectiveColumn.ReadOnly = true;
            dateRetourEffectiveColumn.Width = 175;
            // 
            // statutColumn
            // 
            statutColumn.DataPropertyName = "statut";
            statutColumn.HeaderText = "Statut";
            statutColumn.Name = "statut";
            statutColumn.ReadOnly = true;
            statutColumn.Width = 130;
            // 
            // FormSuiviEmprunts
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(1190, 770);
            Controls.Add(contentPanel);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(libraryLabel);
            MinimumSize = new Size(1100, 650);
            Name = "FormSuiviEmprunts";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Suivi des emprunts";
            contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)empruntsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label libraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Panel contentPanel;
        private ComboBox membreFilter;
        private ComboBox statutFilter;
        private ComboBox periodeFilter;
        private DataGridView empruntsGrid;
        private DataGridViewTextBoxColumn idEmpruntColumn;
        private DataGridViewTextBoxColumn idMembreColumn;
        private DataGridViewTextBoxColumn membreColumn;
        private DataGridViewTextBoxColumn livreColumn;
        private DataGridViewTextBoxColumn dateEmpruntColumn;
        private DataGridViewTextBoxColumn dateRetourPrevueColumn;
        private DataGridViewTextBoxColumn dateRetourEffectiveColumn;
        private DataGridViewTextBoxColumn statutColumn;
    }
}
