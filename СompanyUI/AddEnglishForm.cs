using Domain;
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
    public partial class AddEnglishForm : Form
    {
        public string Level { get; private set; }
        public string CertificateName { get; private set; }
        public DateTime? CertificateDate { get; private set; }

        public AddEnglishForm()
        {
            InitializeComponent();
            comboEnglishLevel.SelectedIndex = 0;
        }

        /// <summary>
        /// Обработчик изменения состояния чекбокса наличия сертификата
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void checkHasCertificate_CheckedChanged(object sender, EventArgs e)
        {
            groupCertificate.Enabled = checkHasCertificate.Checked;
        }

        private void lblCertName_Click(object sender, EventArgs e)
        {

        }

        private void comboEnglishLevel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtCertificateName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateCertificate_ValueChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обработчик нажатия кнопки OK
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnOK_Click(object sender, EventArgs e)
        {
            Level = comboEnglishLevel.SelectedItem.ToString();

            if (checkHasCertificate.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtCertificateName.Text))
                {
                    MessageBox.Show("Введите название сертификата");
                    return;
                }

                CertificateName = txtCertificateName.Text;
                CertificateDate = dateCertificate.Value;
            }
            else
            {
                CertificateName = null;
                CertificateDate = null;
            }

            DialogResult = DialogResult.OK;
            Close();

        }

        /// <summary>
        /// Обработчик нажатия кнопки Cancel
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void AddEnglishForm_Load(object sender, EventArgs e)
        {

        }
    }
}
