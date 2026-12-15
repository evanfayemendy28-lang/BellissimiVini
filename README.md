# BellissimiVini

Application de gestion d’un stock de bouteilles de vin, développée en C# avec Windows Forms et .NET 10. Les données sont stockées dans MySQL.

## Préparer la base de données

1. Installer et démarrer un serveur MySQL.
2. Ouvrir MySQL Workbench ou un client MySQL.
3. Exécuter le script SQL ci-dessous pour créer la base `vin` et ses tables.
4. Créer un utilisateur MySQL autorisé à accéder à cette base.

```sql
create database vin;
use vin;

CREATE TABLE Utilisateur(
   Id_Utilisateur SMALLINT UNSIGNED AUTO_INCREMENT,
   nom VARCHAR(50),
   email VARCHAR(50),
   mot_de_passe VARCHAR(255) NOT NULL,
   PRIMARY KEY(Id_Utilisateur)
);

CREATE TABLE Role(
   Id_Role TINYINT UNSIGNED AUTO_INCREMENT,
   nom VARCHAR(50),
   description VARCHAR(50),
   PRIMARY KEY(Id_Role)
);

CREATE TABLE Region(
   Id_Region SMALLINT UNSIGNED AUTO_INCREMENT,
   nom VARCHAR(50),
   PRIMARY KEY(Id_Region)
);

CREATE TABLE Type(
   Id_Type TINYINT UNSIGNED AUTO_INCREMENT,
   nom VARCHAR(50),
   description VARCHAR(50),
   PRIMARY KEY(Id_Type)
);

CREATE TABLE Bouteille(
   Id_Bouteille INT UNSIGNED AUTO_INCREMENT,
   code_barre VARCHAR(50),
   date_entree DATE DEFAULT (CURDATE()),
   nom VARCHAR(50),
   description VARCHAR(50),
   prix DECIMAL(10,2) UNSIGNED,
   Id_Region SMALLINT UNSIGNED NOT NULL,
   PRIMARY KEY(Id_Bouteille),
   FOREIGN KEY(Id_Region) REFERENCES Region(Id_Region)
);

CREATE TABLE Connexion(
   Id_Connexion INT UNSIGNED AUTO_INCREMENT,
   date_ DATETIME DEFAULT CURRENT_TIMESTAMP,
   Id_Utilisateur SMALLINT UNSIGNED NOT NULL,
   PRIMARY KEY(Id_Connexion),
   FOREIGN KEY(Id_Utilisateur) REFERENCES Utilisateur(Id_Utilisateur)
);

CREATE TABLE Zone(
   Id_Zone SMALLINT UNSIGNED AUTO_INCREMENT,
   nom VARCHAR(50),
   PRIMARY KEY(Id_Zone)
);

CREATE TABLE Emplacement(
   Id_Emplacement SMALLINT UNSIGNED AUTO_INCREMENT,
   rangee TINYINT UNSIGNED,
   colonne TINYINT UNSIGNED,
   capacite_max SMALLINT UNSIGNED,
   Id_Zone SMALLINT UNSIGNED NOT NULL,
   PRIMARY KEY(Id_Emplacement),
   FOREIGN KEY(Id_Zone) REFERENCES Zone(Id_Zone)
);

CREATE TABLE attribuer_a(
   Id_Utilisateur SMALLINT UNSIGNED,
   Id_Role TINYINT UNSIGNED,
   PRIMARY KEY(Id_Utilisateur, Id_Role),
   FOREIGN KEY(Id_Utilisateur) REFERENCES Utilisateur(Id_Utilisateur),
   FOREIGN KEY(Id_Role) REFERENCES Role(Id_Role)
);

CREATE TABLE classifie(
   Id_Type TINYINT UNSIGNED,
   Id_Bouteille INT UNSIGNED,
   PRIMARY KEY(Id_Type, Id_Bouteille),
   FOREIGN KEY(Id_Type) REFERENCES Type(Id_Type),
   FOREIGN KEY(Id_Bouteille) REFERENCES Bouteille(Id_Bouteille)
);

CREATE TABLE Mouvement(
   Id_Utilisateur SMALLINT UNSIGNED,
   Id_Emplacement SMALLINT UNSIGNED,
   Id_Bouteille INT UNSIGNED,
   date_ DATETIME DEFAULT CURRENT_TIMESTAMP,
   PRIMARY KEY(Id_Utilisateur, Id_Emplacement, Id_Bouteille),
   FOREIGN KEY(Id_Utilisateur) REFERENCES Utilisateur(Id_Utilisateur),
   FOREIGN KEY(Id_Emplacement) REFERENCES Emplacement(Id_Emplacement),
   FOREIGN KEY(Id_Bouteille) REFERENCES Bouteille(Id_Bouteille)
);
```

## Configurer la connexion

Avant de lancer l’application, modifier les informations de connexion dans `BellissimiVini/model/DatabaseConnection.cs` :

- `Server` : adresse IP ou nom de l’ordinateur hébergeant MySQL ;
- `Port` : port MySQL (souvent `3306`) ;
- `Database` : nom de la base (`vin`) ;
- `Uid` : utilisateur MySQL créé pour l’application ;
- `Pwd` : mot de passe de cet utilisateur.

Ne pas conserver les identifiants d’exemple en production. L’ordinateur exécutant l’application doit pouvoir joindre le serveur MySQL sur le port configuré.

## Lancer l’application

Ouvrir `BellissimiVini.slnx` avec Visual Studio, restaurer les dépendances NuGet, puis lancer le projet `BellissimiVini`.
