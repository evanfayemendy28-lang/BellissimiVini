namespace BellissimiVini
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_login = new Button();
            tbx_username = new TextBox();
            tbx_password = new TextBox();
            pictureBox1 = new PictureBox();
            btn_close = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_login
            // 
            btn_login.Font = new Font("Segoe UI", 22F);
            btn_login.Location = new Point(714, 534);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(258, 57);
            btn_login.TabIndex = 0;
            btn_login.Text = "se connecter";
            btn_login.UseVisualStyleBackColor = true;
//            btn_login.Click += btn_login_Click;
            // 
            // tbx_username
            // 
            tbx_username.Font = new Font("Segoe UI", 22F);
            tbx_username.Location = new Point(686, 358);
            tbx_username.Name = "tbx_username";
            tbx_username.PlaceholderText = "Utilisateur";
            tbx_username.Size = new Size(309, 47);
            tbx_username.TabIndex = 1;
//           tbx_username.TextChanged += tbx_username_TextChanged;
            // 
            // tbx_password
            // 
            tbx_password.Font = new Font("Segoe UI", 22F);
            tbx_password.Location = new Point(686, 464);
            tbx_password.Name = "tbx_password";
            tbx_password.PlaceholderText = "Mot de passe";
            tbx_password.Size = new Size(309, 47);
            tbx_password.TabIndex = 2;
    //        tbx_password.TextChanged += tbx_password_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlLight;
            pictureBox1.Location = new Point(631, 294);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(421, 311);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // btn_close
            // 
            btn_close.Location = new Point(12, 12);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(74, 27);
            btn_close.TabIndex = 4;
            btn_close.Text = "Quitter";
            btn_close.UseVisualStyleBackColor = true;
          //  btn_close.Click += btn_close_Click;
            // 
            // button1
            // 
            button1.Location = new Point(586, 117);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
          //  button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1684, 910);
            Controls.Add(button1);
            Controls.Add(btn_close);
            Controls.Add(tbx_password);
            Controls.Add(tbx_username);
            Controls.Add(btn_login);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_login;
        private TextBox tbx_username;
        private TextBox tbx_password;
        private PictureBox pictureBox1;
        private Button btn_close;
        private Button button1;
    }
}
