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
            colonneIdentifiant = new DataGridViewTextBoxColumn();
            colonneCodeBarres = new DataGridViewTextBoxColumn();
            colonneDateEntree = new DataGridViewTextBoxColumn();
            colonneNom = new DataGridViewTextBoxColumn();
            colonneDescription = new DataGridViewTextBoxColumn();
            colonnePrix = new DataGridViewTextBoxColumn();
            colonneRegion = new DataGridViewTextBoxColumn();
            colonneTypes = new DataGridViewTextBoxColumn();
            messageStatut = new Label();
            bouton_recherche = new Button();
            bouton_effacer = new Button();
            comboBox_Trie = new ComboBox();
            textBox_recherche = new TextBox();
            comboBox_Type = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)tableauBouteilles).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(732, 60);
            label1.Name = "label1";
            label1.Size = new Size(88, 41);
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
            groupBox1.Location = new Point(12, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1656, 719);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bouteilles";
            groupBox1.Controls.Add(tableauBouteilles);
            //
            // tableauBouteilles
            //
            tableauBouteilles.AllowUserToAddRows = false;
            tableauBouteilles.AllowUserToDeleteRows = false;
            tableauBouteilles.AutoGenerateColumns = false;
            tableauBouteilles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableauBouteilles.Columns.AddRange(new DataGridViewColumn[]
            {
                colonneIdentifiant,
                colonneCodeBarres,
                colonneDateEntree,
                colonneNom,
                colonneDescription,
                colonnePrix,
                colonneRegion,
                colonneTypes
            });
            tableauBouteilles.Dock = DockStyle.Fill;
            tableauBouteilles.ReadOnly = true;
            tableauBouteilles.RowHeadersVisible = false;
            tableauBouteilles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableauBouteilles.MultiSelect = false;
            tableauBouteilles.Name = "tableauBouteilles";
            tableauBouteilles.TabIndex = 0;
            //
            // colonnes du tableau
            //
            colonneIdentifiant.DataPropertyName = "Id_Bouteille";
            colonneIdentifiant.HeaderText = "Identifiant";
            colonneIdentifiant.FillWeight = 12;
            colonneIdentifiant.Name = "colonneIdentifiant";

            colonneCodeBarres.DataPropertyName = "CodeBarre";
            colonneCodeBarres.HeaderText = "Code-barres";
            colonneCodeBarres.FillWeight = 20;
            colonneCodeBarres.Name = "colonneCodeBarres";

            colonneDateEntree.DataPropertyName = "DateEntree";
            colonneDateEntree.HeaderText = "Date d’entrée";
            colonneDateEntree.DefaultCellStyle.Format = "dd/MM/yyyy";
            colonneDateEntree.FillWeight = 18;
            colonneDateEntree.Name = "colonneDateEntree";

            colonneNom.DataPropertyName = "Nom";
            colonneNom.HeaderText = "Nom";
            colonneNom.FillWeight = 22;
            colonneNom.Name = "colonneNom";

            colonneDescription.DataPropertyName = "Description";
            colonneDescription.HeaderText = "Description";
            colonneDescription.FillWeight = 38;
            colonneDescription.Name = "colonneDescription";

            colonnePrix.DataPropertyName = "Prix";
            colonnePrix.HeaderText = "Prix";
            colonnePrix.DefaultCellStyle.Format = "C2";
            colonnePrix.FillWeight = 14;
            colonnePrix.Name = "colonnePrix";

            colonneRegion.DataPropertyName = "Region";
            colonneRegion.HeaderText = "Région";
            colonneRegion.FillWeight = 18;
            colonneRegion.Name = "colonneRegion";

            colonneTypes.DataPropertyName = "Types";
            colonneTypes.HeaderText = "Type(s)";
            colonneTypes.FillWeight = 20;
            colonneTypes.Name = "colonneTypes";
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
            bouton_recherche.Location = new Point(661, 172);
            bouton_recherche.Name = "bouton_recherche";
            bouton_recherche.Size = new Size(75, 23);
            bouton_recherche.TabIndex = 4;
            bouton_recherche.Text = "recherche";
            bouton_recherche.UseVisualStyleBackColor = true;
            bouton_recherche.Click += bouton_recherche_Click;
            // 
            // bouton_effacer
            // 
            bouton_effacer.Location = new Point(747, 172);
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
            comboBox_Trie.Location = new Point(448, 173);
            comboBox_Trie.Name = "comboBox_Trie";
            comboBox_Trie.Size = new Size(193, 23);
            comboBox_Trie.TabIndex = 5;
            // 
            // textBox_recherche
            // 
            textBox_recherche.Location = new Point(12, 173);
            textBox_recherche.Name = "textBox_recherche";
            textBox_recherche.Size = new Size(201, 23);
            textBox_recherche.TabIndex = 6;
            textBox_recherche.TextChanged += textBox_recherche_TextChanged;
            // 
            // comboBox_Type
            // 
            comboBox_Type.FormattingEnabled = true;
            comboBox_Type.Location = new Point(234, 173);
            comboBox_Type.Name = "comboBox_Type";
            comboBox_Type.Size = new Size(193, 23);
            comboBox_Type.TabIndex = 7;
            comboBox_Type.SelectedIndexChanged += comboBox_Type_SelectedIndexChanged;
            // 
            // StockView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1680, 932);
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
            Name = "StockView";
            Text = "Stock";
            Load += stock_Load;
            ((System.ComponentModel.ISupportInitialize)tableauBouteilles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_close;
        private Button btn_back;
        private GroupBox groupBox1;
        private DataGridView tableauBouteilles;
        private DataGridViewTextBoxColumn colonneIdentifiant;
        private DataGridViewTextBoxColumn colonneCodeBarres;
        private DataGridViewTextBoxColumn colonneDateEntree;
        private DataGridViewTextBoxColumn colonneNom;
        private DataGridViewTextBoxColumn colonneDescription;
        private DataGridViewTextBoxColumn colonnePrix;
        private DataGridViewTextBoxColumn colonneRegion;
        private DataGridViewTextBoxColumn colonneTypes;
        private Label messageStatut;
        private Button bouton_recherche;
        private Button bouton_effacer;
        private ComboBox comboBox_Trie;
        private TextBox textBox_recherche;
        private ComboBox comboBox_Type;
    }
}
