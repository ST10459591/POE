using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POE;

namespace POE
{
    public partial class Lecturer : Form
    {
        public Lecturer()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ContractDetails contract = new ContractDetails();
            contract.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Claim claim = new Claim  ();
            claim.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClaimTracking tracking = new ClaimTracking();
            tracking.Show();
        }
    }
}

