using UnityEngine.UI;

namespace SSW.PixelUI
{
    public enum PixelKeyCommand
    {
        Submit,
        Press,
        Up,
        Down,
        Left,
        Right
    }

    public interface IPixelFocusable
    {
        Selectable Selectable { get; }
        bool CapturesTyping { get; }
        bool IsTabStop { get; }
        bool HandleCommand(PixelKeyCommand command);
        void OnMnemonic();
    }
}
