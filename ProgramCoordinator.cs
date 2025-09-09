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
    public partial class ProgramCoordinator : Form
    {
        public ProgramCoordinator()
        {
            InitializeComponent();

            dataGridView1.Rows.Add("001", "Jane Smith", "Travel", "Pending");
            dataGridView1.Rows.Add("002", "John Doe", "Materials", "Pending");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Claim Approved ✅");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Claim Denied ❌");
        }
    }
}
