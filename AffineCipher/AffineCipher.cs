using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;

namespace AffineCipher
{
    public class AffineCipher
    {

        #region Variables
        public string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private string wtrep = "XOPOX";
        public string prompt = "";
        public string ciphertext = "";
        public string deciphered = "";
        public int a = 0, b = 0;
        #endregion

        //spli to 5
        public void SplitCipherText()
        {
            StringBuilder output = new StringBuilder();
            for (int i = 0; i < ciphertext.Length; i++)
            {
                output.Append(ciphertext[i]);
                if ((i + 1) % 5 == 0 && i != ciphertext.Length - 1)
                {
                    output.Append(" ");
                }
            }
            this.ciphertext = output.ToString();
        }

        public void DeleteSplitCipherText()
        {
            this.ciphertext = this.ciphertext.Replace(" ", "");
        }

        //validate user input
        public void ValidatePrompt()
        {
            if (string.IsNullOrWhiteSpace(this.prompt))
            {
                throw new ArgumentException("Prompt cannot be empty or whitespace.");
            }
            else if (!this.prompt.All(c => char.IsLetter(c) || c == ' '))
            {
                throw new ArgumentException("Prompt can only contain letters and spaces.");
            }
        }

        public void GetInput(string prompt, int a, int b)
        {
            this.prompt = prompt;
            this.a = a;
            this.b = b;
        }

        // check if a is prime
        public int GCD(int a, int m)
        {
            a = a % m;
            for (int x = 1; x < m; x++)
            {
                if ((a * x) % m == 1)
                {
                    return x;
                }
            }
            throw new ArgumentException("No modular inverse exists for the given values.");
        }
        public string WhiteSpaceToString(string input)
        {
            StringBuilder output = new StringBuilder();
            foreach (char c in input)
            {
                if (c == ' ')
                {
                    output.Append(this.wtrep);
                }
                else
                {
                    output.Append(c);
                }
            }
            return output.ToString();
        }

        public string StringToWhiteSpace(string input)
        {
            return input.Replace(this.wtrep, " ");
        }

        #region Cipher
        public void Encrypt()
        {
            StringBuilder ciphertext = new StringBuilder();
            ValidatePrompt();
            prompt = WhiteSpaceToString(this.prompt);
            foreach (char c in this.prompt.ToUpper())
            {
                if (alphabet.Contains(c))
                {
                    ciphertext.Append(alphabet[(this.a * alphabet.IndexOf(c) + this.b) % 26]);
                }
                else
                {
                    ciphertext.Append(c);
                }
            }
            this.ciphertext = ciphertext.ToString();
            SplitCipherText();
        }

        public void Decrypt()
        {
            StringBuilder plaintext = new StringBuilder();
            int a_inv = GCD(this.a, 26);
            foreach (char c in ciphertext.ToUpper())
            {
                if (alphabet.Contains(c))
                {
                    int y = alphabet.IndexOf(c);
                    int x = (a_inv * (y - this.b + 26)) % 26;
                    plaintext.Append(alphabet[x]);
                }
                else
                {
                    plaintext.Append(c);
                }
            }
            this.deciphered = StringToWhiteSpace(plaintext.ToString());
        }

        #endregion

    }
}
