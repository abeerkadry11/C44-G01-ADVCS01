using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal static class GetCharacter
    {
        public static char GetChar(string text)
        {
            if (text == null) throw new ArgumentNullException("text");
            Dictionary<char , int> counts = new Dictionary<char , int>();

            for (int i = 0; i < text.Length; i++)
            {
                if (counts.ContainsKey(text[i]))
                    counts[text[i]]++;
                else
                {
                    counts[text[i]] = 1;
                }
            }

            foreach (var curr in counts)
            {
                if (curr.Value == 1)
                    return curr.Key;
            }
            return 'n';
        }
    }
}
