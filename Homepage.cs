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
    public partial class Homepage : Form
    {
        public Homepage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lecturer lecturer = new Lecturer();
            lecturer.Show();
        }

        private void btnManager_Click(object sender, EventArgs e)
        {
            ProgrammeManager manager = new ProgrammeManager();
            manager.Show();
        }

        private void btnCoordinator_Click(object sender, EventArgs e)
        {
            ProgramCoordinator coordinator = new ProgramCoordinator();
            coordinator.Show();
        }
    }
}


        


       