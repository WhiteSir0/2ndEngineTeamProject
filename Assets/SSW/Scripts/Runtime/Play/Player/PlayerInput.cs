using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SSW.Play
{
    public sealed class PlayerInput : IDisposable
    {
        private readonly Func<Vector2, bool> isControlUnder;
        private readonly InputAction move;
        private readonly InputAction jump;
        private readonly InputAction attack;
        private readonly InputAction click;
        private readonly InputAction point;
        private readonly InputAction dash;
        private readonly InputAction drop;
        private readonly InputAction[] actions;
        private bool jumpHeld;
        private bool attackHeld;
        private bool clickHeld;
        private bool dashHeld;
        private bool dropHeld;

        public PlayerInput(Func<Vector2, bool> isControlUnder)
        {
            this.isControlUnder = isControlUnder;
            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
            move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
            jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            attack = new InputAction("Attack", InputActionType.Button, "<Keyboard>/f");
            click = new InputAction("ClickAttack", InputActionType.Button, "<Mouse>/leftButton");
            point = new InputAction("Point", InputActionType.Value, "<Pointer>/position");
            dash = new InputAction("Dash", InputActionType.Button, "<Keyboard>/leftShift");
            drop = new InputAction("Drop", InputActionType.Button, "<Keyboard>/s");
            drop.AddBinding("<Keyboard>/downArrow");
            actions = new[] { move, jump, attack, click, point, dash, drop };
            SetEnabled(true);
        }

        public float MoveX => move.ReadValue<float>();
        public bool JumpPressed { get; private set; }
        public bool JumpHeld => jumpHeld;
        public bool AttackPressed { get; private set; }
        public bool DashPressed { get; private set; }
        public bool DropPressed { get; private set; }

        public void Sample()
        {
            JumpPressed = Edge(jump, ref jumpHeld);
            bool clicked = Edge(click, ref clickHeld) && !isControlUnder(point.ReadValue<Vector2>());
            AttackPressed = Edge(attack, ref attackHeld) || clicked;
            DashPressed = Edge(dash, ref dashHeld);
            DropPressed = Edge(drop, ref dropHeld);
        }

        public void SetEnabled(bool enabled)
        {
            foreach (InputAction action in actions)
            {
                if (enabled)
                {
                    action.Enable();
                }
                else
                {
                    action.Disable();
                }
            }
        }

        public void Dispose()
        {
            foreach (InputAction action in actions)
            {
                action.Dispose();
            }
        }

        private static bool Edge(InputAction action, ref bool held)
        {
            bool pressed = action.IsPressed();
            bool edge = action.WasPressedThisFrame() || (pressed && !held);
            held = pressed;
            return edge;
        }
    }
}
