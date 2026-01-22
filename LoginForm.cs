using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Gestion_Portefeuil
{
    public partial class LoginForm : Form
    {
        public int UtilisateurId { get; private set; }
        public string UtilisateurNom { get; private set; } = string.Empty;

        public LoginForm()
        {
            InitializeComponent();
            try
            {
                string logoPath = Path.Combine(AppContext.BaseDirectory, "logo", "logo.png");
                if (File.Exists(logoPath))
                {
                    using var bmp = new Bitmap(logoPath);
                    Icon = Icon.FromHandle(bmp.GetHicon());
                }
            }
            catch
            {
                // en cas d'erreur de chargement du logo, on garde l'icône par défaut
            }
        }

        private void buttonConnexion_Click(object? sender, EventArgs e)
        {
            string login = textLogin.Text.Trim();
            string motDePasse = textMotDePasse.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(motDePasse))
            {
                MessageBox.Show("Veuillez saisir un login et un mot de passe.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = Database.Authenticate(login, motDePasse);
            if (result == null)
            {
                MessageBox.Show("Login ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UtilisateurId = result.Value.id;
            UtilisateurNom = result.Value.nom;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCreerCompte_Click(object? sender, EventArgs e)
        {
            string nom = textNom.Text.Trim();
            string login = textLogin.Text.Trim();
            string motDePasse = textMotDePasse.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(motDePasse))
            {
                MessageBox.Show("Veuillez saisir un nom, un login et un mot de passe.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int id = Database.CreateUtilisateur(nom, login, motDePasse);
                UtilisateurId = id;
                UtilisateurNom = nom;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création du compte : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonQuitter_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
