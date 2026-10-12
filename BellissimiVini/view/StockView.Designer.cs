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
            button1 = new Button();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            comboBox2 = new ComboBox();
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
            groupBox1.Text = "groupBox1";
            // 
            // button1
            // 
            button1.Location = new Point(661, 172);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(448, 173);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(193, 23);
            comboBox1.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 173);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(201, 23);
            textBox1.TabIndex = 6;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(234, 173);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(193, 23);
            comboBox2.TabIndex = 7;
            // 
            // StockView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1680, 932);
            Controls.Add(comboBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(btn_back);
            Controls.Add(btn_close);
            Controls.Add(label1);
            Name = "StockView";
            Text = "Stock";
            Load += stock_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_close;
        private Button btn_back;
        private GroupBox groupBox1;
        private Button button1;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private ComboBox comboBox2;
    }
}
