using System;
using System.Collections.Generic;
using System.Text;

namespace grammatik_übung
{
    internal class DirectionExpression : Expression
    {
        private string value;

        public DirectionExpression(string value)
        {
            this.value = value;
        }

        public override string Evaluate()
        {
            return value;
        }
    }
}
