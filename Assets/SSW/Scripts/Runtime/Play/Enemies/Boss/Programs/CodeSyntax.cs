using System;
using System.Collections.Generic;

namespace SSW.Play
{
    internal enum CodeInk
    {
        Plain,
        Keyword,
        Comment,
        Literal
    }

    internal readonly struct CodeRun
    {
        public CodeRun(int start, int length, CodeInk ink)
        {
            Start = start;
            Length = length;
            Ink = ink;
        }

        public int Start { get; }
        public int Length { get; }
        public CodeInk Ink { get; }
    }

    internal static class CodeSyntax
    {
        private static readonly string[] Keywords =
        {
            "bool", "break", "case", "continue", "else", "false", "float", "for", "foreach", "if", "in", "int",
            "new", "null", "return", "string", "switch", "true", "var", "void", "while", "yield"
        };

        public static CodeRun[] Split(string line)
        {
            List<CodeRun> runs = new List<CodeRun>();
            int index = 0;
            while (index < line.Length)
            {
                int end = TokenEnd(line, index, out CodeInk ink);
                Append(runs, index, end - index, ink);
                index = end;
            }

            return runs.ToArray();
        }

        private static int TokenEnd(string line, int start, out CodeInk ink)
        {
            char first = line[start];
            if (first == '/' && start + 1 < line.Length && line[start + 1] == '/')
            {
                ink = CodeInk.Comment;
                return line.Length;
            }

            if (first == '"')
            {
                int close = line.IndexOf('"', start + 1);
                ink = CodeInk.Literal;
                return close < 0 ? line.Length : close + 1;
            }

            if (char.IsLetter(first) || first == '_')
            {
                int end = start + 1;
                while (end < line.Length && (char.IsLetterOrDigit(line[end]) || line[end] == '_'))
                {
                    end++;
                }

                ink = Array.IndexOf(Keywords, line.Substring(start, end - start)) >= 0 ? CodeInk.Keyword : CodeInk.Plain;
                return end;
            }

            ink = CodeInk.Plain;
            return start + 1;
        }

        private static void Append(List<CodeRun> runs, int start, int length, CodeInk ink)
        {
            int last = runs.Count - 1;
            if (last >= 0 && runs[last].Ink == ink)
            {
                runs[last] = new CodeRun(runs[last].Start, runs[last].Length + length, ink);
                return;
            }

            runs.Add(new CodeRun(start, length, ink));
        }
    }
}
