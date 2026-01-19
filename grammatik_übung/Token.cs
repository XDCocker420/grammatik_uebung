using System;
using System.Collections.Generic;
using System.Text;

namespace grammatik_übung
{
    internal class Token
    {
        public string type;
        public string value;

        public Token(string type, string value)
        {
            this.type = type;
            this.value = value;
        }
    }
}
