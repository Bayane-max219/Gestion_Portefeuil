namespace Gestion_Portefeuil;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.labelDate = new System.Windows.Forms.Label();
        this.dateMouvement = new System.Windows.Forms.DateTimePicker();
        this.labelType = new System.Windows.Forms.Label();
        this.comboType = new System.Windows.Forms.ComboBox();
        this.labelCategorie = new System.Windows.Forms.Label();
        this.comboCategorie = new System.Windows.Forms.ComboBox();
        this.labelMontant = new System.Windows.Forms.Label();
        this.textMontant = new System.Windows.Forms.TextBox();
        this.labelDescription = new System.Windows.Forms.Label();
        this.textDescription = new System.Windows.Forms.TextBox();
        this.buttonAjouter = new System.Windows.Forms.Button();
        this.gridMouvements = new System.Windows.Forms.DataGridView();
        this.labelMois = new System.Windows.Forms.Label();
        this.dateMois = new System.Windows.Forms.DateTimePicker();
        this.buttonVoirRapport = new System.Windows.Forms.Button();
        this.buttonModifier = new System.Windows.Forms.Button();
        this.buttonSupprimer = new System.Windows.Forms.Button();
        this.buttonDetails = new System.Windows.Forms.Button();
        this.labelTotalRevenu = new System.Windows.Forms.Label();
        this.labelTotalRevenuValue = new System.Windows.Forms.Label();
        this.labelTotalDepense = new System.Windows.Forms.Label();
        this.labelTotalDepenseValue = new System.Windows.Forms.Label();
        this.labelSolde = new System.Windows.Forms.Label();
        this.labelSoldeValue = new System.Windows.Forms.Label();
        this.buttonDeconnexion = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.gridMouvements)).BeginInit();
        this.SuspendLayout();
        // 
        // labelDate
        // 
        this.labelDate.AutoSize = true;
        this.labelDate.Location = new System.Drawing.Point(12, 15);
        this.labelDate.Name = "labelDate";
        this.labelDate.Size = new System.Drawing.Size(34, 15);
        this.labelDate.TabIndex = 0;
        this.labelDate.Text = "Date";
        // 
        // dateMouvement
        // 
        this.dateMouvement.Location = new System.Drawing.Point(80, 12);
        this.dateMouvement.Name = "dateMouvement";
        this.dateMouvement.Size = new System.Drawing.Size(200, 23);
        this.dateMouvement.TabIndex = 1;
        // 
        // labelType
        // 
        this.labelType.AutoSize = true;
        this.labelType.Location = new System.Drawing.Point(300, 15);
        this.labelType.Name = "labelType";
        this.labelType.Size = new System.Drawing.Size(32, 15);
        this.labelType.TabIndex = 2;
        this.labelType.Text = "Type";
        // 
        // comboType
        // 
        this.comboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboType.FormattingEnabled = true;
        this.comboType.Location = new System.Drawing.Point(338, 12);
        this.comboType.Name = "comboType";
        this.comboType.Size = new System.Drawing.Size(121, 23);
        this.comboType.TabIndex = 3;
        this.comboType.SelectedIndexChanged += new System.EventHandler(this.comboType_SelectedIndexChanged);
        // 
        // labelCategorie
        // 
        this.labelCategorie.AutoSize = true;
        this.labelCategorie.Location = new System.Drawing.Point(480, 15);
        this.labelCategorie.Name = "labelCategorie";
        this.labelCategorie.Size = new System.Drawing.Size(58, 15);
        this.labelCategorie.TabIndex = 4;
        this.labelCategorie.Text = "Catégorie";
        // 
        // comboCategorie
        // 
        this.comboCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboCategorie.FormattingEnabled = true;
        this.comboCategorie.Location = new System.Drawing.Point(544, 12);
        this.comboCategorie.Name = "comboCategorie";
        this.comboCategorie.Size = new System.Drawing.Size(180, 23);
        this.comboCategorie.TabIndex = 5;
        // 
        // labelMontant
        // 
        this.labelMontant.AutoSize = true;
        this.labelMontant.Location = new System.Drawing.Point(12, 50);
        this.labelMontant.Name = "labelMontant";
        this.labelMontant.Size = new System.Drawing.Size(55, 15);
        this.labelMontant.TabIndex = 6;
        this.labelMontant.Text = "Montant";
        // 
        // textMontant
        // 
        this.textMontant.Location = new System.Drawing.Point(80, 47);
        this.textMontant.Name = "textMontant";
        this.textMontant.Size = new System.Drawing.Size(200, 23);
        this.textMontant.TabIndex = 7;
        // 
        // labelDescription
        // 
        this.labelDescription.AutoSize = true;
        this.labelDescription.Location = new System.Drawing.Point(300, 50);
        this.labelDescription.Name = "labelDescription";
        this.labelDescription.Size = new System.Drawing.Size(67, 15);
        this.labelDescription.TabIndex = 8;
        this.labelDescription.Text = "Description";
        // 
        // textDescription
        // 
        this.textDescription.Location = new System.Drawing.Point(373, 47);
        this.textDescription.Name = "textDescription";
        this.textDescription.Size = new System.Drawing.Size(351, 23);
        this.textDescription.TabIndex = 9;
        // 
        // buttonAjouter
        // 
        this.buttonAjouter.Location = new System.Drawing.Point(742, 44);
        this.buttonAjouter.Name = "buttonAjouter";
        this.buttonAjouter.Size = new System.Drawing.Size(120, 32);
        this.buttonAjouter.TabIndex = 10;
        this.buttonAjouter.Text = "Ajouter";
        this.buttonAjouter.UseVisualStyleBackColor = true;
        this.buttonAjouter.Click += new System.EventHandler(this.buttonAjouter_Click);
        this.buttonAjouter.BackColor = System.Drawing.Color.FromArgb(100, 181, 246);
        this.buttonAjouter.ForeColor = System.Drawing.Color.White;
        this.buttonAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.buttonAjouter.FlatAppearance.BorderSize = 0;
        // 
        // gridMouvements
        // 
        this.gridMouvements.AllowUserToAddRows = false;
        this.gridMouvements.AllowUserToDeleteRows = false;
        this.gridMouvements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.gridMouvements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.gridMouvements.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this.gridMouvements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridMouvements.Location = new System.Drawing.Point(12, 150);
        this.gridMouvements.MultiSelect = false;
        this.gridMouvements.Name = "gridMouvements";
        this.gridMouvements.ReadOnly = true;
        this.gridMouvements.RowTemplate.Height = 32;
        this.gridMouvements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridMouvements.Size = new System.Drawing.Size(830, 280);
        this.gridMouvements.TabIndex = 11;
        this.gridMouvements.BackgroundColor = System.Drawing.Color.White;
        this.gridMouvements.EnableHeadersVisualStyles = false;
        System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
        headerStyle.BackColor = System.Drawing.Color.FromArgb(165, 214, 167);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this.gridMouvements.ColumnHeadersDefaultCellStyle = headerStyle;
        System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        cellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
        cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(200, 230, 201);
        cellStyle.SelectionForeColor = System.Drawing.Color.Black;
        this.gridMouvements.DefaultCellStyle = cellStyle;
        System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
        alternatingStyle.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
        this.gridMouvements.AlternatingRowsDefaultCellStyle = alternatingStyle;
        this.gridMouvements.RowHeadersVisible = false;
        // 
        // labelMois
        // 
        this.labelMois.AutoSize = true;
        this.labelMois.Location = new System.Drawing.Point(12, 95);
        this.labelMois.Name = "labelMois";
        this.labelMois.Size = new System.Drawing.Size(32, 15);
        this.labelMois.TabIndex = 12;
        this.labelMois.Text = "Mois";
        // 
        // dateMois
        // 
        this.dateMois.CustomFormat = "MM/yyyy";
        this.dateMois.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dateMois.Location = new System.Drawing.Point(80, 92);
        this.dateMois.Name = "dateMois";
        this.dateMois.ShowUpDown = true;
        this.dateMois.Size = new System.Drawing.Size(100, 23);
        this.dateMois.TabIndex = 13;
        this.dateMois.ValueChanged += new System.EventHandler(this.dateMois_ValueChanged);
        // 
        // buttonVoirRapport
        // 
        this.buttonVoirRapport.Location = new System.Drawing.Point(200, 90);
        this.buttonVoirRapport.Name = "buttonVoirRapport";
        this.buttonVoirRapport.Size = new System.Drawing.Size(130, 30);
        this.buttonVoirRapport.TabIndex = 14;
        this.buttonVoirRapport.Text = "Voir rapport";
        this.buttonVoirRapport.UseVisualStyleBackColor = true;
        this.buttonVoirRapport.Click += new System.EventHandler(this.buttonVoirRapport_Click);
        this.buttonVoirRapport.BackColor = System.Drawing.Color.FromArgb(100, 181, 246);
        this.buttonVoirRapport.ForeColor = System.Drawing.Color.White;
        this.buttonVoirRapport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.buttonVoirRapport.FlatAppearance.BorderSize = 0;
        // 
        // buttonModifier
        // 
        this.buttonModifier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.buttonModifier.Location = new System.Drawing.Point(514, 120);
        this.buttonModifier.Name = "buttonModifier";
        this.buttonModifier.Size = new System.Drawing.Size(100, 26);
        this.buttonModifier.TabIndex = 15;
        this.buttonModifier.Text = "Modifier";
        this.buttonModifier.UseVisualStyleBackColor = true;
        this.buttonModifier.BackColor = System.Drawing.Color.FromArgb(255, 224, 178);
        this.buttonModifier.ForeColor = System.Drawing.Color.FromArgb(102, 51, 0);
        this.buttonModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.buttonModifier.FlatAppearance.BorderSize = 0;
        this.buttonModifier.Click += new System.EventHandler(this.buttonModifier_Click);
        // 
        // buttonSupprimer
        // 
        this.buttonSupprimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.buttonSupprimer.Location = new System.Drawing.Point(620, 120);
        this.buttonSupprimer.Name = "buttonSupprimer";
        this.buttonSupprimer.Size = new System.Drawing.Size(100, 26);
        this.buttonSupprimer.TabIndex = 16;
        this.buttonSupprimer.Text = "Supprimer";
        this.buttonSupprimer.UseVisualStyleBackColor = true;
        this.buttonSupprimer.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
        this.buttonSupprimer.ForeColor = System.Drawing.Color.White;
        this.buttonSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.buttonSupprimer.FlatAppearance.BorderSize = 0;
        this.buttonSupprimer.Click += new System.EventHandler(this.buttonSupprimer_Click);
        // 
        // buttonDetails
        // 
        this.buttonDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.buttonDetails.Location = new System.Drawing.Point(726, 120);
        this.buttonDetails.Name = "buttonDetails";
        this.buttonDetails.Size = new System.Drawing.Size(106, 26);
        this.buttonDetails.TabIndex = 17;
        this.buttonDetails.Text = "Voir détails";
        this.buttonDetails.UseVisualStyleBackColor = true;
        this.buttonDetails.BackColor = System.Drawing.Color.FromArgb(200, 230, 201);
        this.buttonDetails.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
        this.buttonDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.buttonDetails.FlatAppearance.BorderSize = 0;
        this.buttonDetails.Click += new System.EventHandler(this.buttonDetails_Click);
        // 
        // labelTotalRevenu
        // 
        this.labelTotalRevenu.AutoSize = true;
        this.labelTotalRevenu.Location = new System.Drawing.Point(360, 95);
        this.labelTotalRevenu.Name = "labelTotalRevenu";
        this.labelTotalRevenu.Size = new System.Drawing.Size(89, 19);
        this.labelTotalRevenu.TabIndex = 15;
        this.labelTotalRevenu.Text = "Revenus :";
        this.labelTotalRevenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        // 
        // labelTotalRevenuValue
        // 
        this.labelTotalRevenuValue.AutoSize = true;
        this.labelTotalRevenuValue.Location = new System.Drawing.Point(448, 95);
        this.labelTotalRevenuValue.Name = "labelTotalRevenuValue";
        this.labelTotalRevenuValue.Size = new System.Drawing.Size(28, 15);
        this.labelTotalRevenuValue.TabIndex = 16;
        this.labelTotalRevenuValue.Text = "0,00";
        // 
        // labelTotalDepense
        // 
        this.labelTotalDepense.AutoSize = true;
        this.labelTotalDepense.Location = new System.Drawing.Point(500, 95);
        this.labelTotalDepense.Name = "labelTotalDepense";
        this.labelTotalDepense.Size = new System.Drawing.Size(97, 19);
        this.labelTotalDepense.TabIndex = 17;
        this.labelTotalDepense.Text = "Dépenses :";
        this.labelTotalDepense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        // 
        // labelTotalDepenseValue
        // 
        this.labelTotalDepenseValue.AutoSize = true;
        this.labelTotalDepenseValue.Location = new System.Drawing.Point(596, 95);
        this.labelTotalDepenseValue.Name = "labelTotalDepenseValue";
        this.labelTotalDepenseValue.Size = new System.Drawing.Size(28, 15);
        this.labelTotalDepenseValue.TabIndex = 18;
        this.labelTotalDepenseValue.Text = "0,00";
        // 
        // labelSolde
        // 
        this.labelSolde.AutoSize = true;
        this.labelSolde.Location = new System.Drawing.Point(650, 95);
        this.labelSolde.Name = "labelSolde";
        this.labelSolde.Size = new System.Drawing.Size(44, 19);
        this.labelSolde.TabIndex = 19;
        this.labelSolde.Text = "Solde :";
        this.labelSolde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        // 
        // labelSoldeValue
        // 
        this.labelSoldeValue.AutoSize = true;
        this.labelSoldeValue.Location = new System.Drawing.Point(694, 95);
        this.labelSoldeValue.Name = "labelSoldeValue";
        this.labelSoldeValue.Size = new System.Drawing.Size(28, 15);
        this.labelSoldeValue.TabIndex = 20;
        this.labelSoldeValue.Text = "0,00";
        // 
        // buttonDeconnexion
        // 
        this.buttonDeconnexion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.buttonDeconnexion.Location = new System.Drawing.Point(720, 12);
        this.buttonDeconnexion.Name = "buttonDeconnexion";
        this.buttonDeconnexion.Size = new System.Drawing.Size(120, 30);
        this.buttonDeconnexion.TabIndex = 21;
        this.buttonDeconnexion.Text = "Déconnexion";
        this.buttonDeconnexion.UseVisualStyleBackColor = true;
        this.buttonDeconnexion.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
        this.buttonDeconnexion.ForeColor = System.Drawing.Color.White;
        this.buttonDeconnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.buttonDeconnexion.FlatAppearance.BorderSize = 0;
        this.buttonDeconnexion.Click += new System.EventHandler(this.buttonDeconnexion_Click);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(854, 460);
        this.Controls.Add(this.buttonDetails);
        this.Controls.Add(this.buttonSupprimer);
        this.Controls.Add(this.buttonModifier);
        this.Controls.Add(this.buttonDeconnexion);
        this.Controls.Add(this.labelSoldeValue);
        this.Controls.Add(this.labelSolde);
        this.Controls.Add(this.labelTotalDepenseValue);
        this.Controls.Add(this.labelTotalDepense);
        this.Controls.Add(this.labelTotalRevenuValue);
        this.Controls.Add(this.labelTotalRevenu);
        this.Controls.Add(this.buttonVoirRapport);
        this.Controls.Add(this.dateMois);
        this.Controls.Add(this.labelMois);
        this.Controls.Add(this.gridMouvements);
        this.Controls.Add(this.buttonAjouter);
        this.Controls.Add(this.textDescription);
        this.Controls.Add(this.labelDescription);
        this.Controls.Add(this.textMontant);
        this.Controls.Add(this.labelMontant);
        this.Controls.Add(this.comboCategorie);
        this.Controls.Add(this.labelCategorie);
        this.Controls.Add(this.comboType);
        this.Controls.Add(this.labelType);
        this.Controls.Add(this.dateMouvement);
        this.Controls.Add(this.labelDate);
        this.Name = "Form1";
        this.Text = "Gestion de budget";
        this.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
        this.Font = new System.Drawing.Font("Segoe UI", 10F);
        ((System.ComponentModel.ISupportInitialize)(this.gridMouvements)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label labelDate;
    private System.Windows.Forms.DateTimePicker dateMouvement;
    private System.Windows.Forms.Label labelType;
    private System.Windows.Forms.ComboBox comboType;
    private System.Windows.Forms.Label labelCategorie;
    private System.Windows.Forms.ComboBox comboCategorie;
    private System.Windows.Forms.Label labelMontant;
    private System.Windows.Forms.TextBox textMontant;
    private System.Windows.Forms.Label labelDescription;
    private System.Windows.Forms.TextBox textDescription;
    private System.Windows.Forms.Button buttonAjouter;
    private System.Windows.Forms.DataGridView gridMouvements;
    private System.Windows.Forms.Label labelMois;
    private System.Windows.Forms.DateTimePicker dateMois;
    private System.Windows.Forms.Button buttonVoirRapport;
    private System.Windows.Forms.Button buttonModifier;
    private System.Windows.Forms.Button buttonSupprimer;
    private System.Windows.Forms.Button buttonDetails;
    private System.Windows.Forms.Label labelTotalRevenu;
    private System.Windows.Forms.Label labelTotalRevenuValue;
    private System.Windows.Forms.Label labelTotalDepense;
    private System.Windows.Forms.Label labelTotalDepenseValue;
    private System.Windows.Forms.Label labelSolde;
    private System.Windows.Forms.Label labelSoldeValue;
    private System.Windows.Forms.Button buttonDeconnexion;
}
