using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagerProject
{
    public partial class Form1 : Form
    {
        ListViewItem row;
        int imageIndex = 0;
        public Form1()
        {
            InitializeComponent();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string Gender = "";
         

            if (rbMale.Checked)
            {
                Gender = "Boy";
                imageIndex = 0;
              
            }
            else if(rbFemale.Checked)
            {
                Gender = "Girl";
                imageIndex = 1;
            }
                

            row = new ListViewItem(new[] { txtID.Text, txtName.Text, txtAge.Text,
                Gender, comboClass.SelectedItem.ToString() });
            row.ImageIndex = imageIndex;
            listStudint.Items.Add(row);

            Reset();


        }

        void Search()
        {
            bool found = false;
            foreach(ListViewItem item in listStudint.Items)
            {
                if (item.SubItems[1].Text == txtName.Text)
                {
                    MessageBox.Show("Student Found");
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                MessageBox.Show("Student Not Found");
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {

            // Check if any row is selected
            if (listStudint.SelectedItems.Count > 0)
            {
                // Remove the first selected row
                listStudint.Items.Remove(listStudint.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            //for (int i = listStudint.Items.Count - 1; i >= 0; i--)
            //{
            //    listStudint.Items.RemoveAt(i);
            //}

            listStudint.Items.Clear();
        }

        void Reset()
        {
            txtName.Clear();
            txtAge.Clear();
            txtID.Clear();
            comboClass.SelectedIndex = -1;
            rbMale.Checked = false;
            rbFemale.Checked = false;
            txtSearch.Clear();
        }

        private void SearchBotton_Click(object sender, EventArgs e)
        {
            Search();
        }


        void Edit()
        {

            if (listStudint.SelectedItems.Count > 0)
            {
                if (!string.IsNullOrEmpty(txtID.Text))
                {
                    listStudint.SelectedItems[0].SubItems[0].Text = txtID.Text;
                }

                if (!string.IsNullOrEmpty(txtName.Text))
                {
                    listStudint.SelectedItems[0].SubItems[1].Text = txtName.Text;
                }

                if (!string.IsNullOrEmpty(txtAge.Text))
                {
                    listStudint.SelectedItems[0].SubItems[2].Text = txtAge.Text;
                }

                string Gender = "";
               

                if (rbMale.Checked)
                {
                    Gender = "Boy";
                   row.ImageIndex = 0;

                }
                else if (rbFemale.Checked)
                {
                    Gender = "Girl";
                    row.ImageIndex = 1;
                }
                else if (rbFemale.Checked == false && rbMale.Checked ==false)
                {
                    return;
                }
                    listStudint.SelectedItems[0].SubItems[3].Text = Gender;

                if ( comboClass.SelectedItem != null)
                {
                    listStudint.SelectedItems[0].SubItems[4].Text = comboClass.SelectedItem.ToString();
                }
               
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Edit();
        }

        private void txtID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                e.Cancel = true;
                txtID.Focus();
                errorProvider1.SetError(txtID, "ID Should have a value!");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtID, "");
            }
        }
    }
}
