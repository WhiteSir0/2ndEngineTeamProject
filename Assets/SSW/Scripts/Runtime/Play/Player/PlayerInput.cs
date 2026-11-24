using System;
using UnityEngine.InputSystem;

namespace SSW.Play
{
    public sealed class PlayerInput : IDisposable
    {
        private readonly InputAction move;
        private readonly InputAction jump;
        private readonly InputAction attack;
        private readonly InputAction dash;
        private bool jumpHeld;
        private bool attackHeld;
        private bool dashHeld;

        public PlayerInput()
        {
            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
            move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
            jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            attack = new InputAction("Attack", InputActionType.Button, "<Keyboard>/f");
            dash = new InputAction("Dash", InputActionType.Button, "<Keyboard>/leftShift");
            SetEnabled(true);
        }

        public float MoveX => move.ReadValue<float>();
        public bool JumpPressed { get; private set; }
        public bool JumpHeld => jumpHeld;
        public bool AttackPressed { get; private set; }
        public bool DashPressed { get; private set; }

        public void Sample()
        {
            JumpPressed = Edge(jump, ref jumpHeld);
            AttackPressed = Edge(attack, ref attackHeld);
            DashPressed = Edge(dash, ref dashHeld);
        }

        public void SetEnabled(bool enabled)
        {
            if (enabled)
            {
                move.Enable();
                jump.Enable();
                attack.Enable();
                dash.Enable();
                return;
            }

            move.Disable();
            jump.Disable();
            attack.Disable();
            dash.Disable();
        }

        private static bool Edge(InputAction action, ref bool held)
        {
            bool pressed = action.IsPressed();
            bool edge = action.WasPressedThisFrame() || (pressed && !held);
            held = pressed;
            return edge;
        }

        public void Dispose()
        {
            move.Dispose();
            jump.Dispose();
            attack.Dispose();
            dash.Dispose();
        }
    }
}
