using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SSW.Play
{
    public sealed class PlayerInput : IDisposable
    {
        private readonly Func<Vector2, bool> isControlUnder;
        private readonly InputAction move;
        private readonly InputAction dash;
        private readonly InputAction slash;
        private readonly InputAction focus;
        private readonly InputAction fireClick;
        private readonly InputAction rightClick;
        private readonly InputAction point;
        private readonly InputAction[] actions;
        private bool dashHeld;
        private bool slashHeld;
        private bool leftHeld;
        private bool leftFireActive;
        private bool rightHeld;

        public PlayerInput(Func<Vector2, bool> isControlUnder)
        {
            this.isControlUnder = isControlUnder;
            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            dash = new InputAction("Dash", InputActionType.Button, "<Keyboard>/space");
            focus = new InputAction("Focus", InputActionType.Button, "<Keyboard>/leftShift");
            focus.AddBinding("<Keyboard>/rightShift");
            slash = new InputAction("Slash", InputActionType.Button, "<Keyboard>/f");
            fireClick = new InputAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
            rightClick = new InputAction("RightClick", InputActionType.Button, "<Mouse>/rightButton");
            point = new InputAction("Point", InputActionType.Value, "<Pointer>/position");
            actions = new[] { move, dash, focus, slash, fireClick, rightClick, point };
            SetEnabled(true);
        }

        public Vector2 Move { get; private set; }
        public float MoveX => Move.x;
        public Vector2 PointerScreen { get; private set; }
        public bool DashPressed { get; private set; }
        public bool FocusHeld { get; private set; }
        public bool JumpPressed => DashPressed;
        public bool JumpHeld => dashHeld;
        public bool SlashPressed { get; private set; }
        public bool AttackPressed => SlashPressed || FirePressed;
        public bool FirePressed { get; private set; }
        public bool FireHeld => leftFireActive;
        public bool RightPressed { get; private set; }
        public bool RightHeld { get; private set; }
        public bool RightReleased { get; private set; }
        public bool DropPressed => false;

        public void Sample()
        {
            Vector2 raw = move.ReadValue<Vector2>();
            Vector2 directed = new Vector2(raw.x, -raw.y);
            Move = directed.sqrMagnitude > 1f ? directed.normalized : directed;
            PointerScreen = point.ReadValue<Vector2>();
            DashPressed = Edge(dash, ref dashHeld);
            FocusHeld = focus.IsPressed();
            SlashPressed = Edge(slash, ref slashHeld);

            bool leftNow = fireClick.IsPressed();
            bool leftDown = fireClick.WasPressedThisFrame() || (leftNow && !leftHeld);
            FirePressed = false;
            if (leftDown && !isControlUnder(PointerScreen))
            {
                leftFireActive = true;
                FirePressed = true;
            }
            else if (!leftNow)
            {
                leftFireActive = false;
            }

            leftHeld = leftNow;

            bool rightNow = rightClick.IsPressed();
            bool rightDown = rightClick.WasPressedThisFrame() || (rightNow && !rightHeld);
            RightPressed = rightDown && !isControlUnder(PointerScreen);
            RightReleased = !rightNow && rightHeld;
            RightHeld = rightNow;
            rightHeld = rightNow;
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

            if (!enabled)
            {
                leftFireActive = false;
                leftHeld = false;
                rightHeld = false;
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
