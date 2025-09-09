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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Travel");
            comboBox1.Items.Add("Travel");
            comboBox1.Items.Add("Materials");
            comboBox1.Items.Add("Overtime");
            comboBox1.Items.Add("Other");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string claimType = comboBox1.SelectedItem.ToString();
            string description = textBox2.Text;
            MessageBox.Show($"Claim Submitted:\nType: {claimType}\nDescription: {description}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Homepage home = new Homepage();
            home.Show();
        }
    }
}
