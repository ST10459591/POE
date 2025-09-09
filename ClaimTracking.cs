using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POE
{
    public partial class ClaimTracking : Form
    {
        public ClaimTracking()
        {
            InitializeComponent();

            dataGridView1.Rows.Add("001", "01/02/2025", "Pending", "02/02/2025");
            dataGridView1.Rows.Add("002", "05/02/2025", "Approved", "06/02/2025");
            dataGridView1.Rows.Add("003", "07/02/2025", "Rejected", "08/02/2025");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Homepage home = new Homepage();
            home.Show();
        }
    }
    
}
