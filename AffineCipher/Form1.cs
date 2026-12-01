using System;
using System.Windows.Forms;

namespace AffineCipher
{
    public partial class Form1 : Form
    {
        private readonly AffineCipher cipher = new AffineCipher();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            numA.Value = 7;
            numB.Value = 8;
            txtAlphabet.Text = AffineCipher.Alphabet;
            ShowCipherAlphabet();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            ClearResults();

            try
            {
                string encrypted = cipher.Encrypt(txtPlainInput.Text, (int)numA.Value, (int)numB.Value);

                txtFiltered.Text = cipher.FilterText(txtPlainInput.Text);
                lblOutput.Text = "Result - encrypted text";
                txtOutput.Text = encrypted;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Encrypt error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            ClearResults();

            try
            {
                string decrypted = cipher.Decrypt(txtCipherInput.Text, (int)numA.Value, (int)numB.Value);

                lblOutput.Text = "Result - decrypted text";
                txtOutput.Text = decrypted;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Decrypt error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlainInput.Clear();
            txtCipherInput.Clear();
            ClearResults();
            txtPlainInput.Focus();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOutput.Text))
            {
                try
                {
                    Clipboard.SetText(txtOutput.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Copy error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Key_ValueChanged(object sender, EventArgs e)
        {
            ClearResults();
            ShowCipherAlphabet();
        }

        private void ShowCipherAlphabet()
        {
            try
            {
                txtCipherAlphabet.Text = cipher.GetCipherAlphabet((int)numA.Value, (int)numB.Value);
            }
            catch (ArgumentException)
            {
                txtCipherAlphabet.Text = "Invalid key a (allowed: " + AffineCipher.ValidKeysA + ")";
            }
        }

        private void ClearResults()
        {
            lblOutput.Text = "Result";
            txtOutput.Clear();
            txtFiltered.Clear();
        }
    }
}
