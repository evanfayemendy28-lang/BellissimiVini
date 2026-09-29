using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BellissimiVini
{
    public partial class Model : Form
    {
        public Model()
        {
            InitializeComponent();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_stock_Click(object sender, EventArgs e)
        {
            ViewModel stockForm = new ViewModel();
            stockForm.Show();
            this.Hide();
        }
    }
}
