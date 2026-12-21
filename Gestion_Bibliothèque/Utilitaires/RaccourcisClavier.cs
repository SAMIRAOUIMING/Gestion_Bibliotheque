namespace mon_app;

internal static class RaccourcisClavier
{
    public static void ConfigurerListe(
        Form formulaire,
        Action? rechercher,
        Action? ajouter,
        Action? actualiser)
    {
        formulaire.KeyPreview = true;
        formulaire.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.F && rechercher is not null)
            {
                rechercher();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.N && ajouter is not null)
            {
                ajouter();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F5 && actualiser is not null)
            {
                actualiser();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                formulaire.Close();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        };
    }
}
