using System.Drawing.Drawing2D;

namespace mon_app;

internal static class IndicateurChargement
{
    public static async Task ExecuterAsync(Form formulaire, Func<Task> operation)
    {
        using OverlayChargement overlay = new OverlayChargement(formulaire);
        overlay.Show();
        await Task.Delay(120);
        await operation();
    }

    private sealed class OverlayChargement : Panel
    {
        private readonly System.Windows.Forms.Timer timer;
        private readonly Rectangle barre;
        private int position;

        public OverlayChargement(Form formulaire)
        {
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(247, 243, 235);
            Visible = false;
            barre = new Rectangle(0, 0, 320, 24);
            timer = new System.Windows.Forms.Timer { Interval = 30 };
            timer.Tick += (_, _) =>
            {
                position = (position + 8) % (barre.Width + 90);
                Invalidate();
            };
            formulaire.Controls.Add(this);
            BringToFront();
        }

        public new void Show()
        {
            Visible = true;
            BringToFront();
            timer.Start();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            const int largeurBarre = 320;
            const int hauteurBarre = 28;
            int x = (ClientSize.Width - largeurBarre) / 2;
            int y = (ClientSize.Height - hauteurBarre) / 2;
            Rectangle cadre = new Rectangle(x, y, largeurBarre, hauteurBarre);
            using GraphicsPath chemin = CreerRectangleArrondi(cadre, 8);
            using Pen contour = new Pen(Color.FromArgb(36, 63, 54), 3);
            using SolidBrush fond = new SolidBrush(Color.White);
            e.Graphics.FillPath(fond, chemin);
            e.Graphics.DrawPath(contour, chemin);

            Rectangle interieur = Rectangle.Inflate(cadre, -5, -5);
            e.Graphics.SetClip(interieur);
            int largeurSegment = 78;
            int segmentX = interieur.Left + position - largeurSegment;
            using SolidBrush segment = new SolidBrush(Color.FromArgb(36, 120, 78));
            e.Graphics.FillRectangle(segment, segmentX, interieur.Top, largeurSegment, interieur.Height);
            e.Graphics.ResetClip();

            using Font police = new Font("Segoe UI", 10F, FontStyle.Bold);
            using SolidBrush texte = new SolidBrush(Color.FromArgb(36, 63, 54));
            const string message = "Chargement...";
            SizeF taille = e.Graphics.MeasureString(message, police);
            e.Graphics.DrawString(message, police, texte,
                (ClientSize.Width - taille.Width) / 2, y + hauteurBarre + 10);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Stop();
                timer.Dispose();
            }
            base.Dispose(disposing);
        }

        private static GraphicsPath CreerRectangleArrondi(Rectangle rectangle, int rayon)
        {
            int diametre = rayon * 2;
            GraphicsPath chemin = new GraphicsPath();
            chemin.AddArc(rectangle.X, rectangle.Y, diametre, diametre, 180, 90);
            chemin.AddArc(rectangle.Right - diametre, rectangle.Y, diametre, diametre, 270, 90);
            chemin.AddArc(rectangle.Right - diametre, rectangle.Bottom - diametre, diametre, diametre, 0, 90);
            chemin.AddArc(rectangle.X, rectangle.Bottom - diametre, diametre, diametre, 90, 90);
            chemin.CloseFigure();
            return chemin;
        }
    }
}
