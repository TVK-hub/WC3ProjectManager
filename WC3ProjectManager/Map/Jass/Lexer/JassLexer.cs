namespace WC3ProjectManager.Map.Jass.Lexer
{
    public class JassLexer
    {
        //Код
        private string Code;

        //Навигация
        private int Pos = 0;
        private char Read()
        {
            Char ch;
            if (Pos < Code.Length)
            {
                ch = Code[Pos];
                Pos++;
            }
            else
            {
                ch = '\0';
            }
            return ch;
        }
        private void Next(int offset=1)
        {
            Pos += offset;
        }
        private char Peek(int offset = 0)
        {
            int pos = Pos + offset;
            if (pos < Code.Length)
            {
                return Code[pos];
            }
            else
            {
                return '\0';
            }
        }
        private bool Match(string value)
        {
            return Code.AsSpan(Pos).StartsWith(value);
        }
        private bool IsEnd()
        {
            return Pos >= Code.Length;
        }

        //Конструктор
        public JassLexer(string code)
        {
            Code = code;
        }

        //Токенизация
        public List<JassToken> Tokenize()
        {
            var tokens = new List<JassToken>();
            while (Pos < Code.Length)
            {
                //Символ
                char c = Peek();

                //Перенос строки
                if (c == '\r' || c == '\n')
                {
                    tokens.Add(ReadNewLine());
                }
                //Пробелы
                else if (char.IsWhiteSpace(c))
                {
                    Next();
                    continue;
                }
                //Идентификаторы и ключевые слова
                else if (IsIdentifierStart(c))
                {
                    tokens.Add(ReadIdentifier());
                }
                //Число
                else if (IsNumStart())
                {
                    tokens.Add(ReadNum());
                }
                //Строки
                else if (c == '"')
                {
                    tokens.Add(ReadString());
                }
                //Равкод
                else if (c == '\'')
                {
                    tokens.Add(ReadRawcode());
                }
                //Комментарии
                else if (Match("/*"))
                {
                    tokens.Add(ReadBlockComment());
                }
                else if(Match("//"))
                {
                    tokens.Add(ReadLineComment());
                }
                //Операторы и разделители
                else
                {
                    tokens.Add(ReadOperator());
                }
            }
            return tokens;
        }
        public static List<JassToken> Tokenize(string code)
        {
            JassLexer lexer = new JassLexer(code);
            return lexer.Tokenize();
        }

        //Перенос строк
        private JassToken ReadNewLine()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos,
                Type = JassTokenType.NewLine
            };

            //Значение
            int start = Pos;
            if (Peek() == '\r') Next();
            if (Peek() == '\n') Next();
            token.Value = Code[start..Pos];
            return token;
        }

        //Идентификатор
        private JassToken ReadIdentifier()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos
            };

            //Значение
            int start = Pos;
            do{ Read(); }
            while (IsIdentifierPart());
            token.Value = Code[start..Pos];

            //Тип
            JassTokenType tokenType;
            if (!JassTokenDefinition.Keywords.TryGetValue(token.Value, out tokenType))
            {
                tokenType = JassTokenType.Identifier;
            }
            token.Type = tokenType;
            return token;
        }
        private bool IsIdentifierStart(char c)
        {
            return char.IsAsciiLetter(c) || c == '_';
        }
        private bool IsIdentifierPart()
        {
            Char c = Peek();
            return IsIdentifierPart(c);
        }
        private bool IsIdentifierPart(char c)
        {
            return char.IsAsciiLetterOrDigit(c) || c == '_';
        }

        //Число
        private JassToken ReadNum()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos
            };
            int start = Pos;

            //Целая часть
            while (char.IsAsciiDigit(Peek()))
            {
                Read();
            }

            //Дробная часть
            bool isReal = Peek() == '.';
            if (isReal)
            {
                Read();
                do { Read(); }
                while (char.IsAsciiDigit(Peek()));
            }

            //Значение
            token.Value = Code[start..Pos];

            //Тип
            token.Type = !isReal ? JassTokenType.IntegerLiteral : JassTokenType.RealLiteral;
            return token;
        }
        private bool IsNumStart()
        {
            Char c = Peek();
            return char.IsAsciiDigit(c) || (c == '.' && char.IsAsciiDigit(Peek(1)));
        }

        //Строка
        private JassToken ReadString()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos,
                Type = JassTokenType.StringLiteral
            };

            //Значение
            Char c;
            int start = Pos;
            do { c = Read(); }
            while (c != '"' && c != '\0');
            token.Value = Code[start..Pos];
            return token;
        }

        //Равкод
        private JassToken ReadRawcode()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos,
                Type = JassTokenType.RawcodeLiteral
            };

            //Значение
            Char c;
            int start = Pos;
            do { c = Read(); }
            while (c != '\'' && c != '\0');
            token.Value = Code[start..Pos];
            return token;
        }

        //Комментарий
        private JassToken ReadLineComment()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos,
                Type = JassTokenType.LineComment
            };

            //Значение
            Char c;
            int start = Pos;
            do { c = Read(); }
            while (c != '\n' && c != '\0');
            token.Value = Code[start..Pos];
            return token;
        }
        private JassToken ReadBlockComment()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos,
                Type = JassTokenType.BlockComment
            };

            //Значение
            int start = Pos;
            Next(2);
            while (!Match("*/"))
            {
                Next();
            }
            Next();
            token.Value = Code[start..Pos];
            return token;
        }

        //Операторы и разделители
        private JassToken ReadOperator()
        {
            //Токен
            JassToken token = new()
            {
                Pos = Pos
            };

            //Оператор
            bool undef = true;
            foreach (string op in JassTokenDefinition.Symbols.Keys.OrderByDescending(x => x.Length))
            {
                if (Match(op))
                {
                    Next(op.Length);
                    token.Value = op;
                    token.Type = JassTokenDefinition.Symbols[op];
                    undef = false;
                    break;
                }
            }

            //Неизвестный символ
            if (undef)
            {
                token.Value = Read().ToString();
                token.Type = JassTokenType.Unknown;
            }
            return token;
        }
    }
}
