using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Week3_IT_Elective
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string studentName = txtName.Text.Trim();
            if (studentName.Length == 0)
            {
                MessageBox.Show(this, "Enter a student name before adding to the queue.", "Name required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                lblStatus.Text = "No student was added. Enter a name to continue.";
                return;
            }

            lstQueue.Items.Add(studentName);
            txtName.Clear();
            txtName.Focus();
            lblStatus.Text = studentName + " was added to the queue.";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex < 0)
            {
                lblStatus.Text = "Select a student in the queue before removing.";
                lstQueue.Focus();
                return;
            }

            string studentName = lstQueue.SelectedItem.ToString();
            DialogResult result = MessageBox.Show(this,
                "Remove " + studentName + " from the queue?",
                "Confirm removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Removal canceled. The queue is unchanged.";
                return;
            }

            lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
            lblStatus.Text = studentName + " was removed from the queue.";
        }
    }
}
