namespace BellissimiVini.view
{
    partial class GestionBouteillesView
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
            dgvBouteille = new DataGridView();
            gbStock = new GroupBox();
            cbEmplacement = new ComboBox();
            cbVin = new ComboBox();
            btnSortie = new Button();
            btnEntree = new Button();
            nudQuantite = new NumericUpDown();
            lblQuantite = new Label();
            lblEmplacement = new Label();
            lblVin = new Label();
            lblAideSortie = new Label();
            label1 = new Label();
            btnRetour = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBouteille).BeginInit();
            gbStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantite).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.BackColor = Color.Transparent;
            lblTitre.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(20, 15);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(300, 37);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Gestion des bouteilles";
            // 
            // dgvBouteille
            // 
            dgvBouteille.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvBouteille.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBouteille.Location = new Point(20, 75);
            dgvBouteille.Name = "dgvBouteille";
            dgvBouteille.Size = new Size(624, 540);
            dgvBouteille.TabIndex = 1;
            // 
            // gbStock
            // 
            gbStock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            gbStock.BackgroundImage = Properties.Resources.Texture_bordeaux_veloutée_subtile;
            gbStock.Controls.Add(cbEmplacement);
            gbStock.Controls.Add(cbVin);
            gbStock.Controls.Add(btnSortie);
            gbStock.Controls.Add(btnEntree);
            gbStock.Controls.Add(nudQuantite);
            gbStock.Controls.Add(lblQuantite);
            gbStock.Controls.Add(lblEmplacement);
            gbStock.Controls.Add(lblVin);
            gbStock.ForeColor = Color.White;
            gbStock.Location = new Point(650, 75);
            gbStock.Name = "gbStock";
            gbStock.Size = new Size(420, 320);
            gbStock.TabIndex = 2;
            gbStock.TabStop = false;
            gbStock.Text = "Entrée en stock";
            // 
            // cbEmplacement
            // 
            cbEmplacement.FormattingEnabled = true;
            cbEmplacement.Location = new Point(20, 144);
            cbEmplacement.Name = "cbEmplacement";
            cbEmplacement.Size = new Size(380, 23);
            cbEmplacement.TabIndex = 9;
            cbEmplacement.SelectedIndexChanged += cbEmplacement_SelectedIndexChanged;
            // 
            // cbVin
            // 
            cbVin.FormattingEnabled = true;
            cbVin.Location = new Point(20, 60);
            cbVin.Name = "cbVin";
            cbVin.Size = new Size(380, 23);
            cbVin.TabIndex = 8;
            cbVin.SelectedIndexChanged += cbVin_SelectedIndexChanged;
            // 
            // btnSortie
            // 
            btnSortie.ForeColor = Color.Black;
            btnSortie.Location = new Point(225, 255);
            btnSortie.Name = "btnSortie";
            btnSortie.Size = new Size(175, 38);
            btnSortie.TabIndex = 7;
            btnSortie.Text = "Sortir du stock";
            btnSortie.UseVisualStyleBackColor = true;
            btnSortie.Click += btnSortie_Click;
            // 
            // btnEntree
            // 
            btnEntree.ForeColor = Color.Black;
            btnEntree.Location = new Point(20, 255);
            btnEntree.Name = "btnEntree";
            btnEntree.Size = new Size(175, 38);
            btnEntree.TabIndex = 6;
            btnEntree.Text = "Enregistrer l'entrée";
            btnEntree.UseVisualStyleBackColor = true;
            btnEntree.Click += btnEntree_Click;
            // 
            // nudQuantite
            // 
            nudQuantite.Location = new Point(20, 205);
            nudQuantite.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantite.Name = "nudQuantite";
            nudQuantite.Size = new Size(380, 23);
            nudQuantite.TabIndex = 5;
            nudQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantite.ValueChanged += nudQuantite_ValueChanged;
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.BackColor = Color.Transparent;
            lblQuantite.Location = new Point(20, 180);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(53, 15);
            lblQuantite.TabIndex = 4;
            lblQuantite.Text = "Quantité";
            // 
            // lblEmplacement
            // 
            lblEmplacement.AutoSize = true;
            lblEmplacement.BackColor = Color.Transparent;
            lblEmplacement.ForeColor = Color.White;
            lblEmplacement.Location = new Point(20, 108);
            lblEmplacement.Name = "lblEmplacement";
            lblEmplacement.Size = new Size(80, 15);
            lblEmplacement.TabIndex = 2;
            lblEmplacement.Text = "Emplacement";
            // 
            // lblVin
            // 
            lblVin.AutoSize = true;
            lblVin.BackColor = Color.Transparent;
            lblVin.Location = new Point(20, 35);
            lblVin.Name = "lblVin";
            lblVin.Size = new Size(24, 15);
            lblVin.TabIndex = 0;
            lblVin.Text = "Vin";
            // 
            // lblAideSortie
            // 
            lblAideSortie.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAideSortie.AutoSize = true;
            lblAideSortie.BackColor = Color.Transparent;
            lblAideSortie.Location = new Point(720, 415);
            lblAideSortie.Name = "lblAideSortie";
            lblAideSortie.Size = new Size(300, 15);
            lblAideSortie.TabIndex = 3;
            lblAideSortie.Text = "Pour une sortie, sélectionne d'abord une ligne du stock.";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.Firebrick;
            label1.Location = new Point(20, 625);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 4;
            label1.Text = "label1";
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRetour.Location = new Point(882, 560);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(190, 35);
            btnRetour.TabIndex = 5;
            btnRetour.Text = "Retour aux emplacements";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitter.Location = new Point(882, 605);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(190, 35);
            btnQuitter.TabIndex = 6;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // GestionBouteillesView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fond_projet_vin;
            ClientSize = new Size(1084, 661);
            Controls.Add(btnQuitter);
            Controls.Add(btnRetour);
            Controls.Add(label1);
            Controls.Add(lblAideSortie);
            Controls.Add(gbStock);
            Controls.Add(dgvBouteille);
            Controls.Add(lblTitre);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 600);
            Name = "GestionBouteillesView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion de la cave - Bouteilles";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvBouteille).EndInit();
            gbStock.ResumeLayout(false);
            gbStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private DataGridView dgvBouteille;
        private GroupBox gbStock;
        private Label lblVin;
        private Label lblEmplacement;
        private Label lblQuantite;
        private Button btnEntree;
        private NumericUpDown nudQuantite;
        private Button btnSortie;
        private Label lblAideSortie;
        private Label label1;
        private Button btnRetour;
        private ComboBox cbEmplacement;
        private ComboBox cbVin;
        private Button btnQuitter;
    }
}
