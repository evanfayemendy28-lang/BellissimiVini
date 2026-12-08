namespace BellissimiVini
{
    partial class MainMenuView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuView));
            pictureBox1 = new PictureBox();
            btn_statistic = new Button();
            btn_gestion = new Button();
            btn_export = new Button();
            btn_stock = new Button();
            btn_close = new Button();
            btn_deconnexion = new Button();
            btn_gestion_comptes = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlLight;
            pictureBox1.ErrorImage = null;
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(943, -9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(682, 1445);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btn_statistic
            // 
            btn_statistic.Font = new Font("Segoe UI", 22F);
            btn_statistic.Location = new Point(1004, 201);
            btn_statistic.Name = "btn_statistic";
            btn_statistic.Size = new Size(567, 89);
            btn_statistic.TabIndex = 1;
            btn_statistic.Text = "Statistique";
            btn_statistic.UseVisualStyleBackColor = true;
            btn_statistic.Click += btn_statistic_Click;
            // 
            // btn_gestion
            // 
            btn_gestion.Font = new Font("Segoe UI", 22F);
            btn_gestion.Location = new Point(1004, 423);
            btn_gestion.Name = "btn_gestion";
            btn_gestion.Size = new Size(567, 89);
            btn_gestion.TabIndex = 2;
            btn_gestion.Text = "Gestion de la cave";
            btn_gestion.UseVisualStyleBackColor = true;
            // 
            // btn_export
            // 
            btn_export.Font = new Font("Segoe UI", 22F);
            btn_export.Location = new Point(1004, 671);
            btn_export.Name = "btn_export";
            btn_export.Size = new Size(567, 89);
            btn_export.TabIndex = 3;
            btn_export.Text = "Export des données";
            btn_export.UseVisualStyleBackColor = true;
            btn_export.Click += btn_export_Click;
            // 
            // btn_stock
            // 
            btn_stock.Font = new Font("Segoe UI", 22F);
            btn_stock.Location = new Point(1004, 907);
            btn_stock.Name = "btn_stock";
            btn_stock.Size = new Size(567, 89);
            btn_stock.TabIndex = 4;
            btn_stock.Text = "Stock";
            btn_stock.UseVisualStyleBackColor = true;
            btn_stock.Click += btn_stock_Click;
            // 
            // btn_close
            // 
            btn_close.Font = new Font("Segoe UI", 22F);
            btn_close.Location = new Point(25, 14);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(142, 52);
            btn_close.TabIndex = 5;
            btn_close.Text = "Quitter";
            btn_close.UseVisualStyleBackColor = true;
            btn_close.Click += btn_close_Click_1;
            // 
            // btn_deconnexion
            // 
            btn_deconnexion.Font = new Font("Segoe UI", 22F);
            btn_deconnexion.Location = new Point(2351, 12);
            btn_deconnexion.Name = "btn_deconnexion";
            btn_deconnexion.Size = new Size(201, 52);
            btn_deconnexion.TabIndex = 6;
            btn_deconnexion.Text = "Déconnexion";
            btn_deconnexion.UseVisualStyleBackColor = true;
            btn_deconnexion.Click += btn_deconnexion_Click;
            // 
            // btn_gestion_comptes
            // 
            btn_gestion_comptes.Font = new Font("Segoe UI", 22F);
            btn_gestion_comptes.Location = new Point(1004, 1152);
            btn_gestion_comptes.Name = "btn_gestion_comptes";
            btn_gestion_comptes.Size = new Size(567, 89);
            btn_gestion_comptes.TabIndex = 7;
            btn_gestion_comptes.Text = "Gestion des comptes";
            btn_gestion_comptes.UseVisualStyleBackColor = true;
            btn_gestion_comptes.Click += btn_gestion_comptes_Click;
            // 
            // MainMenuView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(2564, 1421);
            Controls.Add(btn_gestion_comptes);
            Controls.Add(btn_deconnexion);
            Controls.Add(btn_close);
            Controls.Add(btn_stock);
            Controls.Add(btn_export);
            Controls.Add(btn_gestion);
            Controls.Add(btn_statistic);
            Controls.Add(pictureBox1);
            Name = "MainMenuView";
            Text = "Menu principal";
            Load += MainMenuView_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btn_statistic;
        private Button btn_gestion;
        private Button btn_export;
        private Button btn_stock;
        private Button btn_close;
        private Button btn_deconnexion;
        private Button btn_gestion_comptes;
    }
}
