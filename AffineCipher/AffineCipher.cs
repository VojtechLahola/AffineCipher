using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AffineCipher
{
    public class AffineCipher
    {
        public const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private const string SpaceToken = "QXMEZERAXQ";
        private const int GroupLength = 5;

        private static readonly Dictionary<char, string> TokenMap = new Dictionary<char, string>()
        {
            [' '] = SpaceToken,
            ['0'] = "XZEROX",
            ['1'] = "XONEX",
            ['2'] = "XTWOX",
            ['3'] = "XTHREEX",
            ['4'] = "XFOURX",
            ['5'] = "XFIVEX",
            ['6'] = "XSIXX",
            ['7'] = "XSEVENX",
            ['8'] = "XEIGHTX",
            ['9'] = "XNINEX",
            ['.'] = "XPERIODX",
            [','] = "XCOMMAX",
            ['?'] = "XQUESTIONX",
            ['!'] = "XEXCLAMATIONX",
            [':'] = "XCOLONX",
            [';'] = "XSEMICOLONX",
            ['-'] = "XHYPHENX",
            ['('] = "XOPENPARENX",
            [')'] = "XCLOSEPARENX",
            ['\''] = "XAPOSTROPHEX",
            ['"'] = "XQUOTEX",
            ['_'] = "XUNDERSCOREX",
            ['+'] = "XPLUSX",
            ['='] = "XEQUALSX",
            ['/'] = "XSLASHX",
            ['\\'] = "XBACKSLASHX",
            ['*'] = "XASTERISKX",
            ['%'] = "XPERCENTX",
            ['&'] = "XAMPERSANDX",
            ['@'] = "XATX",
            ['#'] = "XHASHX",
            ['$'] = "XDOLLARX",
            ['['] = "XOPENBRACKETX",
            [']'] = "XCLOSEBRACKETX",
            ['{'] = "XOPENBRACEX",
            ['}'] = "XCLOSEBRACEX",
            ['<'] = "XLESSTHANX",
            ['>'] = "XGREATERTHANX",
            ['|'] = "XPIPEX",
            ['^'] = "XCARETX",
            ['~'] = "XTILDEX"
        };

        public const string ValidKeysA = "1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25";

        public string Encrypt(string plaintext, int a, int b)
        {



            ValidateKeys(a, b);


            string filtered = FilterText(plaintext);

            if (filtered.Replace(SpaceToken, "").Length == 0)
            {
                throw new ArgumentException("nothing to encrypted ");
            }

            string encrypted = "";
            int count = 0;

            for (int i = 0; i < filtered.Length; i++)
            {
                if (count == GroupLength)
                {

                    encrypted = encrypted + " ";
                    count = 0;
                }



                int x = Alphabet.IndexOf(filtered[i]);
                int y = Modulo(a * x + b, Alphabet.Length);
                encrypted = encrypted + Alphabet[y];
                count++;
            }


            return encrypted;
        }

        public string Decrypt(string ciphertext, int a, int b)
        {
            ValidateKeys(a, b);

            int inverse = ModInverse(a, Alphabet.Length);
            string decrypted = "";

            string upperText = ciphertext.ToUpper();

            for (int i = 0; i < upperText.Length; i++)
            {
                int y = Alphabet.IndexOf(upperText[i]);
                if (y >= 0)
                {
                    int x = Modulo(inverse * (y - b), Alphabet.Length);
                    decrypted = decrypted + Alphabet[x];

                }
            }

            if (decrypted.Length == 0)
            {
                throw new ArgumentException("text hasno letters ");
            }

            return RestoreTokens(decrypted);
        }

        public string FilterText(string text)
        {
            string normalized = text.Replace("\r\n", "\n");


            //fix potom

            normalized = normalized.Normalize(NormalizationForm.FormD);
            string filtered = "";

            foreach (char c in normalized)
            {

                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                char ch = char.ToUpper(c);
                if (char.IsWhiteSpace(c))
                {
                    ch = ' ';
                }



                if (TokenMap.ContainsKey(ch))
                {
                    filtered = filtered + TokenMap[ch];
                }
                else if (Alphabet.Contains(ch))
                {
                    filtered = filtered + ch;
                }
            }

            return filtered;
        }

        public string GetCipherAlphabet(int a, int b)
        {

            ValidateKeys(a, b);

            string cipherAlphabet = "";
            for (int x = 0; x < Alphabet.Length; x++)
            {
                int y = Modulo(a * x + b, Alphabet.Length);
                cipherAlphabet = cipherAlphabet + Alphabet[y];
            }

            return cipherAlphabet;
        }

        private string RestoreTokens(string text)
        {
            string restored = "";
            int i = 0;

            while (i < text.Length)
            {

                bool found = false;

                foreach (KeyValuePair<char, string> pair in TokenMap)
                {
                    int length = pair.Value.Length;
                    if (i + length <= text.Length && text.Substring(i, length) == pair.Value)
                    {
                        restored = restored + pair.Key;
                        i = i + length;
                        found = true;
                        break;
                    }
                }

                if (found == false)
                {
                    restored = restored + text[i];
                    i++;
                }
            }

            return restored;
        }

        private void ValidateKeys(int a, int b)
        {
            if (a < 0 || a >= Alphabet.Length || Gcd(a, Alphabet.Length) != 1)
            {
                throw new ArgumentException("a needs to be coprime with 26 example-" + ValidKeysA + ".");
            }

            if (b < 0 || b >= Alphabet.Length)
            {
                throw new ArgumentException(" b between 0 and 25 ");
            }
        }

        private int Gcd(int x, int y)
        {

            while (y != 0)
            {
                int temp = y;
                y = x % y;
                x = temp;
            }


            return Math.Abs(x);
        }

        private int ModInverse(int a, int m)
        {

            for (int x = 1; x < m; x++)
            {
                if (Modulo(a * x, m) == 1)
                {
                    return x;
                }
            }



            throw new ArgumentException("No modular inverse exists ");
        }



        private int Modulo(int value, int m)
        {

            return ((value % m) + m) % m;
        }
    }
}
