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
    public partial class ContractDetails : Form
    {
        public ContractDetails()
        {
            InitializeComponent();

            label3.Text = "Contract #12845 - University of Cape Town";
            label4.Text = "01/01/2025 – 31/12/2025";
            label5.Text = "- Services Provided: Tutoring\n- Payment Terms: 50h/r\n- Position: Temporary";
        }

        private void ContractDetails_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Claim claim = new Claim();
            claim.Show();
        }
    }
    
}