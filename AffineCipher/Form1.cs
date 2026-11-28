using System;
using System.Windows.Forms;

namespace AffineCipher
{
    public partial class Form1 : Form
    {
        private AffineCipher cipher = new AffineCipher();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            numA.Value = 7;
            numB.Value = 8;
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                cipher.GetInput(txtInput.Text, (int)numA.Value, (int)numB.Value);
                cipher.Encrypt();
                txtOutput.Text = cipher.ciphertext;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Encrypt error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                cipher.a = (int)numA.Value;
                cipher.b = (int)numB.Value;
                cipher.ciphertext = txtInput.Text;
                cipher.Decrypt();
                txtOutput.Text = cipher.deciphered;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Decrypt error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            txtInput.Focus();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOutput.Text))
            {
                try
                {
                    Clipboard.SetText(txtOutput.Text);
                }
                catch { }
            }
        }
    }
}
