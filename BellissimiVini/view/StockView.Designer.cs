namespace BellissimiVini
{
    partial class StockView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StockView));
            label1 = new Label();
            btn_close = new Button();
            btn_back = new Button();
            groupBox1 = new GroupBox();
            tableauBouteilles = new DataGridView();
            messageStatut = new Label();
            bouton_recherche = new Button();
            bouton_effacer = new Button();
            comboBox_Trie = new ComboBox();
            textBox_recherche = new TextBox();
            comboBox_Type = new ComboBox();
            comboBox_ordre = new ComboBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tableauBouteilles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(1237, 51);
            label1.Name = "label1";
            label1.Size = new Size(164, 72);
            label1.TabIndex = 0;
            label1.Text = "stock";
            // 
            // btn_close
            // 
            btn_close.Font = new Font("Segoe UI", 16F);
            btn_close.Location = new Point(12, 12);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(120, 53);
            btn_close.TabIndex = 1;
            btn_close.Text = "Quitter";
            btn_close.UseVisualStyleBackColor = true;
            // 
            // btn_back
            // 
            btn_back.Font = new Font("Segoe UI", 16F);
            btn_back.Location = new Point(138, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(120, 53);
            btn_back.TabIndex = 2;
            btn_back.Text = "Retour";
            btn_back.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tableauBouteilles);
            groupBox1.Location = new Point(106, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(2337, 1040);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bouteilles";
            // 
            // tableauBouteilles
            // 
            tableauBouteilles.AllowUserToAddRows = false;
            tableauBouteilles.AllowUserToDeleteRows = false;
            tableauBouteilles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableauBouteilles.Dock = DockStyle.Fill;
            tableauBouteilles.Location = new Point(3, 19);
            tableauBouteilles.MultiSelect = false;
            tableauBouteilles.Name = "tableauBouteilles";
            tableauBouteilles.ReadOnly = true;
            tableauBouteilles.RowHeadersVisible = false;
            tableauBouteilles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableauBouteilles.Size = new Size(2331, 1018);
            tableauBouteilles.TabIndex = 0;
            // 
            // messageStatut
            // 
            messageStatut.AutoSize = true;
            messageStatut.ForeColor = Color.Firebrick;
            messageStatut.Location = new Point(12, 145);
            messageStatut.Name = "messageStatut";
            messageStatut.Size = new Size(0, 15);
            messageStatut.TabIndex = 9;
            // 
            // bouton_recherche
            // 
            bouton_recherche.Location = new Point(897, 163);
            bouton_recherche.Name = "bouton_recherche";
            bouton_recherche.Size = new Size(75, 23);
            bouton_recherche.TabIndex = 4;
            bouton_recherche.Text = "Chercher";
            bouton_recherche.UseVisualStyleBackColor = true;
            bouton_recherche.Click += bouton_recherche_Click;
            // 
            // bouton_effacer
            // 
            bouton_effacer.Location = new Point(983, 163);
            bouton_effacer.Name = "bouton_effacer";
            bouton_effacer.Size = new Size(75, 23);
            bouton_effacer.TabIndex = 8;
            bouton_effacer.Text = "Effacer";
            bouton_effacer.UseVisualStyleBackColor = true;
            bouton_effacer.Click += bouton_effacer_Click;
            // 
            // comboBox_Trie
            // 
            comboBox_Trie.FormattingEnabled = true;
            comboBox_Trie.Location = new Point(545, 164);
            comboBox_Trie.Name = "comboBox_Trie";
            comboBox_Trie.Size = new Size(193, 23);
            comboBox_Trie.TabIndex = 5;
            comboBox_Trie.SelectedIndexChanged += comboBox_Trie_SelectedIndexChanged;
            // 
            // textBox_recherche
            // 
            textBox_recherche.Location = new Point(109, 164);
            textBox_recherche.Name = "textBox_recherche";
            textBox_recherche.Size = new Size(201, 23);
            textBox_recherche.TabIndex = 6;
//            textBox_recherche.TextChanged += this.textBox_recherche_TextChanged;
            // 
            // comboBox_Type
            // 
            comboBox_Type.FormattingEnabled = true;
            comboBox_Type.Location = new Point(331, 164);
            comboBox_Type.Name = "comboBox_Type";
            comboBox_Type.Size = new Size(193, 23);
            comboBox_Type.TabIndex = 7;
     //       comboBox_Type.SelectedIndexChanged += this.comboBox_Type_SelectedIndexChanged;
            // 
            // comboBox_ordre
            // 
            comboBox_ordre.FormattingEnabled = true;
            comboBox_ordre.Items.AddRange(new object[] { "Croissant", "Décroissant" });
            comboBox_ordre.Location = new Point(753, 163);
            comboBox_ordre.Name = "comboBox_ordre";
            comboBox_ordre.Size = new Size(123, 23);
            comboBox_ordre.TabIndex = 10;
            comboBox_ordre.SelectedIndexChanged += comboBox_ordre_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlLight;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(12, 124);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(2540, 1156);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(109, 136);
            label2.Name = "label2";
            label2.Size = new Size(89, 21);
            label2.TabIndex = 12;
            label2.Text = "Recherche";
        //    label2.Click += this.label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(331, 136);
            label3.Name = "label3";
            label3.Size = new Size(163, 21);
            label3.TabIndex = 13;
            label3.Text = "Categorie recherche";
      //      label3.Click += this.label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(545, 136);
            label4.Name = "label4";
            label4.Size = new Size(73, 21);
            label4.TabIndex = 14;
            label4.Text = "Trier par";
    //        label4.Click += this.label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(753, 136);
            label5.Name = "label5";
            label5.Size = new Size(122, 21);
            label5.TabIndex = 15;
            label5.Text = "Trier par ordre ";
            label5.Click += label5_Click;
            // 
            // StockView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(2564, 1421);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBox_ordre);
            Controls.Add(comboBox_Type);
            Controls.Add(textBox_recherche);
            Controls.Add(comboBox_Trie);
            Controls.Add(bouton_recherche);
            Controls.Add(groupBox1);
            Controls.Add(messageStatut);
            Controls.Add(bouton_effacer);
            Controls.Add(btn_back);
            Controls.Add(btn_close);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "StockView";
            Text = "Stock";
            Load += stock_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tableauBouteilles).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_close;
        private Button btn_back;
        private GroupBox groupBox1;
        private DataGridView tableauBouteilles;
        private Label messageStatut;
        private Button bouton_recherche;
        private Button bouton_effacer;
        private ComboBox comboBox_Trie;
        private TextBox textBox_recherche;
        private ComboBox comboBox_Type;
        private ComboBox comboBox_ordre;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
