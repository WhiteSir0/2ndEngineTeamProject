using UnityEngine.InputSystem;

namespace SSW.Play
{
    public static class ProgramHotkeys
    {
        public const int Count = 9;

        public static bool TryGetPressed(Keyboard keyboard, out int index)
        {
            for (index = 0; index < Count; index++)
            {
                if (keyboard[Key.Digit1 + index].wasPressedThisFrame || keyboard[Key.Numpad1 + index].wasPressedThisFrame)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
