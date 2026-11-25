using System.Text;

namespace SSW.PixelUI
{
    public readonly struct MnemonicText
    {
        public MnemonicText(string plain, char key, int index)
        {
            Plain = plain;
            Key = key;
            Index = index;
        }

        public string Plain { get; }
        public char Key { get; }
        public int Index { get; }
        public bool HasKey => Key != '\0';
    }

    public static class Mnemonic
    {
        private const char Marker = '&';

        public static MnemonicText Parse(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return new MnemonicText(string.Empty, '\0', -1);
            }

            StringBuilder plain = new StringBuilder(source.Length);
            char key = '\0';
            int index = -1;
            for (int i = 0; i < source.Length; i++)
            {
                char current = source[i];
                if (current != Marker || i + 1 >= source.Length)
                {
                    plain.Append(current);
                    continue;
                }

                char next = source[++i];
                if (next != Marker && index < 0)
                {
                    index = plain.Length;
                    key = char.ToUpperInvariant(next);
                }

                plain.Append(next);
            }

            return new MnemonicText(plain.ToString(), key, index);
        }

        public static MnemonicText Literal(string source)
        {
            return new MnemonicText(source ?? string.Empty, '\0', -1);
        }

        public static bool Matches(char mnemonic, char typed)
        {
            return mnemonic != '\0' && char.ToUpperInvariant(typed) == mnemonic;
        }
    }
}
