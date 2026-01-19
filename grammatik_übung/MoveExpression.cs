using System;
using System.Collections.Generic;
using System.Text;

namespace grammatik_übung
{
    internal class MoveExpression : Expression
    {
        private DirectionExpression direction;

        public MoveExpression(DirectionExpression direction)
        {
            this.direction = direction;
        }

        public override string Evaluate()
        {
            return "Moving " + direction.Evaluate();
        }
    }
}
