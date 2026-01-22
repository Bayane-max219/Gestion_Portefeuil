using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace Gestion_Portefeuil;

public partial class Form1 : Form
{
    private readonly int _utilisateurId;
    private readonly string _utilisateurNom;
    private int? _currentEditId;

    public Form1(int utilisateurId, string utilisateurNom)
    {
        _utilisateurId = utilisateurId;
        _utilisateurNom = utilisateurNom;
        InitializeComponent();
        WindowState = FormWindowState.Maximized;
        Text = $"Gestion de budget - {_utilisateurNom}";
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
        Load += Form1_Load;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        comboType.Items.Clear();
        comboType.Items.Add("Revenu");
        comboType.Items.Add("Depense");
        comboType.SelectedIndex = 0;

        dateMouvement.Value = DateTime.Today;
        dateMois.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        labelTotalRevenuValue.ForeColor = Color.DarkGreen;
        labelTotalDepenseValue.ForeColor = Color.DarkRed;

        LoadCategories();
        LoadCurrentMonthData();
    }

    private void comboType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        LoadCategories();
    }

    private void LoadCategories()
    {
        if (comboType.SelectedItem is null)
        {
            return;
        }

        var type = comboType.SelectedItem.ToString() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(type))
        {
            return;
        }

        DataTable table = Database.GetCategories(type);
        comboCategorie.DataSource = table;
        comboCategorie.DisplayMember = "Nom";
        comboCategorie.ValueMember = "Id";
    }

    private void buttonAjouter_Click(object? sender, EventArgs e)
    {
        if (comboType.SelectedItem is null)
        {
            MessageBox.Show("Veuillez choisir un type (Revenu ou Dépense).", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var type = comboType.SelectedItem.ToString() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(type))
        {
            MessageBox.Show("Type invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(textMontant.Text))
        {
            MessageBox.Show("Veuillez saisir un montant.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string montantTexte = textMontant.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(montantTexte, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal montant) || montant <= 0)
        {
            MessageBox.Show("Montant invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        DateTime date = dateMouvement.Value.Date;
        int? categorieId = null;
        if (comboCategorie.SelectedValue != null && int.TryParse(comboCategorie.SelectedValue.ToString(), out int id))
        {
            categorieId = id;
        }

        string description = textDescription.Text.Trim();

        try
        {
            if (_currentEditId.HasValue)
            {
                Database.UpdateMouvement(_currentEditId.Value, date, montant, type, _utilisateurId, categorieId, description);
            }
            else
            {
                Database.AddMouvement(date, montant, type, _utilisateurId, categorieId, description);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        textMontant.Clear();
        textDescription.Clear();

        _currentEditId = null;
        buttonAjouter.Text = "Ajouter";

        LoadCurrentMonthData();
    }

    private void buttonVoirRapport_Click(object? sender, EventArgs e)
    {
        LoadCurrentMonthData();
    }

    private void dateMois_ValueChanged(object? sender, EventArgs e)
    {
        LoadCurrentMonthData();
    }

    private void LoadCurrentMonthData()
    {
        DateTime selectedMonth = dateMois.Value;
        int year = selectedMonth.Year;
        int month = selectedMonth.Month;

        DataTable mouvements = Database.GetMouvementsByMonth(_utilisateurId, year, month);
        gridMouvements.DataSource = mouvements;

        if (gridMouvements.Columns.Contains("CategorieId"))
        {
            gridMouvements.Columns["CategorieId"].Visible = false;
        }

        var (totalRevenu, totalDepense) = Database.GetTotalsByMonth(_utilisateurId, year, month);
        var culture = CultureInfo.GetCultureInfo("fr-FR");
        labelTotalRevenuValue.Text = totalRevenu.ToString("N0", culture);
        labelTotalDepenseValue.Text = totalDepense.ToString("N0", culture);
        decimal solde = totalRevenu - totalDepense;
        labelSoldeValue.Text = solde.ToString("N0", culture);
        labelSoldeValue.ForeColor = solde >= 0 ? Color.DarkGreen : Color.DarkRed;
    }

    private void buttonModifier_Click(object? sender, EventArgs e)
    {
        if (gridMouvements.CurrentRow == null)
        {
            MessageBox.Show("Veuillez sélectionner un mouvement dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var row = gridMouvements.CurrentRow;
        if (row?.Cells["Id"].Value == null)
        {
            return;
        }

        _currentEditId = Convert.ToInt32(row.Cells["Id"].Value);

        try
        {
            DateTime date = DateTime.Parse(row.Cells["Date"].Value?.ToString() ?? DateTime.Today.ToString("yyyy-MM-dd"));
            string type = row.Cells["Type"].Value?.ToString() ?? string.Empty;
            decimal montant = Convert.ToDecimal(row.Cells["Montant"].Value);
            string description = row.Cells["Description"].Value?.ToString() ?? string.Empty;

            int? categorieId = null;
            if (row.Cells["CategorieId"].Value != null && row.Cells["CategorieId"].Value != DBNull.Value)
            {
                categorieId = Convert.ToInt32(row.Cells["CategorieId"].Value);
            }

            dateMouvement.Value = date;

            if (!string.IsNullOrWhiteSpace(type))
            {
                int index = comboType.Items.IndexOf(type);
                if (index >= 0)
                {
                    comboType.SelectedIndex = index;
                }
            }

            LoadCategories();

            if (categorieId.HasValue)
            {
                comboCategorie.SelectedValue = categorieId.Value;
            }

            var culture = CultureInfo.InvariantCulture;
            textMontant.Text = montant.ToString("0.##", culture);
            textDescription.Text = description;

            buttonAjouter.Text = "Enregistrer";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de charger le mouvement sélectionné : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _currentEditId = null;
            buttonAjouter.Text = "Ajouter";
        }
    }

    private void buttonSupprimer_Click(object? sender, EventArgs e)
    {
        if (gridMouvements.CurrentRow == null)
        {
            MessageBox.Show("Veuillez sélectionner un mouvement dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var row = gridMouvements.CurrentRow;
        if (row?.Cells["Id"].Value == null)
        {
            return;
        }

        int id = Convert.ToInt32(row.Cells["Id"].Value);

        var confirm = MessageBox.Show("Voulez-vous vraiment supprimer ce mouvement ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Database.DeleteMouvement(id, _utilisateurId);
            _currentEditId = null;
            buttonAjouter.Text = "Ajouter";
            LoadCurrentMonthData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la suppression : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonDetails_Click(object? sender, EventArgs e)
    {
        if (gridMouvements.CurrentRow == null)
        {
            MessageBox.Show("Veuillez sélectionner un mouvement dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var row = gridMouvements.CurrentRow;
        if (row == null)
        {
            return;
        }

        try
        {
            DateTime date = DateTime.Parse(row.Cells["Date"].Value?.ToString() ?? DateTime.Today.ToString("yyyy-MM-dd"));
            string type = row.Cells["Type"].Value?.ToString() ?? string.Empty;
            string categorie = row.Cells["Categorie"].Value?.ToString() ?? "(aucune)";
            decimal montant = Convert.ToDecimal(row.Cells["Montant"].Value);
            string description = row.Cells["Description"].Value?.ToString() ?? string.Empty;

            var culture = CultureInfo.GetCultureInfo("fr-FR");
            string message =
                $"Date : {date:dd/MM/yyyy}\n" +
                $"Type : {type}\n" +
                $"Catégorie : {categorie}\n" +
                $"Montant : {montant.ToString("N0", culture)}\n" +
                $"Description : {description}";

            MessageBox.Show(message, "Détails du mouvement", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible d'afficher les détails : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonDeconnexion_Click(object? sender, EventArgs e)
    {
        Program.ReloginRequested = true;
        Close();
    }
}
