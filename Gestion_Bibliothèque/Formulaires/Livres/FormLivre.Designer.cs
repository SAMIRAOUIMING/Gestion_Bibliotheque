namespace mon_app
{
    partial class FormLivre
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridlivre = new DataGridView();
            titleLibraryLabel = new Label();
            titleLabel = new Label();
            descriptionLabel = new Label();
            addBookButton = new Button();
            filterPanel = new Panel();
            textBox1 = new TextBox();
            authorFilter = new ComboBox();
            categoryFilter = new ComboBox();
            yearFilter = new ComboBox();
            availableOnlyCheckBox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridlivre).BeginInit();
            filterPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleLibraryLabel
            // 
            titleLibraryLabel.AutoSize = true;
            titleLibraryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            titleLibraryLabel.ForeColor = Color.FromArgb(145, 78, 53);
            titleLibraryLabel.Location = new Point(22, 18);
            titleLibraryLabel.Name = "titleLibraryLabel";
            titleLibraryLabel.Size = new Size(260, 23);
            titleLibraryLabel.Text = "B I B L I O T H È Q U E  M U N I C I P A L E";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Georgia", 32F);
            titleLabel.ForeColor = Color.FromArgb(36, 63, 54);
            titleLabel.Location = new Point(20, 45);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(480, 60);
            titleLabel.Text = "Gestion des livres";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 12F);
            descriptionLabel.ForeColor = Color.FromArgb(70, 77, 73);
            descriptionLabel.Location = new Point(22, 116);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(480, 28);
            descriptionLabel.Text = "Consultez et mettez à jour les informations du registre.";
            // 
            // addBookButton
            // 
            addBookButton.BackColor = Color.FromArgb(36, 63, 54);
            addBookButton.FlatAppearance.BorderSize = 0;
            addBookButton.FlatStyle = FlatStyle.Flat;
            addBookButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            addBookButton.ForeColor = Color.White;
            addBookButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addBookButton.Location = new Point(754, 83);
            addBookButton.Name = "addBookButton";
            addBookButton.Size = new Size(205, 56);
            addBookButton.Text = "+  Ajouter un livre";
            addBookButton.UseVisualStyleBackColor = false;
            addBookButton.Click += addBookButton_Click;
            // 
            // filterPanel
            // 
            filterPanel.BackColor = Color.White;
            filterPanel.BorderStyle = BorderStyle.FixedSingle;
            filterPanel.Controls.Add(textBox1);
            filterPanel.Controls.Add(authorFilter);
            filterPanel.Controls.Add(categoryFilter);
            filterPanel.Controls.Add(yearFilter);
            filterPanel.Controls.Add(availableOnlyCheckBox);
            filterPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            filterPanel.Location = new Point(20, 174);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(940, 174);
            filterPanel.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Location = new Point(24, 23);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Rechercher par titre...";
            textBox1.Size = new Size(320, 32);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += filters_Changed;
            // 
            // authorFilter
            // 
            authorFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            authorFilter.Font = new Font("Segoe UI", 11F);
            authorFilter.Location = new Point(364, 23);
            authorFilter.Name = "authorFilter";
            authorFilter.Size = new Size(290, 33);
            authorFilter.TabIndex = 1;
            authorFilter.SelectedIndexChanged += filters_Changed;
            // 
            // categoryFilter
            // 
            categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryFilter.Font = new Font("Segoe UI", 11F);
            categoryFilter.Location = new Point(674, 23);
            categoryFilter.Name = "categoryFilter";
            categoryFilter.Size = new Size(240, 33);
            categoryFilter.TabIndex = 2;
            categoryFilter.SelectedIndexChanged += filters_Changed;
            // 
            // yearFilter
            // 
            yearFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            yearFilter.Font = new Font("Segoe UI", 11F);
            yearFilter.Location = new Point(24, 100);
            yearFilter.Name = "yearFilter";
            yearFilter.Size = new Size(240, 33);
            yearFilter.TabIndex = 3;
            yearFilter.SelectedIndexChanged += filters_Changed;
            // 
            // availableOnlyCheckBox
            // 
            availableOnlyCheckBox.AutoSize = true;
            availableOnlyCheckBox.Font = new Font("Segoe UI", 10F);
            availableOnlyCheckBox.Location = new Point(278, 104);
            availableOnlyCheckBox.Name = "availableOnlyCheckBox";
            availableOnlyCheckBox.Size = new Size(230, 27);
            availableOnlyCheckBox.TabIndex = 4;
            availableOnlyCheckBox.Text = "Disponibles uniquement";
            availableOnlyCheckBox.UseVisualStyleBackColor = true;
            availableOnlyCheckBox.CheckedChanged += filters_Changed;
            // 
            // dataGridlivre
            // 
            dataGridlivre.AllowUserToAddRows = false;
            dataGridlivre.AllowUserToDeleteRows = false;
            dataGridlivre.AllowUserToOrderColumns = false;
            dataGridlivre.AllowUserToResizeColumns = false;
            dataGridlivre.AllowUserToResizeRows = false;
            dataGridlivre.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridlivre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridlivre.BackgroundColor = Color.White;
            dataGridlivre.BorderStyle = BorderStyle.FixedSingle;
            dataGridlivre.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridlivre.ColumnHeadersHeight = 48;
            dataGridlivre.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridlivre.Location = new Point(20, 365);
            dataGridlivre.MultiSelect = false;
            dataGridlivre.Name = "dataGridlivre";
            dataGridlivre.ReadOnly = true;
            dataGridlivre.RowHeadersVisible = false;
            dataGridlivre.RowTemplate.Height = 62;
            dataGridlivre.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridlivre.Size = new Size(940, 320);
            dataGridlivre.TabIndex = 2;
            dataGridlivre.CellContentClick += dataGridlivre_CellContentClick;
            dataGridlivre.DataBindingComplete += dataGridlivre_DataBindingComplete;
            // 
            // FormLivre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 242, 233);
            ClientSize = new Size(980, 710);
            Controls.Add(dataGridlivre);
            Controls.Add(filterPanel);
            Controls.Add(addBookButton);
            Controls.Add(descriptionLabel);
            Controls.Add(titleLabel);
            Controls.Add(titleLibraryLabel);
            MinimumSize = new Size(996, 749);
            Name = "FormLivre";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des livres";
            ((System.ComponentModel.ISupportInitialize)dataGridlivre).EndInit();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridlivre;
        private Label titleLibraryLabel;
        private Label titleLabel;
        private Label descriptionLabel;
        private Button addBookButton;
        private Panel filterPanel;
        private TextBox textBox1;
        private ComboBox authorFilter;
        private ComboBox categoryFilter;
        private ComboBox yearFilter;
        private CheckBox availableOnlyCheckBox;
    }
}