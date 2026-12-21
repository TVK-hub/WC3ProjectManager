using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WC3ProjectManager.Map.Jass.Lexer
{
    public static class JassTokenDefinition
    {
        public static readonly Dictionary<string, JassTokenType> Keywords = new()
        {
            ["static"] = JassTokenType.Static,
            ["public"] = JassTokenType.Public,
            ["private"] = JassTokenType.Private,
            ["function"] = JassTokenType.Function,
            ["endfunction"] = JassTokenType.EndFunction,
            ["takes"] = JassTokenType.Takes,
            ["returns"] = JassTokenType.Returns,
            ["nothing"] = JassTokenType.Nothing,
            ["local"] = JassTokenType.Local,
            ["set"] = JassTokenType.Set,
            ["call"] = JassTokenType.Call,
            ["if"] = JassTokenType.If,
            ["then"] = JassTokenType.Then,
            ["else"] = JassTokenType.Else,
            ["endif"] = JassTokenType.EndIf,
            ["loop"] = JassTokenType.Loop,
            ["endloop"] = JassTokenType.EndLoop,
            ["exitwhen"] = JassTokenType.ExitWhen,
            ["globals"] = JassTokenType.Globals,
            ["endglobals"] = JassTokenType.EndGlobals,
            ["constant"] = JassTokenType.Constant,
            ["native"] = JassTokenType.Native,
            ["type"] = JassTokenType.Type,
            ["extends"] = JassTokenType.Extends
        };
        public static readonly Dictionary<string, JassTokenType> Symbols = new()
        {
            //Присваивание
            ["="] = JassTokenType.Assignment,

            //Арифметические
            ["+"] = JassTokenType.Plus,
            ["-"] = JassTokenType.Minus,
            ["*"] = JassTokenType.Multiply,
            ["/"] = JassTokenType.Divide,

            //Сравнение
            ["=="] = JassTokenType.Equal,
            ["!="] = JassTokenType.NotEqual,
            ["<"] = JassTokenType.Less,
            ["<="] = JassTokenType.LessOrEqual,
            [">"] = JassTokenType.Greater,
            [">="] = JassTokenType.GreaterOrEqual,

            //Разделители
            ["("] = JassTokenType.LeftParenthesis,
            [")"] = JassTokenType.RightParenthesis,
            ["["] = JassTokenType.LeftBracket,
            ["]"] = JassTokenType.RightBracket,
            [","] = JassTokenType.Comma,
            ["."] = JassTokenType.Dot
        };
    }
}