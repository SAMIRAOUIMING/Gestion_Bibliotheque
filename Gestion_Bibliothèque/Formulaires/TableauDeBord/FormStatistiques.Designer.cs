namespace mon_app
{
    partial class FormStatistiques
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
            scrollPanel = new Panel();
            contentPanel = new Panel();
            libraryLabel = new Label();
            titleLabel = new Label();
            descriptionLabel = new Label();
            exportCsvButton = new Button();
            exportPdfButton = new Button();
            statusLabel = new Label();
            indicatorsTable = new TableLayoutPanel();
            topBooksPanel = new Panel();
            topBooksTitleLabel = new Label();
            topBooksSubtitleLabel = new Label();
            topBooksList = new FlowLayoutPanel();
            overduePanel = new Panel();
            overdueTitleLabel = new Label();
            overdueSubtitleLabel = new Label();
            overdueGrid = new DataGridView();
            memberColumn = new DataGridViewTextBoxColumn();
            bookColumn = new DataGridViewTextBoxColumn();
            loanDateColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            categoriesPanel = new Panel();
            categoriesTitleLabel = new Label();
            categoriesSubtitleLabel = new Label();
            categoriesChart = new Panel();
            ((System.ComponentModel.ISupportInitialize)overdueGrid).BeginInit();
            categoriesPanel.SuspendLayout();
            overduePanel.SuspendLayout();
            topBooksPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            scrollPanel.SuspendLayout();
            SuspendLayout();
            // 
            // scrollPanel
            // 
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.FromArgb(247, 243, 235);
            scrollPanel.Controls.Add(contentPanel);
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.Name = "scrollPanel";
            scrollPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            contentPanel.BackColor = Color.FromArgb(247, 243, 235);
            contentPanel.Controls.Add(libraryLabel);
            contentPanel.Controls.Add(titleLabel);
            contentPanel.Controls.Add(descriptionLabel);
            contentPanel.Controls.Add(exportCsvButton);
            contentPanel.Controls.Add(exportPdfButton);
            contentPanel.Controls.Add(statusLabel);
            contentPanel.Controls.Add(indicatorsTable);
            contentPanel.Controls.Add(topBooksPanel);
            contentPanel.Controls.Add(overduePanel);
            contentPanel.Controls.Add(categoriesPanel);
            contentPanel.Location = new Point(0, 0);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1160, 2115);
            contentPanel.TabIndex = 0;
            // 
            // libraryLabel
            // 
            libraryLabel.AutoSize = true;
            libraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            libraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            libraryLabel.Location = new Point(22, 18);
            libraryLabel.Name = "libraryLabel";
            libraryLabel.Size = new Size(300, 28);
            libraryLabel.TabIndex = 0;
            libraryLabel.Text = "BIBLIOTHÈQUE MUNICIPALE";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Georgia", 32F);
            titleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            titleLabel.Location = new Point(20, 50);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(650, 72);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Statistiques et export";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(22, 130);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(610, 32);
            descriptionLabel.TabIndex = 2;
            descriptionLabel.Text = "Analysez l’activité et exportez les données de circulation.";
            // 
            // exportCsvButton
            // 
            exportCsvButton.BackColor = Color.White;
            exportCsvButton.FlatAppearance.BorderColor = Color.FromArgb(221, 214, 201);
            exportCsvButton.FlatStyle = FlatStyle.Flat;
            exportCsvButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            exportCsvButton.ForeColor = Color.FromArgb(36, 63, 54);
            exportCsvButton.Location = new Point(22, 185);
            exportCsvButton.Name = "exportCsvButton";
            exportCsvButton.Size = new Size(245, 58);
            exportCsvButton.TabIndex = 3;
            exportCsvButton.Text = "Exporter en CSV";
            exportCsvButton.UseVisualStyleBackColor = false;
            exportCsvButton.Click += exportCsvButton_Click;
            // 
            // exportPdfButton
            // 
            exportPdfButton.BackColor = Color.FromArgb(36, 63, 54);
            exportPdfButton.FlatAppearance.BorderSize = 0;
            exportPdfButton.FlatStyle = FlatStyle.Flat;
            exportPdfButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            exportPdfButton.ForeColor = Color.White;
            exportPdfButton.Location = new Point(282, 185);
            exportPdfButton.Name = "exportPdfButton";
            exportPdfButton.Size = new Size(245, 58);
            exportPdfButton.TabIndex = 4;
            exportPdfButton.Text = "Exporter en PDF";
            exportPdfButton.UseVisualStyleBackColor = false;
            exportPdfButton.Click += exportPdfButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.BackColor = Color.FromArgb(230, 239, 232);
            statusLabel.BorderStyle = BorderStyle.FixedSingle;
            statusLabel.Font = new Font("Segoe UI", 10F);
            statusLabel.ForeColor = Color.FromArgb(49, 85, 68);
            statusLabel.Location = new Point(22, 260);
            statusLabel.Name = "statusLabel";
            statusLabel.Padding = new Padding(12, 0, 0, 0);
            statusLabel.Size = new Size(1116, 62);
            statusLabel.TabIndex = 5;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Visible = false;
            // 
            // indicatorsTable
            // 
            indicatorsTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            indicatorsTable.BackColor = Color.Transparent;
            indicatorsTable.ColumnCount = 2;
            indicatorsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            indicatorsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            indicatorsTable.Location = new Point(22, 260);
            indicatorsTable.Name = "indicatorsTable";
            indicatorsTable.RowCount = 2;
            indicatorsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            indicatorsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            indicatorsTable.Size = new Size(1116, 440);
            indicatorsTable.TabIndex = 6;
            // 
            // topBooksPanel
            // 
            topBooksPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            topBooksPanel.BackColor = Color.White;
            topBooksPanel.BorderStyle = BorderStyle.FixedSingle;
            topBooksPanel.Controls.Add(topBooksTitleLabel);
            topBooksPanel.Controls.Add(topBooksSubtitleLabel);
            topBooksPanel.Controls.Add(topBooksList);
            topBooksPanel.Location = new Point(22, 730);
            topBooksPanel.Name = "topBooksPanel";
            topBooksPanel.Size = new Size(1116, 410);
            topBooksPanel.TabIndex = 7;
            // 
            // topBooksTitleLabel
            // 
            topBooksTitleLabel.AutoSize = true;
            topBooksTitleLabel.Font = new Font("Georgia", 20F);
            topBooksTitleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            topBooksTitleLabel.Location = new Point(22, 18);
            topBooksTitleLabel.Name = "topBooksTitleLabel";
            topBooksTitleLabel.Size = new Size(650, 46);
            topBooksTitleLabel.TabIndex = 0;
            topBooksTitleLabel.Text = "Top 5 des livres les plus empruntés";
            // 
            // topBooksSubtitleLabel
            // 
            topBooksSubtitleLabel.AutoSize = true;
            topBooksSubtitleLabel.Font = new Font("Segoe UI", 11F);
            topBooksSubtitleLabel.ForeColor = Color.FromArgb(91, 91, 86);
            topBooksSubtitleLabel.Location = new Point(24, 70);
            topBooksSubtitleLabel.Name = "topBooksSubtitleLabel";
            topBooksSubtitleLabel.Size = new Size(380, 30);
            topBooksSubtitleLabel.TabIndex = 1;
            topBooksSubtitleLabel.Text = "Classement par nombre d’emprunts";
            // 
            // topBooksList
            // 
            topBooksList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            topBooksList.BackColor = Color.White;
            topBooksList.FlowDirection = FlowDirection.TopDown;
            topBooksList.Location = new Point(22, 112);
            topBooksList.Name = "topBooksList";
            topBooksList.Size = new Size(1070, 280);
            topBooksList.TabIndex = 2;
            topBooksList.WrapContents = false;
            // 
            // overduePanel
            // 
            overduePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            overduePanel.BackColor = Color.White;
            overduePanel.BorderStyle = BorderStyle.FixedSingle;
            overduePanel.Controls.Add(overdueTitleLabel);
            overduePanel.Controls.Add(overdueSubtitleLabel);
            overduePanel.Controls.Add(overdueGrid);
            overduePanel.Location = new Point(22, 1170);
            overduePanel.Name = "overduePanel";
            overduePanel.Size = new Size(1116, 400);
            overduePanel.TabIndex = 8;
            // 
            // overdueTitleLabel
            // 
            overdueTitleLabel.AutoSize = true;
            overdueTitleLabel.Font = new Font("Georgia", 20F);
            overdueTitleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            overdueTitleLabel.Location = new Point(22, 16);
            overdueTitleLabel.Name = "overdueTitleLabel";
            overdueTitleLabel.Size = new Size(390, 46);
            overdueTitleLabel.TabIndex = 0;
            overdueTitleLabel.Text = "Emprunts en retard";
            // 
            // overdueSubtitleLabel
            // 
            overdueSubtitleLabel.AutoSize = true;
            overdueSubtitleLabel.Font = new Font("Segoe UI", 11F);
            overdueSubtitleLabel.ForeColor = Color.FromArgb(91, 91, 86);
            overdueSubtitleLabel.Location = new Point(24, 65);
            overdueSubtitleLabel.Name = "overdueSubtitleLabel";
            overdueSubtitleLabel.Size = new Size(470, 30);
            overdueSubtitleLabel.TabIndex = 1;
            overdueSubtitleLabel.Text = "Livres dont la date de retour est dépassée";
            // 
            // overdueGrid
            // 
            overdueGrid.AllowUserToAddRows = false;
            overdueGrid.AllowUserToDeleteRows = false;
            overdueGrid.AllowUserToResizeRows = false;
            overdueGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            overdueGrid.AutoGenerateColumns = false;
            overdueGrid.BackgroundColor = Color.White;
            overdueGrid.BorderStyle = BorderStyle.None;
            overdueGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            overdueGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            overdueGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            overdueGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(246, 244, 238);
            overdueGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            overdueGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(70, 77, 73);
            overdueGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 244, 238);
            overdueGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(70, 77, 73);
            overdueGrid.ColumnHeadersHeight = 46;
            overdueGrid.Columns.AddRange(new DataGridViewColumn[] { memberColumn, bookColumn, loanDateColumn, statusColumn });
            overdueGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            overdueGrid.DefaultCellStyle.ForeColor = Color.FromArgb(55, 60, 56);
            overdueGrid.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            overdueGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 237);
            overdueGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(39, 52, 45);
            overdueGrid.EnableHeadersVisualStyles = false;
            overdueGrid.GridColor = Color.FromArgb(232, 226, 216);
            overdueGrid.Location = new Point(0, 105);
            overdueGrid.MultiSelect = false;
            overdueGrid.Name = "overdueGrid";
            overdueGrid.ReadOnly = true;
            overdueGrid.RowHeadersVisible = false;
            overdueGrid.RowTemplate.Height = 54;
            overdueGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            overdueGrid.Size = new Size(1114, 293);
            overdueGrid.TabIndex = 2;
            overdueGrid.CellFormatting += overdueGrid_CellFormatting;
            // 
            // memberColumn
            // 
            memberColumn.DataPropertyName = "membre";
            memberColumn.HeaderText = "Membre";
            memberColumn.Name = "membre";
            memberColumn.ReadOnly = true;
            memberColumn.Width = 240;
            // 
            // bookColumn
            // 
            bookColumn.DataPropertyName = "livre";
            bookColumn.HeaderText = "Livre";
            bookColumn.Name = "livre";
            bookColumn.ReadOnly = true;
            bookColumn.Width = 240;
            // 
            // loanDateColumn
            // 
            loanDateColumn.DataPropertyName = "date_emprunt";
            loanDateColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            loanDateColumn.HeaderText = "Date d’emprunt";
            loanDateColumn.Name = "date_emprunt";
            loanDateColumn.ReadOnly = true;
            loanDateColumn.Width = 210;
            // 
            // statusColumn
            // 
            statusColumn.DataPropertyName = "statut";
            statusColumn.HeaderText = "Statut";
            statusColumn.Name = "statut";
            statusColumn.ReadOnly = true;
            statusColumn.Width = 180;
            // 
            // categoriesPanel
            // 
            categoriesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            categoriesPanel.BackColor = Color.White;
            categoriesPanel.BorderStyle = BorderStyle.FixedSingle;
            categoriesPanel.Controls.Add(categoriesTitleLabel);
            categoriesPanel.Controls.Add(categoriesSubtitleLabel);
            categoriesPanel.Controls.Add(categoriesChart);
            categoriesPanel.Location = new Point(22, 1600);
            categoriesPanel.Name = "categoriesPanel";
            categoriesPanel.Size = new Size(1116, 460);
            categoriesPanel.TabIndex = 9;
            // 
            // categoriesTitleLabel
            // 
            categoriesTitleLabel.AutoSize = true;
            categoriesTitleLabel.Font = new Font("Georgia", 20F);
            categoriesTitleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            categoriesTitleLabel.Location = new Point(24, 18);
            categoriesTitleLabel.Name = "categoriesTitleLabel";
            categoriesTitleLabel.Size = new Size(430, 46);
            categoriesTitleLabel.TabIndex = 0;
            categoriesTitleLabel.Text = "Livres par catégorie";
            // 
            // categoriesSubtitleLabel
            // 
            categoriesSubtitleLabel.AutoSize = true;
            categoriesSubtitleLabel.Font = new Font("Segoe UI", 11F);
            categoriesSubtitleLabel.ForeColor = Color.FromArgb(91, 91, 86);
            categoriesSubtitleLabel.Location = new Point(26, 68);
            categoriesSubtitleLabel.Name = "categoriesSubtitleLabel";
            categoriesSubtitleLabel.Size = new Size(470, 30);
            categoriesSubtitleLabel.TabIndex = 1;
            categoriesSubtitleLabel.Text = "Répartition des exemplaires du catalogue";
            // 
            // categoriesChart
            // 
            categoriesChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            categoriesChart.BackColor = Color.White;
            categoriesChart.Location = new Point(22, 112);
            categoriesChart.Name = "categoriesChart";
            categoriesChart.Size = new Size(1070, 325);
            categoriesChart.TabIndex = 2;
            categoriesChart.Paint += categoriesChart_Paint;
            // 
            // FormStatistiques
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 243, 235);
            ClientSize = new Size(1200, 900);
            Controls.Add(scrollPanel);
            MinimumSize = new Size(1000, 700);
            Name = "FormStatistiques";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Statistiques et export - Bibliothèque municipale";
            Load += FormStatistiques_Load;
            ((System.ComponentModel.ISupportInitialize)overdueGrid).EndInit();
            categoriesPanel.ResumeLayout(false);
            categoriesPanel.PerformLayout();
            overduePanel.ResumeLayout(false);
            overduePanel.PerformLayout();
            topBooksPanel.ResumeLayout(false);
            topBooksPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            scrollPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel scrollPanel;
        private Panel contentPanel;
        private Label libraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Button exportCsvButton;
        private Button exportPdfButton;
        private Label statusLabel;
        private TableLayoutPanel indicatorsTable;
        private Panel topBooksPanel;
        private Label topBooksTitleLabel;
        private Label topBooksSubtitleLabel;
        private FlowLayoutPanel topBooksList;
        private Panel overduePanel;
        private Label overdueTitleLabel;
        private Label overdueSubtitleLabel;
        private DataGridView overdueGrid;
        private DataGridViewTextBoxColumn memberColumn;
        private DataGridViewTextBoxColumn bookColumn;
        private DataGridViewTextBoxColumn loanDateColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private Panel categoriesPanel;
        private Label categoriesTitleLabel;
        private Label categoriesSubtitleLabel;
        private Panel categoriesChart;
    }
}
