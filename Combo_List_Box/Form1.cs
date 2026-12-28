using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Combo_List_Box
{
    public partial class ComboBox : Form
    {
        public ComboBox()
        {
            InitializeComponent();
        }

        private void HobbiComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string  selecteditems = HobbiComboBox.SelectedItem.ToString();
            showitem.Text = "Your selection:  "+ selecteditems;
            showitem.Visible = true;
        }

        private void ComboBox_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (additems.Text != "")
            {
                if (HobbiComboBox.Items.Contains(additems.Text))
                { 
                    MessageBox.Show("Item Already Exit !");
                }
                else
                {
                    HobbiComboBox.Items.Add(additems.Text);
                    additems.Clear();
                    additems.Focus();
                }
               
            }

            else
            {
                MessageBox.Show("Enter something to add");
            }
          

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            MessageBox.Show(" total item :"+ HobbiComboBox.Items.Count);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            HobbiComboBox.Items.Remove(HobbiComboBox.SelectedItem);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HobbiComboBox.Items.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            HobbiComboBox.Sorted = true;
        }
    }
}
