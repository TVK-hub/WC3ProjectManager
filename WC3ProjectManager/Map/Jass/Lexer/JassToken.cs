namespace WC3ProjectManager.Map.Jass.Lexer
{
    public class JassToken
    {
        //Значение
        public string Value
        {
            get;
            set;
        }

        //Тип
        public JassTokenType Type
        {
            get;
            set;
        }

        //Расположение
        public int Pos
        {
            get;
            set;
        }
        public int Line
        {
            get;
            set;
        }
        public int Column
        {
            get;
            set;
        }

        //Конструктор
        public JassToken()
        {
        
        }
    }
}
