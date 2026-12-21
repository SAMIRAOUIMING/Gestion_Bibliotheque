namespace mon_app;

internal sealed class PaginationGrille : IDisposable
{
    public const int TaillePage = 100;

    private readonly Control parent;
    private readonly DataGridView grille;
    private readonly Panel barre;
    private readonly Button precedentButton;
    private readonly Button suivantButton;
    private readonly Label infoLabel;
    private readonly int margeBasse;
    private int totalLignes;

    public int PageIndex { get; private set; }

    public event EventHandler? PageChanged;

    public PaginationGrille(Control parent, DataGridView grille, int margeBasse = 0)
    {
        this.parent = parent;
        this.grille = grille;
        this.margeBasse = margeBasse;

        barre = new Panel
        {
            BackColor = Color.White,
            Height = 46,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        infoLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(70, 77, 73),
            TextAlign = ContentAlignment.MiddleCenter
        };
        precedentButton = new Button
        {
            Dock = DockStyle.Left,
            Text = "‹ Précédent",
            Width = 120
        };
        suivantButton = new Button
        {
            Dock = DockStyle.Right,
            Text = "Suivant ›",
            Width = 120
        };

        precedentButton.Click += (_, _) => ChangerPage(PageIndex - 1);
        suivantButton.Click += (_, _) => ChangerPage(PageIndex + 1);
        barre.Controls.Add(infoLabel);
        barre.Controls.Add(suivantButton);
        barre.Controls.Add(precedentButton);
        parent.Controls.Add(barre);

        grille.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        parent.SizeChanged += Parent_SizeChanged;
        PositionnerControles();
        MettreAJourAffichage();
    }

    public void Reinitialiser()
    {
        PageIndex = 0;
        MettreAJourAffichage();
    }

    public bool DefinirTotal(int total)
    {
        int anciennePage = PageIndex;
        totalLignes = Math.Max(0, total);
        int dernierePage = Math.Max(0, (totalLignes - 1) / TaillePage);
        if (PageIndex > dernierePage)
        {
            PageIndex = dernierePage;
        }
        MettreAJourAffichage();
        return anciennePage != PageIndex;
    }

    private void ChangerPage(int page)
    {
        int nombrePages = Math.Max(1, (totalLignes + TaillePage - 1) / TaillePage);
        if (page < 0 || page >= nombrePages || page == PageIndex)
        {
            return;
        }

        PageIndex = page;
        MettreAJourAffichage();
        PageChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Parent_SizeChanged(object? sender, EventArgs e)
    {
        PositionnerControles();
    }

    private void PositionnerControles()
    {
        int largeur = Math.Max(0, parent.ClientSize.Width);
        barre.SetBounds(0, Math.Max(0, parent.ClientSize.Height - margeBasse - barre.Height), largeur, barre.Height);
        grille.Height = Math.Max(60, barre.Top - grille.Top);
    }

    private void MettreAJourAffichage()
    {
        int nombrePages = Math.Max(1, (totalLignes + TaillePage - 1) / TaillePage);
        int premiereLigne = totalLignes == 0 ? 0 : PageIndex * TaillePage + 1;
        int derniereLigne = Math.Min((PageIndex + 1) * TaillePage, totalLignes);
        infoLabel.Text = $"Page {PageIndex + 1} sur {nombrePages} — lignes {premiereLigne} à {derniereLigne} / {totalLignes}";
        precedentButton.Enabled = PageIndex > 0;
        suivantButton.Enabled = PageIndex + 1 < nombrePages;
    }

    public void Dispose()
    {
        parent.SizeChanged -= Parent_SizeChanged;
        barre.Dispose();
    }
}
