namespace Gestion_Portefeuil
{
    partial class LoginForm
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

        private void InitializeComponent()
        {
            this.labelTitre = new System.Windows.Forms.Label();
            this.labelNom = new System.Windows.Forms.Label();
            this.textNom = new System.Windows.Forms.TextBox();
            this.labelLogin = new System.Windows.Forms.Label();
            this.textLogin = new System.Windows.Forms.TextBox();
            this.labelMotDePasse = new System.Windows.Forms.Label();
            this.textMotDePasse = new System.Windows.Forms.TextBox();
            this.buttonConnexion = new System.Windows.Forms.Button();
            this.buttonCreerCompte = new System.Windows.Forms.Button();
            this.buttonQuitter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitre
            // 
            this.labelTitre.AutoSize = true;
            this.labelTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelTitre.Location = new System.Drawing.Point(30, 20);
            this.labelTitre.Name = "labelTitre";
            this.labelTitre.Size = new System.Drawing.Size(214, 21);
            this.labelTitre.TabIndex = 0;
            this.labelTitre.Text = "Connexion / Création compte";
            // 
            // labelNom
            // 
            this.labelNom.AutoSize = true;
            this.labelNom.Location = new System.Drawing.Point(30, 60);
            this.labelNom.Name = "labelNom";
            this.labelNom.Size = new System.Drawing.Size(38, 15);
            this.labelNom.TabIndex = 1;
            this.labelNom.Text = "Nom";
            // 
            // textNom
            // 
            this.textNom.Location = new System.Drawing.Point(120, 57);
            this.textNom.Name = "textNom";
            this.textNom.Size = new System.Drawing.Size(220, 23);
            this.textNom.TabIndex = 2;
            // 
            // labelLogin
            // 
            this.labelLogin.AutoSize = true;
            this.labelLogin.Location = new System.Drawing.Point(30, 95);
            this.labelLogin.Name = "labelLogin";
            this.labelLogin.Size = new System.Drawing.Size(40, 15);
            this.labelLogin.TabIndex = 3;
            this.labelLogin.Text = "Login";
            // 
            // textLogin
            // 
            this.textLogin.Location = new System.Drawing.Point(120, 92);
            this.textLogin.Name = "textLogin";
            this.textLogin.Size = new System.Drawing.Size(220, 23);
            this.textLogin.TabIndex = 4;
            // 
            // labelMotDePasse
            // 
            this.labelMotDePasse.AutoSize = true;
            this.labelMotDePasse.Location = new System.Drawing.Point(30, 130);
            this.labelMotDePasse.Name = "labelMotDePasse";
            this.labelMotDePasse.Size = new System.Drawing.Size(80, 15);
            this.labelMotDePasse.TabIndex = 5;
            this.labelMotDePasse.Text = "Mot de passe";
            // 
            // textMotDePasse
            // 
            this.textMotDePasse.Location = new System.Drawing.Point(120, 127);
            this.textMotDePasse.Name = "textMotDePasse";
            this.textMotDePasse.PasswordChar = '*';
            this.textMotDePasse.Size = new System.Drawing.Size(220, 23);
            this.textMotDePasse.TabIndex = 6;
            // 
            // buttonConnexion
            // 
            this.buttonConnexion.Location = new System.Drawing.Point(30, 180);
            this.buttonConnexion.Name = "buttonConnexion";
            this.buttonConnexion.Size = new System.Drawing.Size(90, 30);
            this.buttonConnexion.TabIndex = 7;
            this.buttonConnexion.Text = "Connexion";
            this.buttonConnexion.UseVisualStyleBackColor = true;
            this.buttonConnexion.Click += new System.EventHandler(this.buttonConnexion_Click);
            // 
            // buttonCreerCompte
            // 
            this.buttonCreerCompte.Location = new System.Drawing.Point(140, 180);
            this.buttonCreerCompte.Name = "buttonCreerCompte";
            this.buttonCreerCompte.Size = new System.Drawing.Size(110, 30);
            this.buttonCreerCompte.TabIndex = 8;
            this.buttonCreerCompte.Text = "Créer compte";
            this.buttonCreerCompte.UseVisualStyleBackColor = true;
            this.buttonCreerCompte.Click += new System.EventHandler(this.buttonCreerCompte_Click);
            // 
            // buttonQuitter
            // 
            this.buttonQuitter.Location = new System.Drawing.Point(270, 180);
            this.buttonQuitter.Name = "buttonQuitter";
            this.buttonQuitter.Size = new System.Drawing.Size(70, 30);
            this.buttonQuitter.TabIndex = 9;
            this.buttonQuitter.Text = "Quitter";
            this.buttonQuitter.UseVisualStyleBackColor = true;
            this.buttonQuitter.Click += new System.EventHandler(this.buttonQuitter_Click);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 241);
            this.Controls.Add(this.buttonQuitter);
            this.Controls.Add(this.buttonCreerCompte);
            this.Controls.Add(this.buttonConnexion);
            this.Controls.Add(this.textMotDePasse);
            this.Controls.Add(this.labelMotDePasse);
            this.Controls.Add(this.textLogin);
            this.Controls.Add(this.labelLogin);
            this.Controls.Add(this.textNom);
            this.Controls.Add(this.labelNom);
            this.Controls.Add(this.labelTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connexion";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelTitre;
        private System.Windows.Forms.Label labelNom;
        private System.Windows.Forms.TextBox textNom;
        private System.Windows.Forms.Label labelLogin;
        private System.Windows.Forms.TextBox textLogin;
        private System.Windows.Forms.Label labelMotDePasse;
        private System.Windows.Forms.TextBox textMotDePasse;
        private System.Windows.Forms.Button buttonConnexion;
        private System.Windows.Forms.Button buttonCreerCompte;
        private System.Windows.Forms.Button buttonQuitter;
    }
}
