namespace BellissimiVini.view
{
    partial class GestionCaveView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitre = new Label();
            btnGestionBouteilles = new Button();
            dgvEmplacement = new DataGridView();
            gbDetails = new GroupBox();
            btnEnregistrer = new Button();
            btnNouveau = new Button();
            lblCapacite = new Label();
            lblColonne = new Label();
            nudCapacite = new NumericUpDown();
            nudColonne = new NumericUpDown();
            nudRangee = new NumericUpDown();
            lblRangee = new Label();
            cbZone = new ComboBox();
            lblZone = new Label();
            btnSupprimer = new Button();
            lblMessage = new Label();
            btnRetour = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEmplacement).BeginInit();
            gbDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudColonne).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRangee).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.BackColor = Color.Transparent;
            lblTitre.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(20, 15);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(360, 37);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Gestion des emplacements";
            // 
            // btnGestionBouteilles
            // 
            btnGestionBouteilles.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGestionBouteilles.Location = new Point(850, 20);
            btnGestionBouteilles.Name = "btnGestionBouteilles";
            btnGestionBouteilles.Size = new Size(220, 38);
            btnGestionBouteilles.TabIndex = 1;
            btnGestionBouteilles.Text = "Gestion des bouteilles";
            btnGestionBouteilles.UseVisualStyleBackColor = true;
            btnGestionBouteilles.Click += btnGestionBouteilles_Click;
            // 
            // dgvEmplacement
            // 
            dgvEmplacement.AccessibleName = "";
            dgvEmplacement.AllowUserToAddRows = false;
            dgvEmplacement.AllowUserToDeleteRows = false;
            dgvEmplacement.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmplacement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmplacement.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvEmplacement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmplacement.Location = new Point(20, 75);
            dgvEmplacement.Name = "dgvEmplacement";
            dgvEmplacement.ReadOnly = true;
            dgvEmplacement.Size = new Size(660, 540);
            dgvEmplacement.TabIndex = 3;
            // 
            // gbDetails
            // 
            gbDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            gbDetails.BackColor = Color.Transparent;
            gbDetails.BackgroundImage = Properties.Resources.Texture_bordeaux_veloutée_subtile;
            gbDetails.Controls.Add(btnEnregistrer);
            gbDetails.Controls.Add(btnNouveau);
            gbDetails.Controls.Add(lblCapacite);
            gbDetails.Controls.Add(lblColonne);
            gbDetails.Controls.Add(nudCapacite);
            gbDetails.Controls.Add(nudColonne);
            gbDetails.Controls.Add(nudRangee);
            gbDetails.Controls.Add(lblRangee);
            gbDetails.Controls.Add(cbZone);
            gbDetails.Controls.Add(lblZone);
            gbDetails.ForeColor = Color.White;
            gbDetails.Location = new Point(710, 75);
            gbDetails.Name = "gbDetails";
            gbDetails.Size = new Size(360, 400);
            gbDetails.TabIndex = 4;
            gbDetails.TabStop = false;
            gbDetails.Text = "Détails de l'emplacement";
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.ForeColor = Color.Black;
            btnEnregistrer.Location = new Point(185, 290);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(140, 38);
            btnEnregistrer.TabIndex = 8;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnNouveau
            // 
            btnNouveau.ForeColor = Color.Black;
            btnNouveau.Location = new Point(25, 290);
            btnNouveau.Name = "btnNouveau";
            btnNouveau.Size = new Size(140, 38);
            btnNouveau.TabIndex = 5;
            btnNouveau.Text = "Nouvel emplacement";
            btnNouveau.UseVisualStyleBackColor = true;
            btnNouveau.Click += btnNouveau_Click;
            // 
            // lblCapacite
            // 
            lblCapacite.AutoSize = true;
            lblCapacite.Location = new Point(25, 200);
            lblCapacite.Name = "lblCapacite";
            lblCapacite.Size = new Size(107, 15);
            lblCapacite.TabIndex = 7;
            lblCapacite.Text = "Capacité maximale";
            // 
            // lblColonne
            // 
            lblColonne.AutoSize = true;
            lblColonne.Location = new Point(185, 112);
            lblColonne.Name = "lblColonne";
            lblColonne.Size = new Size(52, 15);
            lblColonne.TabIndex = 6;
            lblColonne.Text = "Colonne";
            // 
            // nudCapacite
            // 
            nudCapacite.Location = new Point(22, 223);
            nudCapacite.Name = "nudCapacite";
            nudCapacite.Size = new Size(300, 23);
            nudCapacite.TabIndex = 5;
            // 
            // nudColonne
            // 
            nudColonne.Location = new Point(185, 138);
            nudColonne.Name = "nudColonne";
            nudColonne.Size = new Size(120, 23);
            nudColonne.TabIndex = 4;
            // 
            // nudRangee
            // 
            nudRangee.Location = new Point(25, 138);
            nudRangee.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudRangee.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRangee.Name = "nudRangee";
            nudRangee.Size = new Size(120, 23);
            nudRangee.TabIndex = 3;
            nudRangee.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRangee
            // 
            lblRangee.AutoSize = true;
            lblRangee.BackColor = Color.Transparent;
            lblRangee.Location = new Point(25, 112);
            lblRangee.Name = "lblRangee";
            lblRangee.Size = new Size(46, 15);
            lblRangee.TabIndex = 2;
            lblRangee.Text = "Rangée";
            // 
            // cbZone
            // 
            cbZone.FormattingEnabled = true;
            cbZone.Location = new Point(25, 60);
            cbZone.Name = "cbZone";
            cbZone.Size = new Size(300, 23);
            cbZone.TabIndex = 1;
            // 
            // lblZone
            // 
            lblZone.AutoSize = true;
            lblZone.BackColor = Color.Transparent;
            lblZone.ForeColor = Color.White;
            lblZone.Location = new Point(22, 35);
            lblZone.Name = "lblZone";
            lblZone.Size = new Size(34, 15);
            lblZone.TabIndex = 0;
            lblZone.Text = "Zone";
            // 
            // btnSupprimer
            // 
            btnSupprimer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSupprimer.Location = new Point(710, 495);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(200, 38);
            btnSupprimer.TabIndex = 9;
            btnSupprimer.Text = "Supprimer la sélection";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMessage.AutoSize = true;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.ForeColor = Color.Firebrick;
            lblMessage.Location = new Point(20, 625);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(38, 15);
            lblMessage.TabIndex = 10;
            lblMessage.Text = "label1";
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRetour.Location = new Point(917, 605);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(155, 35);
            btnRetour.TabIndex = 11;
            btnRetour.Text = "Retour au menu";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitter.Location = new Point(747, 605);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(155, 35);
            btnQuitter.TabIndex = 12;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // GestionCaveView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fond_projet_vin;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1084, 661);
            Controls.Add(btnQuitter);
            Controls.Add(btnSupprimer);
            Controls.Add(btnRetour);
            Controls.Add(lblMessage);
            Controls.Add(gbDetails);
            Controls.Add(dgvEmplacement);
            Controls.Add(btnGestionBouteilles);
            Controls.Add(lblTitre);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 600);
            Name = "GestionCaveView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion de la cave - Emplacements";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvEmplacement).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacite).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudColonne).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRangee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Button btnGestionBouteilles;
        private DataGridView dgvEmplacement;
        private GroupBox gbDetails;
        private Label lblZone;
        private Label lblRangee;
        private ComboBox cbZone;
        private NumericUpDown nudRangee;
        private Label lblCapacite;
        private Label lblColonne;
        private NumericUpDown nudCapacite;
        private NumericUpDown nudColonne;
        private Button btnNouveau;
        private Button btnEnregistrer;
        private Button btnSupprimer;
        private Label lblMessage;
        private Button btnRetour;
        private Button btnQuitter;
    }
}
