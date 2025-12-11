using System;
using System.Windows.Forms;

namespace labeltextbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnStaffManagement.Click += btnStaffManagement_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void btnStaffManagement_Click(object sender, EventArgs e)
        {
            frmstaff staffForm = new frmstaff();
            staffForm.Show();       
        }
    }
}
