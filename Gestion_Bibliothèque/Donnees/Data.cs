using Microsoft.Data.SqlClient;
using System.Data;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace mon_app
{
    public enum ResultatEnregistrementEmprunt
    {
        Enregistre,
        LivreIndisponible,
        MembreEnRetard,
        LimiteEmpruntsAtteinte,
        MembreIntrouvable,
        DateRetourInvalide
    }

    public sealed record PageDonnees(DataTable Donnees, int Total);

    public static class Data
    {
        public static readonly string ConnectionString =
             @"Server=localhost\DS2;Database=Gestion_Bibliotheque;Trusted_Connection=True;TrustServerCertificate=True;";

        private static void AjouterParametresPagination(SqlCommand commande, int pageIndex, int taillePage)
        {
            if (pageIndex < 0 || taillePage is < 1 or > PaginationGrille.TaillePage)
            {
                throw new ArgumentOutOfRangeException(nameof(pageIndex), "La page ou sa taille n’est pas valide.");
            }

            commande.Parameters.Add("@debut", SqlDbType.Int).Value = checked(pageIndex * taillePage);
            commande.Parameters.Add("@taille", SqlDbType.Int).Value = taillePage;
        }

        private static PageDonnees LirePage(SqlCommand commande)
        {
            using SqlDataAdapter adaptateur = new SqlDataAdapter(commande);
            DataTable donnees = new DataTable();
            adaptateur.Fill(donnees);
            int total = donnees.Rows.Count == 0 ? 0 : Convert.ToInt32(donnees.Rows[0]["total_lignes"]);
            if (donnees.Columns.Contains("total_lignes"))
            {
                donnees.Columns.Remove("total_lignes");
            }
            return new PageDonnees(donnees, total);
        }

        public static string Hasher(string motDePasse)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(motDePasse));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
        // Authentifie les mots de passe hachés et convertit en SHA-256 les anciens mots de passe en clair.
        public static bool Connexion(string login, string motDePasse)
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            {
                cnx.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT mot_de_passe FROM connexion WHERE login = @login", cnx))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    object? resultat = cmd.ExecuteScalar();
                    if (resultat == null || resultat == DBNull.Value)
                    {
                        return false;
                    }

                    string motDePasseEnregistre = Convert.ToString(resultat)!;
                    string motDePasseHache = Hasher(motDePasse);
                    if (string.Equals(motDePasseEnregistre, motDePasseHache, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }

                    if (!string.Equals(motDePasseEnregistre, motDePasse, StringComparison.Ordinal))
                    {
                        return false;
                    }

                    using SqlCommand miseAJour = new SqlCommand(
                        "UPDATE connexion SET mot_de_passe = @nouveau WHERE login = @login AND mot_de_passe = @ancien", cnx);
                    miseAJour.Parameters.AddWithValue("@nouveau", motDePasseHache);
                    miseAJour.Parameters.AddWithValue("@login", login);
                    miseAJour.Parameters.AddWithValue("@ancien", motDePasseEnregistre);
                    miseAJour.ExecuteNonQuery();
                    return true;
                }
            }
        }
        public static bool AdresseEmailValide(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string adresse = email.Trim();
            return MailAddress.TryCreate(adresse, out MailAddress? resultat) &&
                   string.Equals(resultat.Address, adresse, StringComparison.OrdinalIgnoreCase);
        }

        private static void ValiderMembre(string nom, string prenom, string email)
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
            {
                throw new ArgumentException("Le nom et le prénom du membre sont obligatoires.");
            }

            if (!AdresseEmailValide(email))
            {
                throw new ArgumentException("L’adresse email du membre n’est pas valide.", nameof(email));
            }
        }

        private static void ValiderLivre(string titre, int? idAuteur, int? idCategorie,
                                         int annee, decimal prix, int nbExemplaires)
        {
            if (string.IsNullOrWhiteSpace(titre))
            {
                throw new ArgumentException("Le titre du livre est obligatoire.", nameof(titre));
            }

            if (!idAuteur.HasValue || idAuteur.Value <= 0 || !idCategorie.HasValue || idCategorie.Value <= 0)
            {
                throw new ArgumentException("Un auteur et une catégorie doivent être sélectionnés.");
            }

            if (annee < 1 || annee > DateTime.Today.Year)
            {
                throw new ArgumentOutOfRangeException(nameof(annee), "L’année doit être comprise entre 1 et l’année actuelle.");
            }

            if (prix < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(prix), "Le prix doit être positif ou nul.");
            }

            if (nbExemplaires < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nbExemplaires), "Le nombre d’exemplaires doit être positif ou nul.");
            }
        }

        private static void ValiderNomAuteur(string nom, string prenom)
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
            {
                throw new ArgumentException("Le nom et le prénom de l’auteur sont obligatoires.");
            }
        }

        private static void ValiderLibelleCategorie(string libelle)
        {
            if (string.IsNullOrWhiteSpace(libelle))
            {
                throw new ArgumentException("Le libellé de la catégorie est obligatoire.", nameof(libelle));
            }
        }

        public static bool AjouterMembre(string nom, string prenom, string email, DateTime dateInscription)
        {
            ValiderMembre(nom, prenom, email);
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            {
                cnx.Open();

                // Refuser si l'email existe déjà
                string verif = "SELECT COUNT(*) FROM Membres WHERE email = @email";
                using (SqlCommand cmdVerif = new SqlCommand(verif, cnx))
                {
                    cmdVerif.Parameters.AddWithValue("@email", email);
                    if ((int)cmdVerif.ExecuteScalar() > 0)
                        return false;
                }

                string sql = @"INSERT INTO Membres (nom, prenom, email, date_inscription)
                               VALUES (@nom, @prenom, @email, @date)";

                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@prenom", prenom);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@date", dateInscription.Date);

                    return cmd.ExecuteNonQuery() > 0;
                }

            }
        }

        public static PageDonnees ListeMembresPage(string recherche, int pageIndex, int taillePage)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"SELECT id_membre, nom, prenom, email, date_inscription,
                         COUNT(*) OVER() AS total_lignes
                  FROM Membres
                  WHERE nom LIKE @recherche OR prenom LIKE @recherche OR email LIKE @recherche
                  ORDER BY nom, prenom, id_membre
                  OFFSET @debut ROWS FETCH NEXT @taille ROWS ONLY", cnx);
            cmd.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            AjouterParametresPagination(cmd, pageIndex, taillePage);
            return LirePage(cmd);
        }

        public static DataTable ListeMembres(string recherche = "")
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT id_membre, nom, prenom, email, date_inscription
                  FROM Membres
                  WHERE nom LIKE @recherche OR prenom LIKE @recherche OR email LIKE @recherche
                  ORDER BY nom, prenom", cnx);
            da.SelectCommand.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static DataTable MembreParId(int idMembre)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT id_membre, nom, prenom, email, date_inscription
                  FROM Membres WHERE id_membre = @id", cnx);
            da.SelectCommand.Parameters.AddWithValue("@id", idMembre);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static bool ModifierMembre(int idMembre, string nom, string prenom, string email, DateTime dateInscription)
        {
            ValiderMembre(nom, prenom, email);
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Membres
                  SET nom = @nom, prenom = @prenom, email = @email, date_inscription = @date
                  WHERE id_membre = @id
                    AND NOT EXISTS (SELECT 1 FROM Membres WHERE email = @email AND id_membre <> @id)", cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@prenom", prenom);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@date", dateInscription.Date);
            cmd.Parameters.AddWithValue("@id", idMembre);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool SupprimerMembre(int idMembre)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand("DELETE FROM Membres WHERE id_membre = @id", cnx);
            cmd.Parameters.AddWithValue("@id", idMembre);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static PageDonnees ListeAuteursGestionPage(string recherche, int pageIndex, int taillePage)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"SELECT a.id_Auteur, a.nom, a.prenom,
                         COALESCE(a.nationalite, 'Non renseignée') AS nationalite,
                         COUNT(l.id_livre) AS nombre_livres,
                         COUNT(*) OVER() AS total_lignes
                  FROM Auteurs a
                  LEFT JOIN livre l ON l.id_auteur = a.id_Auteur
                  WHERE CAST(a.id_Auteur AS nvarchar(20)) LIKE @recherche
                     OR a.nom LIKE @recherche
                     OR a.prenom LIKE @recherche
                     OR a.nationalite LIKE @recherche
                  GROUP BY a.id_Auteur, a.nom, a.prenom, a.nationalite
                  ORDER BY a.nom, a.prenom, a.id_Auteur
                  OFFSET @debut ROWS FETCH NEXT @taille ROWS ONLY", cnx);
            cmd.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            AjouterParametresPagination(cmd, pageIndex, taillePage);
            return LirePage(cmd);
        }

        public static DataTable ListeAuteursGestion(string recherche = "")
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT a.id_Auteur, a.nom, a.prenom,
                         COALESCE(a.nationalite, 'Non renseignée') AS nationalite,
                         COUNT(l.id_livre) AS nombre_livres
                  FROM Auteurs a
                  LEFT JOIN livre l ON l.id_auteur = a.id_Auteur
                  WHERE CAST(a.id_Auteur AS nvarchar(20)) LIKE @recherche
                     OR a.nom LIKE @recherche
                     OR a.prenom LIKE @recherche
                     OR a.nationalite LIKE @recherche
                  GROUP BY a.id_Auteur, a.nom, a.prenom, a.nationalite
                  ORDER BY a.nom, a.prenom", cnx);
            da.SelectCommand.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static DataTable AuteurParId(int idAuteur)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT id_Auteur, nom, prenom, nationalite FROM Auteurs WHERE id_Auteur = @id", cnx);
            da.SelectCommand.Parameters.AddWithValue("@id", idAuteur);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void AjouterAuteur(string nom, string prenom, string nationalite)
        {
            ValiderNomAuteur(nom, prenom);
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Auteurs (nom, prenom, nationalite)
                  VALUES (@nom, @prenom, @nationalite)", cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@prenom", prenom);
            cmd.Parameters.AddWithValue("@nationalite", nationalite);
            cnx.Open();
            cmd.ExecuteNonQuery();
        }

        public static bool ModifierAuteur(int idAuteur, string nom, string prenom, string nationalite)
        {
            ValiderNomAuteur(nom, prenom);
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Auteurs
                  SET nom = @nom, prenom = @prenom, nationalite = @nationalite
                  WHERE id_Auteur = @id", cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@prenom", prenom);
            cmd.Parameters.AddWithValue("@nationalite", nationalite);
            cmd.Parameters.AddWithValue("@id", idAuteur);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool SupprimerAuteur(int idAuteur)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand("DELETE FROM Auteurs WHERE id_Auteur = @id", cnx);
            cmd.Parameters.AddWithValue("@id", idAuteur);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static PageDonnees ListeLivresPage(string motCle, int? idAuteur, int? idCategorie,
                                                   int? annee, bool disponiblesUniquement,
                                                   int pageIndex, int taillePage)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"SELECT l.id_livre, l.titre,
                         a.prenom + ' ' + a.nom AS auteur,
                         c.libelle AS categorie,
                         l.annee_publication, l.prix, l.nb_exemplaires,
                         COUNT(*) OVER() AS total_lignes
                  FROM livre l
                  LEFT JOIN Auteurs a ON a.id_Auteur = l.id_auteur
                  LEFT JOIN Categories c ON c.id_categorie = l.id_categorie
                  WHERE (l.titre LIKE @k OR a.nom LIKE @k OR a.prenom LIKE @k OR c.libelle LIKE @k)
                    AND (@idAuteur IS NULL OR l.id_auteur = @idAuteur)
                    AND (@idCategorie IS NULL OR l.id_categorie = @idCategorie)
                    AND (@annee IS NULL OR l.annee_publication = @annee)
                    AND (@disponibles = 0 OR l.nb_exemplaires > 0)
                  ORDER BY l.titre, l.id_livre
                  OFFSET @debut ROWS FETCH NEXT @taille ROWS ONLY", cnx);
            cmd.Parameters.AddWithValue("@k", "%" + motCle + "%");
            cmd.Parameters.Add("@idAuteur", SqlDbType.Int).Value = idAuteur.HasValue ? idAuteur.Value : DBNull.Value;
            cmd.Parameters.Add("@idCategorie", SqlDbType.Int).Value = idCategorie.HasValue ? idCategorie.Value : DBNull.Value;
            cmd.Parameters.Add("@annee", SqlDbType.Int).Value = annee.HasValue ? annee.Value : DBNull.Value;
            cmd.Parameters.Add("@disponibles", SqlDbType.Bit).Value = disponiblesUniquement;
            AjouterParametresPagination(cmd, pageIndex, taillePage);
            return LirePage(cmd);
        }

        public static DataTable ListeLivres(string motCle, int? idAuteur = null, int? idCategorie = null,
                                            int? annee = null, bool disponiblesUniquement = false)
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            {
                string sql = @"SELECT l.id_livre, l.titre,
                              a.prenom + ' ' + a.nom AS auteur,
                              c.libelle AS categorie,
                              l.annee_publication, l.prix, l.nb_exemplaires
                       FROM livre l
                       LEFT JOIN Auteurs a ON a.id_Auteur = l.id_auteur
                       LEFT JOIN Categories c ON c.id_categorie = l.id_categorie
                       WHERE (l.titre LIKE @k OR a.nom LIKE @k OR a.prenom LIKE @k OR c.libelle LIKE @k)
                         AND (@idAuteur IS NULL OR l.id_auteur = @idAuteur)
                         AND (@idCategorie IS NULL OR l.id_categorie = @idCategorie)
                         AND (@annee IS NULL OR l.annee_publication = @annee)
                         AND (@disponibles = 0 OR l.nb_exemplaires > 0)
                       ORDER BY l.titre";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, cnx))
                {
                    da.SelectCommand.Parameters.AddWithValue("@k", "%" + motCle + "%");
                    da.SelectCommand.Parameters.Add("@idAuteur", SqlDbType.Int).Value = idAuteur.HasValue ? (object)idAuteur.Value : DBNull.Value;
                    da.SelectCommand.Parameters.Add("@idCategorie", SqlDbType.Int).Value = idCategorie.HasValue ? (object)idCategorie.Value : DBNull.Value;
                    da.SelectCommand.Parameters.Add("@annee", SqlDbType.Int).Value = annee.HasValue ? (object)annee.Value : DBNull.Value;
                    da.SelectCommand.Parameters.Add("@disponibles", SqlDbType.Bit).Value = disponiblesUniquement;
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable ListeAnneesLivres()
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT DISTINCT annee_publication FROM livre WHERE annee_publication IS NOT NULL ORDER BY annee_publication DESC", cnx))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static bool AjouterLivre(string titre, int? idAuteur, int? idCategorie,
                                        int annee, decimal prix, int nbExemplaires)
        {
            ValiderLivre(titre, idAuteur, idCategorie, annee, prix, nbExemplaires);
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO livre (titre, id_auteur, id_categorie, annee_publication, prix, nb_exemplaires)
                  VALUES (@titre, @auteur, @categorie, @annee, @prix, @exemplaires)", cnx))
            {
                cmd.Parameters.AddWithValue("@titre", titre);
                cmd.Parameters.Add("@auteur", SqlDbType.Int).Value = idAuteur.HasValue ? (object)idAuteur.Value : DBNull.Value;
                cmd.Parameters.Add("@categorie", SqlDbType.Int).Value = idCategorie.HasValue ? (object)idCategorie.Value : DBNull.Value;
                cmd.Parameters.AddWithValue("@annee", annee);
                cmd.Parameters.AddWithValue("@prix", prix);
                cmd.Parameters.AddWithValue("@exemplaires", nbExemplaires);
                cnx.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool SupprimerLivre(int idLivre)
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM livre WHERE id_livre = @id", cnx))
            {
                cmd.Parameters.AddWithValue("@id", idLivre);
                cnx.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static DataTable LivreParId(int idLivre)
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT id_livre, titre, id_auteur, id_categorie,
                         annee_publication, prix, nb_exemplaires
                  FROM livre WHERE id_livre = @id", cnx))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", idLivre);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ListeAuteurs()
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT id_Auteur, CONCAT(prenom, ' ', nom) AS auteur
                  FROM Auteurs ORDER BY nom, prenom", cnx))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ListeCategories()
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT id_categorie, libelle AS categorie FROM Categories ORDER BY libelle", cnx))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static PageDonnees ListeCategoriesGestionPage(string recherche, int pageIndex, int taillePage)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                @"SELECT id_categorie, libelle, COUNT(*) OVER() AS total_lignes
                  FROM Categories
                  WHERE CAST(id_categorie AS nvarchar(20)) LIKE @recherche OR libelle LIKE @recherche
                  ORDER BY libelle, id_categorie
                  OFFSET @debut ROWS FETCH NEXT @taille ROWS ONLY", cnx);
            cmd.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            AjouterParametresPagination(cmd, pageIndex, taillePage);
            return LirePage(cmd);
        }

        public static DataTable ListeCategoriesGestion(string recherche = "")
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT id_categorie, libelle
                  FROM Categories
                  WHERE CAST(id_categorie AS nvarchar(20)) LIKE @recherche
                     OR libelle LIKE @recherche
                  ORDER BY libelle", cnx);
            da.SelectCommand.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static DataTable CategorieParId(int idCategorie)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT id_categorie, libelle FROM Categories WHERE id_categorie = @id", cnx);
            da.SelectCommand.Parameters.AddWithValue("@id", idCategorie);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static bool AjouterCategorie(string libelle)
        {
            ValiderLibelleCategorie(libelle);
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Categories (libelle) VALUES (@libelle)", cnx);
            cmd.Parameters.AddWithValue("@libelle", libelle);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool ModifierCategorie(int idCategorie, string libelle)
        {
            ValiderLibelleCategorie(libelle);
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Categories SET libelle = @libelle WHERE id_categorie = @id", cnx);
            cmd.Parameters.AddWithValue("@libelle", libelle);
            cmd.Parameters.AddWithValue("@id", idCategorie);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool SupprimerCategorie(int idCategorie)
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(
                "DELETE FROM Categories WHERE id_categorie = @id", cnx);
            cmd.Parameters.AddWithValue("@id", idCategorie);
            cnx.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool ModifierLivre(int idLivre, string titre, int? idAuteur, int? idCategorie,
                                         int annee, decimal prix, int nbExemplaires)
        {
            ValiderLivre(titre, idAuteur, idCategorie, annee, prix, nbExemplaires);
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE livre
                  SET titre = @titre, id_auteur = @auteur, id_categorie = @categorie,
                      annee_publication = @annee, prix = @prix, nb_exemplaires = @exemplaires
                  WHERE id_livre = @id", cnx))
            {
                cmd.Parameters.AddWithValue("@titre", titre);
                cmd.Parameters.Add("@auteur", SqlDbType.Int).Value = idAuteur.HasValue ? (object)idAuteur.Value : DBNull.Value;
                cmd.Parameters.Add("@categorie", SqlDbType.Int).Value = idCategorie.HasValue ? (object)idCategorie.Value : DBNull.Value;
                cmd.Parameters.AddWithValue("@annee", annee);
                cmd.Parameters.AddWithValue("@prix", prix);
                cmd.Parameters.AddWithValue("@exemplaires", nbExemplaires);
                cmd.Parameters.AddWithValue("@id", idLivre);
                cnx.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


    public static ResultatEnregistrementEmprunt EnregistrerEmprunt(
        int idMembre, int idLivre, DateTime dateEmprunt, DateTime dateRetourPrevue)
    {
        if (idMembre <= 0 || idLivre <= 0 || dateRetourPrevue.Date < dateEmprunt.Date)
        {
            return ResultatEnregistrementEmprunt.DateRetourInvalide;
        }

        using SqlConnection cnx = new SqlConnection(ConnectionString);
        cnx.Open();
        using SqlTransaction transaction = cnx.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            using SqlCommand verrouillerMembre = new SqlCommand(
                "SELECT id_membre FROM Membres WITH (UPDLOCK, HOLDLOCK) WHERE id_membre = @idMembre",
                cnx, transaction);
            verrouillerMembre.Parameters.AddWithValue("@idMembre", idMembre);
            if (verrouillerMembre.ExecuteScalar() == null)
            {
                transaction.Rollback();
                return ResultatEnregistrementEmprunt.MembreIntrouvable;
            }

            using SqlCommand verifierEmprunts = new SqlCommand(
                @"SELECT COUNT(CASE WHEN date_retour_prevue < CAST(GETDATE() AS date) THEN 1 END),
                         COUNT(*)
                  FROM Emprunts WITH (UPDLOCK, HOLDLOCK)
                  WHERE id_membre = @idMembre AND date_retour_effective IS NULL",
                cnx, transaction);
            verifierEmprunts.Parameters.AddWithValue("@idMembre", idMembre);
            using SqlDataReader lecteur = verifierEmprunts.ExecuteReader();
            lecteur.Read();
            int empruntsEnRetard = lecteur.GetInt32(0);
            int empruntsActifs = lecteur.GetInt32(1);
            lecteur.Close();

            if (empruntsEnRetard > 0)
            {
                transaction.Rollback();
                return ResultatEnregistrementEmprunt.MembreEnRetard;
            }

            if (empruntsActifs >= 3)
            {
                transaction.Rollback();
                return ResultatEnregistrementEmprunt.LimiteEmpruntsAtteinte;
            }

            using SqlCommand verifierDisponibilite = new SqlCommand(
                @"UPDATE livre
                  SET nb_exemplaires = nb_exemplaires - 1
                  WHERE id_livre = @idLivre AND nb_exemplaires > 0", cnx, transaction);
            verifierDisponibilite.Parameters.AddWithValue("@idLivre", idLivre);
            if (verifierDisponibilite.ExecuteNonQuery() == 0)
            {
                transaction.Rollback();
                return ResultatEnregistrementEmprunt.LivreIndisponible;
            }

            using SqlCommand insererEmprunt = new SqlCommand(
                @"INSERT INTO Emprunts (id_membre, id_livre, date_emprunt, date_retour_prevue)
                  VALUES (@idMembre, @idLivre, @dateEmprunt, @dateRetourPrevue)", cnx, transaction);
            insererEmprunt.Parameters.AddWithValue("@idMembre", idMembre);
            insererEmprunt.Parameters.AddWithValue("@idLivre", idLivre);
            insererEmprunt.Parameters.AddWithValue("@dateEmprunt", dateEmprunt.Date);
            insererEmprunt.Parameters.AddWithValue("@dateRetourPrevue", dateRetourPrevue.Date);
            insererEmprunt.ExecuteNonQuery();
            transaction.Commit();
            return ResultatEnregistrementEmprunt.Enregistre;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static DataTable ListeEmpruntsActifs()
    {
        using SqlConnection cnx = new SqlConnection(ConnectionString);
        using SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT e.id_Emprunt,
                     m.prenom + ' ' + m.nom + ' — ' + l.titre + ' (retour prévu le ' +
                     CONVERT(varchar(10), e.date_retour_prevue, 103) + ')' AS description
              FROM Emprunts e
              INNER JOIN membres m ON m.id_membre = e.id_membre
              INNER JOIN livre l ON l.id_livre = e.id_livre
              WHERE e.date_retour_effective IS NULL
              ORDER BY e.date_retour_prevue, m.nom, l.titre", cnx);
        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static bool EnregistrerRetour(int idEmprunt, DateTime dateRetour)
    {
        using SqlConnection cnx = new SqlConnection(ConnectionString);
        cnx.Open();
        using SqlTransaction transaction = cnx.BeginTransaction();

        try
        {
            using SqlCommand enregistrerDate = new SqlCommand(
                @"UPDATE Emprunts
                  SET date_retour_effective = @dateRetour
                  OUTPUT INSERTED.id_livre
                  WHERE id_Emprunt = @id AND date_retour_effective IS NULL", cnx, transaction);
            enregistrerDate.Parameters.AddWithValue("@dateRetour", dateRetour.Date);
            enregistrerDate.Parameters.AddWithValue("@id", idEmprunt);
            object? resultat = enregistrerDate.ExecuteScalar();
            if (resultat == null || resultat == DBNull.Value)
            {
                transaction.Rollback();
                return false;
            }

            using SqlCommand restaurerExemplaire = new SqlCommand(
                "UPDATE livre SET nb_exemplaires = nb_exemplaires + 1 WHERE id_livre = @idLivre", cnx, transaction);
            restaurerExemplaire.Parameters.AddWithValue("@idLivre", Convert.ToInt32(resultat));
            if (restaurerExemplaire.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Le livre associé à cet emprunt n'existe plus.");
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // Liste des emprunts. Le JOIN remplace les id par le nom du membre et le titre du livre.
    public static PageDonnees ListeSuiviEmpruntsPage(
        int? idMembre, string statut, DateTime? dateDebut, DateTime? dateFin,
        int pageIndex, int taillePage)
    {
        using SqlConnection cnx = new SqlConnection(ConnectionString);
        using SqlCommand cmd = new SqlCommand(
            @"SELECT e.id_Emprunt,
                     e.id_membre,
                     m.prenom + ' ' + m.nom AS membre,
                     l.titre AS livre,
                     e.date_emprunt,
                     e.date_retour_prevue,
                     e.date_retour_effective,
                     CASE
                         WHEN e.date_retour_effective IS NOT NULL THEN N'Retourné'
                         WHEN e.date_retour_prevue < CAST(GETDATE() AS date) THEN N'En retard'
                         ELSE N'En cours'
                     END AS statut,
                     COUNT(*) OVER() AS total_lignes
              FROM Emprunts e
              LEFT JOIN membres m ON m.id_membre = e.id_membre
              LEFT JOIN livre l ON l.id_livre = e.id_livre
              WHERE (@idMembre IS NULL OR e.id_membre = @idMembre)
                AND (@statut = N'Tous les statuts' OR
                     (@statut = N'En cours' AND e.date_retour_effective IS NULL AND e.date_retour_prevue >= CAST(GETDATE() AS date)) OR
                     (@statut = N'En retard' AND e.date_retour_effective IS NULL AND e.date_retour_prevue < CAST(GETDATE() AS date)) OR
                     (@statut = N'Retourné' AND e.date_retour_effective IS NOT NULL))
                AND (@dateDebut IS NULL OR e.date_emprunt >= @dateDebut)
                AND (@dateFin IS NULL OR e.date_emprunt < @dateFin)
              ORDER BY e.date_emprunt DESC, e.id_Emprunt DESC
              OFFSET @debut ROWS FETCH NEXT @taille ROWS ONLY", cnx);
        cmd.Parameters.Add("@idMembre", SqlDbType.Int).Value = idMembre.HasValue ? idMembre.Value : DBNull.Value;
        cmd.Parameters.Add("@statut", SqlDbType.NVarChar, 30).Value = statut;
        cmd.Parameters.Add("@dateDebut", SqlDbType.Date).Value = dateDebut.HasValue ? dateDebut.Value.Date : DBNull.Value;
        cmd.Parameters.Add("@dateFin", SqlDbType.Date).Value = dateFin.HasValue ? dateFin.Value.Date : DBNull.Value;
        AjouterParametresPagination(cmd, pageIndex, taillePage);
        return LirePage(cmd);
    }

    public static DataTable ListeSuiviEmprunts(int? idMembre, string statut, DateTime? dateDebut, DateTime? dateFin)
    {
        using SqlConnection cnx = new SqlConnection(ConnectionString);
        using SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT e.id_Emprunt,
                     e.id_membre,
                     m.prenom + ' ' + m.nom AS membre,
                     l.titre AS livre,
                     e.date_emprunt,
                     e.date_retour_prevue,
                     e.date_retour_effective,
                     CASE
                         WHEN e.date_retour_effective IS NOT NULL THEN N'Retourné'
                         WHEN e.date_retour_prevue < CAST(GETDATE() AS date) THEN N'En retard'
                         ELSE N'En cours'
                     END AS statut
              FROM Emprunts e
              LEFT JOIN membres m ON m.id_membre = e.id_membre
              LEFT JOIN livre l ON l.id_livre = e.id_livre
              WHERE (@idMembre IS NULL OR e.id_membre = @idMembre)
                AND (@statut = N'Tous les statuts' OR
                     (@statut = N'En cours' AND e.date_retour_effective IS NULL AND e.date_retour_prevue >= CAST(GETDATE() AS date)) OR
                     (@statut = N'En retard' AND e.date_retour_effective IS NULL AND e.date_retour_prevue < CAST(GETDATE() AS date)) OR
                     (@statut = N'Retourné' AND e.date_retour_effective IS NOT NULL))
                AND (@dateDebut IS NULL OR e.date_emprunt >= @dateDebut)
                AND (@dateFin IS NULL OR e.date_emprunt < @dateFin)
              ORDER BY e.date_emprunt DESC, e.id_Emprunt DESC", cnx);
        da.SelectCommand.Parameters.Add("@idMembre", SqlDbType.Int).Value = idMembre.HasValue ? (object)idMembre.Value : DBNull.Value;
        da.SelectCommand.Parameters.Add("@statut", SqlDbType.NVarChar, 30).Value = statut;
        da.SelectCommand.Parameters.Add("@dateDebut", SqlDbType.Date).Value = dateDebut.HasValue ? (object)dateDebut.Value.Date : DBNull.Value;
        da.SelectCommand.Parameters.Add("@dateFin", SqlDbType.Date).Value = dateFin.HasValue ? (object)dateFin.Value.Date : DBNull.Value;
        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static PageDonnees ListeEmpruntsPage(int? idMembre, int pageIndex, int taillePage)
    {
        using SqlConnection cnx = new SqlConnection(ConnectionString);
        using SqlCommand cmd = new SqlCommand(
            @"SELECT e.id_Emprunt,
                     m.prenom + ' ' + m.nom AS membre,
                     l.titre AS livre,
                     e.date_emprunt,
                     e.date_retour_prevue,
                     e.date_retour_effective,
                     COUNT(*) OVER() AS total_lignes
              FROM Emprunts e
              LEFT JOIN membres m ON m.id_membre = e.id_membre
              LEFT JOIN livre l ON l.id_livre = e.id_livre
              WHERE (@idMembre IS NULL OR e.id_membre = @idMembre)
              ORDER BY e.date_emprunt DESC, e.id_Emprunt DESC
              OFFSET @debut ROWS FETCH NEXT @taille ROWS ONLY", cnx);
        cmd.Parameters.Add("@idMembre", SqlDbType.Int).Value = idMembre.HasValue ? idMembre.Value : DBNull.Value;
        AjouterParametresPagination(cmd, pageIndex, taillePage);
        return LirePage(cmd);
    }

    public static DataTable ListeEmprunts(int? idMembre = null)
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            {
                string sql = @"SELECT e.id_Emprunt,
                              m.prenom + ' ' + m.nom AS membre,
                              l.titre AS livre,
                              e.date_emprunt,
                              e.date_retour_prevue,
                              e.date_retour_effective
                       FROM Emprunts e
                              LEFT JOIN membres m ON m.id_membre = e.id_membre
                              LEFT JOIN livre l ON l.id_livre = e.id_livre
                              WHERE (@idMembre IS NULL OR e.id_membre = @idMembre)
                              ORDER BY e.date_emprunt DESC";

                       using (SqlDataAdapter da = new SqlDataAdapter(sql, cnx))
                       {
                           da.SelectCommand.Parameters.Add("@idMembre", SqlDbType.Int).Value = idMembre.HasValue ? (object)idMembre.Value : DBNull.Value;
                           DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataSet ChargerTableauDeBord()
        {
            using SqlConnection cnx = new SqlConnection(ConnectionString);
            using SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT
                    (SELECT COUNT(*) FROM livre) AS total_livres,
                    (SELECT COUNT(*) FROM Membres) AS total_membres,
                    (SELECT COUNT(*) FROM Emprunts
                     WHERE date_retour_effective IS NULL
                       AND date_retour_prevue >= CAST(GETDATE() AS date)) AS emprunts_en_cours,
                    (SELECT COUNT(*) FROM Emprunts
                     WHERE date_retour_effective IS NULL
                       AND date_retour_prevue < CAST(GETDATE() AS date)) AS emprunts_en_retard;

                  SELECT TOP 5 l.titre,
                         COALESCE(a.prenom + ' ' + a.nom, N'Auteur inconnu') AS auteur,
                         COUNT(e.id_Emprunt) AS nombre_emprunts
                  FROM livre l
                  INNER JOIN Emprunts e ON e.id_livre = l.id_livre
                  LEFT JOIN Auteurs a ON a.id_Auteur = l.id_auteur
                  GROUP BY l.id_livre, l.titre, a.prenom, a.nom
                  ORDER BY COUNT(e.id_Emprunt) DESC, l.titre;

                  SELECT TOP 4
                         COALESCE(m.prenom + ' ' + m.nom, N'Membre inconnu') AS membre,
                         COALESCE(l.titre, N'Livre inconnu') AS livre,
                         CASE WHEN e.date_retour_effective IS NOT NULL
                              THEN N'Retour de livre' ELSE N'Emprunt enregistré' END AS type_activite,
                         COALESCE(e.date_retour_effective, e.date_emprunt) AS date_activite,
                         CASE
                             WHEN e.date_retour_effective IS NOT NULL THEN N'Retourné'
                             WHEN e.date_retour_prevue < CAST(GETDATE() AS date) THEN N'En retard'
                             ELSE N'En cours'
                         END AS statut
                  FROM Emprunts e
                  LEFT JOIN membres m ON m.id_membre = e.id_membre
                  LEFT JOIN livre l ON l.id_livre = e.id_livre
                  ORDER BY COALESCE(e.date_retour_effective, e.date_emprunt) DESC, e.id_Emprunt DESC;

                  SELECT TOP 4
                         COALESCE(l.titre, N'Livre inconnu') AS livre,
                         COALESCE(m.prenom + ' ' + m.nom, N'Membre inconnu') AS membre,
                         e.date_retour_prevue
                  FROM Emprunts e
                  LEFT JOIN membres m ON m.id_membre = e.id_membre
                  LEFT JOIN livre l ON l.id_livre = e.id_livre
                  WHERE e.date_retour_effective IS NULL
                    AND e.date_retour_prevue >= CAST(GETDATE() AS date)
                  ORDER BY e.date_retour_prevue, e.id_Emprunt;

                  SELECT TOP 6 c.libelle AS categorie,
                         COALESCE(SUM(l.nb_exemplaires), 0) AS nombre_exemplaires
                  FROM Categories c
                  LEFT JOIN livre l ON l.id_categorie = c.id_categorie
                  GROUP BY c.id_categorie, c.libelle
                  ORDER BY COALESCE(SUM(l.nb_exemplaires), 0) DESC, c.libelle;", cnx);

            DataSet tableauDeBord = new DataSet();
            da.Fill(tableauDeBord);
            tableauDeBord.Tables[0].TableName = "indicateurs";
            tableauDeBord.Tables[1].TableName = "livres_populaires";
            tableauDeBord.Tables[2].TableName = "activite_recente";
            tableauDeBord.Tables[3].TableName = "prochains_retours";
            tableauDeBord.Tables[4].TableName = "categories";
            return tableauDeBord;
        }

        // Supprime UN emprunt, celui dont on donne l'id
        public static bool SupprimerEmprunt(int idEmprunt)
        {
            using (SqlConnection cnx = new SqlConnection(ConnectionString))
            {
                cnx.Open();

                string sql = "DELETE FROM Emprunts WHERE id_Emprunt = @id";

                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@id", idEmprunt);
                    return cmd.ExecuteNonQuery() > 0;     // true si une ligne a bien été supprimée
                }
            }
        }
    } }