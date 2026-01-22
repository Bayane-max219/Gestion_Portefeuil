# Gestion_Portefeuil

Application de **gestion de budget personnelle** développée en **C# / .NET 8 / WinForms** avec une base de données **SQLite**.

Chaque utilisateur possède son propre compte (login / mot de passe) et ses mouvements de budget (revenus / dépenses) sont **totalement isolés** de ceux des autres utilisateurs.

---

## 🎯 Objectif du projet

Fournir une application de bureau simple et professionnelle pour :

- Suivre ses **revenus** et **dépenses** au jour le jour.
- Visualiser un **rapport mensuel** (totaux revenus, totaux dépenses, solde).
- Gérer plusieurs **utilisateurs** sur le même PC, chacun avec ses données.
- Proposer une interface graphique claire, moderne (thème vert) et agréable à utiliser.

Ce projet est un bon exemple complet de :

- Application WinForms .NET 8
- Accès base de données SQLite
- Gestion d’authentification basique
- CRUD sur des données (mouvements de budget)

---

## ✨ Fonctionnalités principales

### Authentification & comptes utilisateurs

- Écran de **connexion** dédié (LoginForm).
- Création de compte depuis l’écran de connexion :
  - Nom
  - Login
  - Mot de passe
- Utilisateur par défaut créé automatiquement :
  - **login** : `admin`
  - **mot de passe** : `admin`
- **Déconnexion** depuis la fenêtre principale pour revenir à l’écran de login.
- Toutes les opérations (ajout / modification / suppression de mouvements, rapports mensuels) sont filtrées par `UtilisateurId`.

### Gestion des mouvements

- Saisie d’un **mouvement** :
  - Date
  - Type : `Revenu` ou `Depense`
  - Catégorie
  - Montant
  - Description (texte libre)
- Catégories par défaut créées dans la base :
  - **Revenus** : `Salaire`, `Autre revenu`
  - **Dépenses** : `Loyer`, `Nourriture`, `Transport`, `Loisir`, `Autre dépense`
- Possibilité de **modifier** un mouvement existant :
  - Sélection dans la grille, clic sur **Modifier** → les champs du formulaire se remplissent, puis clic sur **Enregistrer**.
- Possibilité de **supprimer** un mouvement :
  - Sélection dans la grille, clic sur **Supprimer** avec confirmation.
- Possibilité de **voir les détails** complets d’un mouvement :
  - Sélection dans la grille, clic sur **Voir détails** (popup avec récapitulatif).

### Rapport mensuel & totaux

- Sélection d’un **mois** via un `DateTimePicker` (format `MM/yyyy`).
- Bouton **"Voir rapport"** qui :
  - Recharge les mouvements pour le mois sélectionné.
  - Recalcule automatiquement :
    - Total **Revenus** du mois.
    - Total **Dépenses** du mois.
    - **Solde** = Revenus – Dépenses.
- Totaux formatés en **culture française** (`fr-FR`) :
  - Séparateur de milliers, pas de décimales.
  - Exemple : `1 500 000`.
- Couleurs visuelles :
  - Revenus en vert.
  - Dépenses en rouge.
  - Solde en vert si positif, rouge si négatif.

### Interface graphique (WinForms)

- Fenêtre principale **maximisée** au démarrage pour occuper l’écran.
- Thème général **vert** (fond, en-têtes de la grille, boutons).
- **Boutons colorés** pour une meilleure lisibilité :
  - **Ajouter** : bleu.
  - **Voir rapport** : bleu.
  - **Modifier** : orange clair.
  - **Supprimer** : rouge.
  - **Voir détails** : vert clair.
  - **Déconnexion** : rouge.
- `DataGridView` :
  - Remplissage automatique de la largeur.
  - Hauteur de lignes augmentée pour le confort.
  - Lignes alternées (blanc / vert très clair).
  - En-têtes avec fond vert et texte vert foncé.
  - Colonnes techniques (`CategorieId`) masquées pour l’utilisateur.
- **Logo personnalisé** :
  - Fichier `logo/logo.png` utilisé comme icône des fenêtres (login et principale) et de la barre des tâches.

---

## 🧰 Stack technique

- **Langage** : C#
- **Framework** : .NET 8 (WinForms)
- **Base de données** : SQLite
  - Package : `Microsoft.Data.Sqlite`
- **Système d’exploitation cible** : Windows

La base SQLite est stockée dans un fichier local créé automatiquement (via la classe `Database`).

---

## 🗄️ Modèle de données (SQLite)

### Tables

- **Utilisateur**
  - `Id` (PK, AUTOINCREMENT)
  - `Nom`
  - `Login`
  - `MotDePasse`

- **Categorie**
  - `Id` (PK, AUTOINCREMENT)
  - `Nom`
  - `Type` (`Revenu` / `Depense`)

- **Mouvement**
  - `Id` (PK, AUTOINCREMENT)
  - `Date` (texte au format `yyyy-MM-dd`)
  - `Montant` (REAL)
  - `Type` (`Revenu` / `Depense`)
  - `CategorieId` (FK vers `Categorie`)
  - `Description`
  - `UtilisateurId` (FK vers `Utilisateur`)

La classe `Database` se charge de :

- Créer les tables si elles n’existent pas.
- Insérer les catégories de base si la table est vide.
- Créer un utilisateur par défaut (`admin` / `admin`) si nécessaire.
- Mettre à jour d’anciens enregistrements pour leur associer un `UtilisateurId`.
- Fournir des méthodes de haut niveau :
  - `GetCategories` (par type : Revenu / Depense)
  - `AddMouvement`
  - `UpdateMouvement`
  - `DeleteMouvement`
  - `GetMouvementsByMonth` (filtré par utilisateur + mois)
  - `GetTotalsByMonth` (revenus & dépenses par mois et par utilisateur)
  - `CreateUtilisateur`, `Authenticate`…

---

## 📸 Captures d’écran

Les captures d’écran de l’application se trouvent dans le dossier `screenshoots/` du dépôt.

1. **Écran de connexion / création de compte**

   ![01 – Connexion et inscription](screenshoots/01-Inscription&Connexion.jpg)

2. **Fenêtre principale – Accueil et saisie des mouvements**

   ![02 – Accueil principal](screenshoots/02-Home.jpg)

3. **Fenêtre principale – Détails, modification et rapport mensuel**

   ![03 – Détails et rapport](screenshoots/03-Détails.jpg)

---

## 🚀 Prise en main

### Prérequis

- Windows
- **.NET 8 SDK** installé
  - Téléchargement : https://dotnet.microsoft.com/en-us/download

### Récupérer le projet

```bash
git clone https://github.com/Bayane-max219/Gestion_Portefeuil.git
cd Gestion_Portefeuil
```

### Lancer l’application

```bash
dotnet run
```

Au premier lancement :

- La base SQLite est créée automatiquement.
- Les catégories par défaut sont insérées.
- Un utilisateur par défaut est créé :
  - login : `admin`
  - mot de passe : `admin`

Tu peux ensuite créer d’autres comptes via l’écran de connexion.

---

## 🧑‍💻 Utilisation détaillée

1. **Connexion / création de compte**
   - Lancer l’application (`dotnet run`).
   - Soit se connecter avec un compte existant.
   - Soit créer un nouveau compte (Nom, Login, Mot de passe).

2. **Ajouter un mouvement**
   - Choisir la **Date**.
   - Choisir le **Type** : `Revenu` ou `Depense`.
   - Choisir la **Catégorie**.
   - Saisir le **Montant**.
   - (Optionnel) saisir une **Description**.
   - Cliquer sur **Ajouter**.

3. **Voir un rapport mensuel**
   - Sélectionner le **Mois** (format `MM/yyyy`).
   - Cliquer sur **Voir rapport**.
   - Consulter :
     - La liste des mouvements du mois.
     - Le total des **Revenus**.
     - Le total des **Dépenses**.
     - Le **Solde**.

4. **Modifier un mouvement**
   - Sélectionner la ligne dans la grille.
   - Cliquer sur **Modifier** → les champs en haut se remplissent.
   - Ajuster les valeurs voulues.
   - Cliquer sur **Enregistrer** (bouton Ajouter renommé temporairement).

5. **Supprimer un mouvement**
   - Sélectionner la ligne dans la grille.
   - Cliquer sur **Supprimer**.
   - Confirmer dans la boîte de dialogue.

6. **Voir les détails d’un mouvement**
   - Sélectionner la ligne dans la grille.
   - Cliquer sur **Voir détails**.
   - Une fenêtre affiche un récapitulatif lisible (date, type, catégorie, montant formaté, description).

7. **Déconnexion**
   - Cliquer sur **Déconnexion** en haut à droite.
   - Retour automatique à l’écran de connexion (possibilité de se reconnecter avec un autre compte).

---

## 🗂️ Structure du projet (simplifiée)

- `Program.cs` : point d’entrée de l’application, boucle login → Form1 avec gestion de déconnexion.
- `Database.cs` : gestion SQLite (création/migration des tables, CRUD, authentification, totaux mensuels).
- `LoginForm.cs` / `LoginForm.Designer.cs` : écran de connexion / création de compte + logo.
- `Form1.cs` / `Form1.Designer.cs` : fenêtre principale de gestion de budget (saisie, liste, totaux, CRUD, logo).
- `logo/logo.png` : icône de l’application (fenêtres & barre des tâches).
- `bin/`, `obj/` : dossiers générés automatiquement par .NET (ne pas modifier à la main).

---

## 📌 Améliorations possibles

Quelques pistes d’évolution du projet :

- Export des rapports (PDF, Excel, CSV).
- Filtrage avancé (par catégorie, plage de dates, texte de description).
- Graphiques (évolution du solde, répartition par catégorie).
- Sauvegarde / restauration de la base.
- Hashage des mots de passe (au lieu de stockage en clair) pour une meilleure sécurité.

---

## 📝 Licence

Projet réalisé à des fins pédagogiques et de démonstration.

Tu peux ajouter ici la licence de ton choix (MIT, GPL, …) en fonction de ton besoin.
