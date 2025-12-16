using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompanyUI
{
    public partial class AddDegreeForm : Form
    {
        public string Field { get; private set; }
        public string Topic { get; private set; }
        public int Year { get; private set; }
        public AddDegreeForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void numYear_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtField_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtField.Text))
            {
                MessageBox.Show("Введите область наук");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTopic.Text))
            {
                MessageBox.Show("Введите тему диссертации");
                return;
            }

            Field = txtField.Text;
            Topic = txtTopic.Text;
            Year = (int)numYear.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void AddDegreeForm_Load(object sender, EventArgs e)
        {

        }
    }
}
