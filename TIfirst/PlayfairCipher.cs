using System.Collections.Generic;
using System.Text;

using System;
using System.Collections.Generic;
using System.Text;

namespace TIfirst
{
    public static class PlayfairCipher
    {
        private const string Alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";

        public static string Encrypt(string input, string key)
        {
            string preparedText = PrepareText(input);
            char[,] matrix = GenerateMatrix(key);
            return ProcessText(preparedText, matrix, true);
        }

        public static string Decrypt(string input, string key)
        {
            string preparedText = PrepareTextForDecrypt(input);
            char[,] matrix = GenerateMatrix(key);
            return ProcessText(preparedText, matrix, false);
        }

        private static string PrepareText(string text)
        {
            text = text.ToUpper().Replace("J", "I");
            StringBuilder sb_temp = new StringBuilder();
            foreach (char c in text)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    sb_temp.Append(c);
                }
            }
            string cleanText = sb_temp.ToString();

            StringBuilder prepared = new StringBuilder();
            for (int i = 0; i < cleanText.Length; i += 2)
            {
                if (i + 1 >= cleanText.Length)
                {
                    prepared.Append(cleanText[i]);
                    prepared.Append('X');
                    break;
                }

                if (cleanText[i] == cleanText[i + 1])
                {
                    prepared.Append(cleanText[i]);
                    prepared.Append('X');
                    i--;
                }
                else
                {
                    prepared.Append(cleanText[i]);
                    prepared.Append(cleanText[i + 1]);
                }
            }

            return prepared.ToString();
        }

        private static string PrepareTextForDecrypt(string text)
        {
            StringBuilder result = new StringBuilder();
            text = text.ToUpper();

            foreach (char c in text)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    char ch = c == 'J' ? 'I' : c;
                    result.Append(ch);
                }
            }

            return result.ToString();
        }

        private static char[,] GenerateMatrix(string key)
        {
            char[,] matrix = new char[5, 5];
            List<char> usedChars = new List<char>();
            key = key.ToUpper();

            foreach (char c in key)
            {
                char ch = c == 'J' ? 'I' : c;
                if (ch >= 'A' && ch <= 'Z' && !usedChars.Contains(ch))
                {
                    usedChars.Add(ch);
                }
            }

            foreach (char c in Alphabet)
            {
                if (!usedChars.Contains(c))
                {
                    usedChars.Add(c);
                }
            }

            int index = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = usedChars[index++];
                }
            }

            return matrix;
        }

        private static string ProcessText(string text, char[,] matrix, bool encrypt)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < text.Length; i += 2)
            {
                char a = text[i];
                char b = text[i + 1];

                int row1 = -1, col1 = -1, row2 = -1, col2 = -1;

                for (int r = 0; r < 5; r++)
                {
                    for (int c = 0; c < 5; c++)
                    {
                        if (matrix[r, c] == a)
                        {
                            row1 = r;
                            col1 = c;
                        }
                        if (matrix[r, c] == b)
                        {
                            row2 = r;
                            col2 = c;
                        }
                    }
                }

                if (row1 == row2)
                {
                    int shift = encrypt ? 1 : 4;
                    result.Append(matrix[row1, (col1 + shift) % 5]);
                    result.Append(matrix[row2, (col2 + shift) % 5]);
                }
                else if (col1 == col2)
                {
                    int shift = encrypt ? 1 : 4;
                    result.Append(matrix[(row1 + shift) % 5, col1]);
                    result.Append(matrix[(row2 + shift) % 5, col2]);
                }
                else
                {
                    result.Append(matrix[row1, col2]);
                    result.Append(matrix[row2, col1]);
                }
            }

            return result.ToString();
        }
    }
}