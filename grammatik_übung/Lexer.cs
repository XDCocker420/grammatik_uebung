using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace grammatik_übung
{
    internal class Lexer
    {
        private Regex tokenRegex;

        public Lexer()
        {
            string pattern = @"(?<COMMAND>\bmove\b|\bcollect\b)|(?<DIRECTION>\bleft\b|\bright\b|\bup\b|\bdown\b)";
            tokenRegex = new Regex(pattern);
        }

        public List<Token> Tokenize(string input)
        {
            List<Token> tokenList = new List<Token>();
            MatchCollection matches = tokenRegex.Matches(input);

            if (matches.Count == 0)
            {
                throw new Exception("Ungültiger Command!");
            }

            foreach(Match match in matches)
            {
                if (match.Groups["COMMAND"].Success)
                {
                    tokenList.Add(new Token("COMMAND", match.Groups["COMMAND"].Value));
                }
                else if (match.Groups["DIRECTION"].Success)
                {
                    tokenList.Add(new Token("DIRECTION", match.Groups["DIRECTION"].Value));
                }
            }

            return tokenList;
        }
    }
}
