using System;
using System.Collections.Generic;
using System.Text;

namespace grammatik_übung
{
    internal class Parser
    {
        private List<Token> tokenList;
        private Token currentToken;
        private int position = 0;

        public Parser(List<Token> tokenList)
        {
            this.tokenList = tokenList;
            currentToken = tokenList[position];
        }

        private void Advance()
        {
            if (tokenList.Count == position + 1)
            {
                return;
            }

            position++;
            currentToken = tokenList[position];
        }

        public Expression Parse()
        {
            return ParseCommand();
        }

        private Expression ParseCommand()
        {
            while (currentToken != null &&
                currentToken.type == "COMMAND" &&
                currentToken.value == "move" || currentToken.value == "collect")
            {
                string value = currentToken.value;
                if (value == "collect")
                {
                    return new CollectExpression();
                }
                Advance();
                DirectionExpression direction = ParseDirection();
                return new MoveExpression(direction);
            }

            throw new Exception("Falsches Command!");
        }

        private DirectionExpression ParseDirection()
        {
            if (currentToken.type == "DIRECTION" &&
                (currentToken.value == "left" ||
                currentToken.value == "right" ||
                currentToken.value == "up" ||
                currentToken.value == "down"))
            {
                return new DirectionExpression(currentToken.value);
            }

            throw new Exception("Falsche Richtung!");
        }
    }
}
