using System;

namespace grammatik_übung
{
    class Program
    {
        static void Main(string[] args)
        {
            string command = Console.ReadLine();

            Lexer lexer = new Lexer();
            List<Token> tokenList = lexer.Tokenize(command);

            Parser parser = new Parser(tokenList);

            Expression resultExpression = parser.Parse();
            string result = resultExpression.Evaluate();

            Console.WriteLine(result);
        }
    }
}
