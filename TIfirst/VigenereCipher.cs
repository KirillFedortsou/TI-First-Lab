using System;
using System.Text;

namespace TIfirst
{
    public static class VigenereCipher
    {
        private const string RussianAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public static string Encrypt(string input, string key)
        {
            return ProcessText(input, key, true);
        }

        public static string Decrypt(string input, string key)
        {
            return ProcessText(input, key, false);
        }

        private static string ProcessText(string input, string key, bool encrypt)
        {
            StringBuilder result = new StringBuilder();
            input = input.ToUpper();
            string currentKey = key.ToUpper();

            int keyIndex = 0;
            int keyLength = key.Length;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                int charIndex = RussianAlphabet.IndexOf(c);

                if (charIndex >= 0)
                {
                    char keyChar = currentKey[keyIndex];
                    int keyCharIndex = RussianAlphabet.IndexOf(keyChar);

                    if (keyCharIndex >= 0)
                    {
                        int newIndex;
                        if (encrypt)
                            newIndex = (charIndex + keyCharIndex) % RussianAlphabet.Length;
                        else
                            newIndex = (charIndex - keyCharIndex + RussianAlphabet.Length) % RussianAlphabet.Length;

                        result.Append(RussianAlphabet[newIndex]);
                        keyIndex++;

                        if (keyIndex >= keyLength)
                        {
                            currentKey = UpdateKeyProgressive(currentKey);
                            keyIndex = 0;
                        }
                    }
                    else
                        result.Append(c);
                }
                else
                    result.Append(c);
            }

            return result.ToString();
        }

        private static string UpdateKeyProgressive(string key)
        {
            StringBuilder newKey = new StringBuilder();
            foreach (char c in key)
            {
                int index = RussianAlphabet.IndexOf(c);
                if (index >= 0)
                {
                    int newIndex = (index + 1) % RussianAlphabet.Length;
                    newKey.Append(RussianAlphabet[newIndex]);
                }
                else
                    newKey.Append(c);
            }
            return newKey.ToString();
        }
    }

}