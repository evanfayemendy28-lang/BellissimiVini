using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BellissimiVini
{
    public partial class StockView : Form
    {
        public StockView()
        {
            InitializeComponent();
            btn_close.Click += (_, _) => Close();
        }

        private void stock_Load(object sender, EventArgs e)
        {

        }
    }
    
}
