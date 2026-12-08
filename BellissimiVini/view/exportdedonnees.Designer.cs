namespace BellissimiVini.view
{
    partial class Exportdedonnees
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Exportdedonnees));
            btn_export = new Button();
            pictureBox1 = new PictureBox();
            btn_import = new Button();
            btn_quitter = new Button();
            btn_retour = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_export
            // 
            btn_export.Font = new Font("Segoe UI", 22F);
            btn_export.Location = new Point(1111, 744);
            btn_export.Name = "btn_export";
            btn_export.Size = new Size(299, 62);
            btn_export.TabIndex = 4;
            btn_export.Text = "Export fichier csv";
            btn_export.UseVisualStyleBackColor = true;
            btn_export.Click += btn_export_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlLight;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(905, 471);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(728, 429);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btn_import
            // 
            btn_import.Font = new Font("Segoe UI", 22F);
            btn_import.Location = new Point(1111, 553);
            btn_import.Name = "btn_import";
            btn_import.Size = new Size(299, 100);
            btn_import.TabIndex = 6;
            btn_import.Text = "Import fichier au format csv";
            btn_import.UseVisualStyleBackColor = true;
            btn_import.Click += btn_import_Click;
            // 
            // btn_quitter
            // 
            btn_quitter.Font = new Font("Segoe UI", 22F);
            btn_quitter.Location = new Point(12, 12);
            btn_quitter.Name = "btn_quitter";
            btn_quitter.Size = new Size(141, 50);
            btn_quitter.TabIndex = 8;
            btn_quitter.Text = "Quitter";
            btn_quitter.UseVisualStyleBackColor = true;
            btn_quitter.Click += btn_quitter_Click;
            // 
            // btn_retour
            // 
            btn_retour.Font = new Font("Segoe UI", 22F);
            btn_retour.Location = new Point(195, 12);
            btn_retour.Name = "btn_retour";
            btn_retour.Size = new Size(121, 50);
            btn_retour.TabIndex = 9;
            btn_retour.Text = "Retour";
            btn_retour.UseVisualStyleBackColor = true;
            btn_retour.Click += btn_retour_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Exportdedonnees
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(2564, 1421);
            Controls.Add(btn_retour);
            Controls.Add(btn_quitter);
            Controls.Add(btn_import);
            Controls.Add(btn_export);
            Controls.Add(pictureBox1);
            Name = "Exportdedonnees";
            Text = "Exportdedonnees";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_export;
        private PictureBox pictureBox1;
        private Button btn_import;
        private Button btn_quitter;
        private Button btn_retour;
        private OpenFileDialog openFileDialog1;
    }
}
