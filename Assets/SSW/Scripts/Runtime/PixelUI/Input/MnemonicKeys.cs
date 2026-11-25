using UnityEngine.InputSystem;

namespace SSW.PixelUI
{
    internal static class MnemonicKeys
    {
        public static readonly Key[] Candidates = BuildCandidates();

        public static Key ToKey(char mnemonic)
        {
            char upper = char.ToUpperInvariant(mnemonic);
            if (upper >= 'A' && upper <= 'Z')
            {
                return Key.A + (upper - 'A');
            }

            if (upper == '0')
            {
                return Key.Digit0;
            }

            if (upper >= '1' && upper <= '9')
            {
                return Key.Digit1 + (upper - '1');
            }

            return Key.None;
        }

        public static char ToChar(Key key)
        {
            if (key >= Key.A && key <= Key.Z)
            {
                return (char)('A' + (key - Key.A));
            }

            if (key == Key.Digit0)
            {
                return '0';
            }

            if (key >= Key.Digit1 && key <= Key.Digit9)
            {
                return (char)('1' + (key - Key.Digit1));
            }

            return '\0';
        }

        public static char PressedThisFrame(Keyboard keyboard)
        {
            foreach (Key key in Candidates)
            {
                if (keyboard[key].wasPressedThisFrame)
                {
                    return ToChar(key);
                }
            }

            return '\0';
        }

        private static Key[] BuildCandidates()
        {
            Key[] keys = new Key[36];
            int index = 0;
            for (Key key = Key.A; key <= Key.Z; key++)
            {
                keys[index++] = key;
            }

            for (Key key = Key.Digit1; key <= Key.Digit0; key++)
            {
                keys[index++] = key;
            }

            return keys;
        }
    }
}
