namespace BellissimiVini
{
    partial class ViewModel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewModel));
            label1 = new Label();
            btn_close = new Button();
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            groupBox1.SuspendLayout();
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
            btn_close.Font = new Font("Segoe UI", 22F);
            btn_close.Location = new Point(12, 12);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(120, 53);
            btn_close.TabIndex = 1;
            btn_close.Text = "quitter";
            btn_close.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(31, 124);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Location = new Point(12, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1656, 719);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // panel1
            // 
            panel1.Location = new Point(31, 178);
            panel1.Name = "panel1";
            panel1.Size = new Size(777, 502);
            panel1.TabIndex = 3;
            // 
            // ViewModel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1680, 932);
            Controls.Add(groupBox1);
            Controls.Add(btn_close);
            Controls.Add(label1);
            Name = "ViewModel";
            Text = "ViewModel";
            Load += stock_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_close;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private Panel panel1;
    }
}