using System;
using System.Globalization;
using System.Text;

namespace AffineCipher
{
    public class AffineCipher
    {
        public int a = 0, b = 0;
        public string prompt = "";
        public string ciphertext = "";

        public string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public string deciphered = "";

        public void GetInput(string prompt, int a, int b)
        {
            this.prompt = prompt;
            this.a = a;
            this.b = b;
        }

        private int FindGcd(int x, int y)
        {
            while (y != 0)
            {
                int temp = y;
                y = x % y;
                x = temp;

            }
            return Math.Abs(x);
        }

        public int GCD(int a, int m)
        {
            a = ((a % m) + m) % m;
            for (int x = 1; x < m; x++)
            {
                if ((a * x) % m == 1)
                {
                    return x;
                }
            }
            throw new ArgumentException("no modular inverse exists .");
        }

        private char RemoveDiacritics(char c)
        {

            string s = c.ToString().Normalize(NormalizationForm.FormD);
            for (int i = 0; i < s.Length; i++)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(s[i]) != UnicodeCategory.NonSpacingMark)
                {
                    return char.ToUpper(s[i]);
                }
            }

            return '\0';
        }

        #region Cipher
        public void Encrypt()
        {


            if (a < 0 || a >= 26)
            {
                throw new ArgumentException("value of a must be between 0 and 25");
            }
            if (FindGcd(a, 26) != 1 || FindGcd(a, 10) != 1)
            {
                throw new ArgumentException("value  must be relatively prime to both 26 and 10 (for example 1, 3, 7, 9, 11...)");
            }
            if (string.IsNullOrWhiteSpace(prompt))
            {
                throw new ArgumentException("text cannot be empty");
            }

            string cleanText = "";
            for (int i = 0; i < prompt.Length; i++)
            {
                if (char.IsWhiteSpace(prompt[i]))
                {
                    cleanText += "QXWOGXQ";
                }
                else
                {

                    char ch = RemoveDiacritics(prompt[i]);
                    if ((ch >= 'A' && ch <= 'Z'))
                    {
                        cleanText += ch;
                    }
                }
            }

            string encrypted = "";

            for (int i = 0; i < cleanText.Length; i++)
            {

                char ch = cleanText[i];
                if (ch >= 'A' && ch <= 'Z')
                {
                    int idx = alphabet.IndexOf(ch);
                    int newIdx = ((a * idx + b) % 26 + 26) % 26;
                    encrypted += alphabet[newIdx];

                }
                else if (ch >= '0' && ch <= '9')
                {

                    int num = ch - '0';
                    int newNum = ((a * num + b) % 10 + 10) % 10;
                    encrypted += newNum.ToString();
                }
            }

            string grouped = "";
            int count = 0;
            for (int i = 0; i < encrypted.Length; i++)
            {
                if (count == 5)
                {
                    grouped += " ";
                    count = 0;
                }
                grouped += encrypted[i];
                count++;
            }

            ciphertext = grouped;
        }

        public void Decrypt()
        {
            if (a < 0 || a >= 26)
            {
                throw new ArgumentException("value of a must be between 0 and 25.");
            }


            if (FindGcd(a, 26) != 1 || FindGcd(a, 10) != 1)
            {
                throw new ArgumentException("value  must be relatively prime to both 26 and 10 (for example 1, 3, 7, 9, 11...)");
            }



            if (string.IsNullOrWhiteSpace(ciphertext))
            {
                throw new ArgumentException("text cannot be empty");
            }

            string result = "";
            int inv26 = GCD(a, 26);
            int inv10 = GCD(a, 10);
            string upperCipher = ciphertext.ToUpper();

            for (int i = 0; i < upperCipher.Length; i++)
            {
                char c = upperCipher[i];
                if (char.IsWhiteSpace(c))
                {
                    continue;
                }

                char ch = RemoveDiacritics(c);
                if (ch >= 'A' && ch <= 'Z')
                {



                    int y = alphabet.IndexOf(ch);
                    int x = (inv26 * (y - b) % 26 + 26) % 26;
                    result += alphabet[x];
                }
                else if (ch >= '0' && ch <= '9')
                {
                    int y = ch - '0';
                    int x = (inv10 * (y - b) % 10 + 10) % 10;
                    result += x.ToString();

                }


            }

            deciphered = result.Replace("QXWOGXQ", " ");
        }
        #endregion
    }
}