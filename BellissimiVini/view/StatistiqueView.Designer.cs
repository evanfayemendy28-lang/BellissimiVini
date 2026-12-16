namespace BellissimiVini.view
{
    partial class StatistiqueView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatistiqueView));
            lblTitre = new Label();
            lblNbBouteilles = new Label();
            lblValeurTotale = new Label();
            lblRegion = new Label();
            lblType = new Label();
            dgvRegions = new DataGridView();
            dgvTypes = new DataGridView();
            btnRetour = new Button();
            btnActualiser = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRegions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTypes).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.BackColor = Color.Transparent;
            lblTitre.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(25, 18);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(301, 37);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Statistiques de la cave";
            // 
            // lblNbBouteilles
            // 
            lblNbBouteilles.AutoSize = true;
            lblNbBouteilles.BackColor = Color.Transparent;
            lblNbBouteilles.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNbBouteilles.Location = new Point(25, 77);
            lblNbBouteilles.Name = "lblNbBouteilles";
            lblNbBouteilles.Size = new Size(184, 21);
            lblNbBouteilles.TabIndex = 1;
            lblNbBouteilles.Text = "Nombre de bouteilles :";
            // 
            // lblValeurTotale
            // 
            lblValeurTotale.AutoSize = true;
            lblValeurTotale.BackColor = Color.Transparent;
            lblValeurTotale.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValeurTotale.Location = new Point(548, 77);
            lblValeurTotale.Name = "lblValeurTotale";
            lblValeurTotale.Size = new Size(116, 21);
            lblValeurTotale.TabIndex = 2;
            lblValeurTotale.Text = "Valeur totale :";
            // 
            // lblRegion
            // 
            lblRegion.AutoSize = true;
            lblRegion.BackColor = Color.Transparent;
            lblRegion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRegion.Location = new Point(25, 136);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(149, 19);
            lblRegion.TabIndex = 3;
            lblRegion.Text = "Bouteilles par région";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.BackColor = Color.Transparent;
            lblType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblType.Location = new Point(548, 136);
            lblType.Name = "lblType";
            lblType.Size = new Size(135, 19);
            lblType.TabIndex = 4;
            lblType.Text = "Bouteilles par type";
            // 
            // dgvRegions
            // 
            dgvRegions.AllowUserToAddRows = false;
            dgvRegions.AllowUserToDeleteRows = false;
            dgvRegions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegions.Location = new Point(24, 167);
            dgvRegions.Name = "dgvRegions";
            dgvRegions.ReadOnly = true;
            dgvRegions.RowHeadersVisible = false;
            dgvRegions.Size = new Size(500, 420);
            dgvRegions.TabIndex = 5;
            // 
            // dgvTypes
            // 
            dgvTypes.AllowUserToAddRows = false;
            dgvTypes.AllowUserToDeleteRows = false;
            dgvTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTypes.Location = new Point(544, 167);
            dgvTypes.Name = "dgvTypes";
            dgvTypes.ReadOnly = true;
            dgvTypes.Size = new Size(500, 420);
            dgvTypes.TabIndex = 6;
            // 
            // btnRetour
            // 
            btnRetour.AutoSize = true;
            btnRetour.Location = new Point(180, 613);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(138, 33);
            btnRetour.TabIndex = 7;
            btnRetour.Text = "Retour au menu";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.AutoSize = true;
            btnActualiser.Location = new Point(335, 613);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(138, 33);
            btnActualiser.TabIndex = 8;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.AutoSize = true;
            btnQuitter.Location = new Point(25, 613);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(138, 33);
            btnQuitter.TabIndex = 9;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // StatistiqueView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1100, 700);
            Controls.Add(btnQuitter);
            Controls.Add(btnActualiser);
            Controls.Add(btnRetour);
            Controls.Add(dgvTypes);
            Controls.Add(dgvRegions);
            Controls.Add(lblType);
            Controls.Add(lblRegion);
            Controls.Add(lblValeurTotale);
            Controls.Add(lblNbBouteilles);
            Controls.Add(lblTitre);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1100, 700);
            Name = "StatistiqueView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Statistiques";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvRegions).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTypes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblNbBouteilles;
        private Label lblValeurTotale;
        private Label lblRegion;
        private Label lblType;
        private DataGridView dgvRegions;
        private DataGridView dgvTypes;
        private Button btnRetour;
        private Button btnActualiser;
        private Button btnQuitter;
    }
}
