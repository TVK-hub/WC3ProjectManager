namespace WC3ProjectManager.Map.Jass.Lexer
{
    public enum JassTokenType
    {
        //Особые
        EndOfFile,
        NewLine,
        Unknown,

        //Идентификаторы
        Identifier,

        //Ключевые слова
        Static,
        Public,
        Private,
        Function,
        EndFunction,
        Takes,
        Returns,
        Nothing,
        Local,
        Set,
        Call,
        If,
        Then,
        Else,
        EndIf,
        Loop,
        EndLoop,
        ExitWhen,
        Globals,
        EndGlobals,
        Constant,
        Native,
        Type,
        Extends,

        //Литералы
        IntegerLiteral,
        RealLiteral,
        StringLiteral,
        RawcodeLiteral,
        BooleanLiteral,
        NullLiteral,

        //Операторы
        Assignment,         // =
        Plus,               // +
        Minus,              // -
        Multiply,           // *
        Divide,             // /
        Equal,              // ==
        NotEqual,           // !=
        Less,               // <
        LessOrEqual,        // <=
        Greater,            // >
        GreaterOrEqual,     // >=

        //Разделители
        LeftParenthesis,    // (
        RightParenthesis,   // )
        LeftBracket,        // [
        RightBracket,       // ]
        Comma,              // ,
        Dot,                // .

        //Комментарии
        LineComment,        // //
        BlockComment,       // /* */

        //Препроцессинг
        Directive           // //@init, //@UnitsFields, etc.
    }
}
