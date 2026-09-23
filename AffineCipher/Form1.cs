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
            // sensible defaults
            numA.Value = 1;
            numB.Value = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            int a = (int)numA.Value;
            int b = (int)numB.Value;
            cipher.GetInput(txtInput.Text ?? string.Empty, a, b);
            try
            {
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
            int a = (int)numA.Value;
            int b = (int)numB.Value;
            cipher.a = a;
            cipher.b = b;
            cipher.ciphertext = txtInput.Text ?? string.Empty;
            try
            {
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
