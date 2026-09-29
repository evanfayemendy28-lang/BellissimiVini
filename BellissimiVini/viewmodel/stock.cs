using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BellissimiVini
{
    public partial class ViewModel : Form
    {
        public ViewModel()
        {
            InitializeComponent();
        }

        private void stock_Load(object sender, EventArgs e)
        {

        }
        private void btn_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    
}
