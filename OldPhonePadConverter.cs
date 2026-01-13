using System.Collections.Generic;
using System.Text;

namespace OldPhonePad
{
    public static class OldPhonePadConverter
    {
        public static string OldPhonePad(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var keypad = new Dictionary<char, string>
            {
                { '2', "ABC" },
                { '3', "DEF" },
                { '4', "GHI" },
                { '5', "JKL" },
                { '6', "MNO" },
                { '7', "PQRS" },
                { '8', "TUV" },
                { '9', "WXYZ" }
            };

            var output = new StringBuilder();
            char lastDigit = '\0';
            int pressCount = 0;

            void FinalizePending()
            {
                if (lastDigit == '\0' || pressCount == 0)
                    return;

                var letters = keypad[lastDigit];
                int index = (pressCount - 1) % letters.Length;
                output.Append(letters[index]);

                lastDigit = '\0';
                pressCount = 0;
            }

            foreach (char c in input)
            {
                if (c == '#')
                {
                    FinalizePending();
                    break;
                }

                if (c == '*')
                {
                    FinalizePending();
                    if (output.Length > 0)
                        output.Length--;
                    continue;
                }

                if (c == ' ')
                {
                    FinalizePending();
                    continue;
                }

                if (keypad.ContainsKey(c))
                {
                    if (c == lastDigit)
                    {
                        pressCount++;
                    }
                    else
                    {
                        FinalizePending();
                        lastDigit = c;
                        pressCount = 1;
                    }
                }
            }

            return output.ToString();
        }
    }
}
