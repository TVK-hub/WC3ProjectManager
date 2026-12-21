using WC3ProjectManager.Map.Jass.Lexer;

namespace WC3ProjectManager.Map.Jass.Parser
{
    public class JassParser
    {
        //Токены
        private List<JassToken> Tokens;

        //Навигация
        private int Inx;
        private JassToken Peek(int offset = 0)
        {
            return Tokens[Inx + offset];
        }
        private JassToken Read()
        {
            return Tokens[Inx++];
        }
        private bool Match(JassTokenType tokenType)
        {
            bool res = Check(tokenType);
            if (res) { Inx++; }
            return res;
        }
        private bool Check(JassTokenType tokenType)
        {
            return Tokens[Inx].Type == tokenType;
        }
        private void Next()
        {
            Inx++;
        }
        private JassToken Consume(JassTokenType type, string message)
        {
            if (Check(type)) return Read();
            throw new Exception(message);
        }
        private bool IsEnd()
        {
            return Inx >= Tokens.Count;
        }

        //Конструктор
        public JassParser(List<JassToken> tokens)
        {
            Tokens = tokens;
        }
        public JassParser(string code) : this(JassLexer.Tokenize(code))
        {

        }

        //Парсинг
        public List<JassStmt> Parse()
        {
            List<JassStmt> statements = new();
            while (IsEnd())
            {
                JassStmt? stmt = Declaration();
                if (stmt != null) { statements.Add(stmt); }
            }
            return statements;
        }
        public static List<JassStmt> Parse(string code)
        {
            return new JassParser(code).Parse();
        }

        //Объявления верхнего уровня
        public JassStmt? Declaration()
        {
            //Модфикаторы
            bool isPrivate = Match(JassTokenType.Private);
            bool isPublic = Match(JassTokenType.Public);
            bool isStatic = Match(JassTokenType.Static);

            //Токен
            JassToken token = Peek();

            //Объявление
            JassStmt? stmt = null;
            switch (token.Type)
            {
                case JassTokenType.Function:
                    stmt = JassFunction();
                    break;
                default:
                    Next();
                    break;
            }
            return stmt;
        }
        public JassStmt JassFunction()
        {
            //Функция
            JassFunction f = new JassFunction();
            
            //Начало
            f.Name = Consume(JassTokenType.Identifier, "Expect function name.").Value;
            Consume(JassTokenType.Takes, "Expect ''takes''."); f.Takes = Read().Value;
            Consume(JassTokenType.Returns, "Expect ''returns''."); f.Returns = Read().Value;

            //Код
            while (!IsEnd() && !Check(JassTokenType.EndFunction))
            {
                f.Code += Read().Value;
            }

            //Конец
            f.EndPos = Peek().Pos;
            Consume(JassTokenType.EndFunction, "Expect ''endfunction''.");
            return f;
        }
    }
}
