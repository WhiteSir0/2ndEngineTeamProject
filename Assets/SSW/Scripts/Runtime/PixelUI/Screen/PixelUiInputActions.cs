using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace SSW.PixelUI
{
    internal static class PixelUiInputActions
    {
        private const string MapName = "PixelUI";

        public static InputActionAsset Create()
        {
            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = MapName;
            InputActionMap map = asset.AddActionMap(MapName);

            InputAction point = map.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position", expectedControlLayout: "Vector2");
            point.AddBinding("<Pen>/position");
            point.AddBinding("<Touchscreen>/touch*/position");

            InputAction click = map.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton", expectedControlLayout: "Button");
            click.AddBinding("<Pen>/tip");
            click.AddBinding("<Touchscreen>/touch*/press");

            map.AddAction("RightClick", InputActionType.PassThrough, "<Mouse>/rightButton", expectedControlLayout: "Button");
            map.AddAction("MiddleClick", InputActionType.PassThrough, "<Mouse>/middleButton", expectedControlLayout: "Button");
            map.AddAction("ScrollWheel", InputActionType.PassThrough, "<Mouse>/scroll", expectedControlLayout: "Vector2");
            return asset;
        }

        public static InputActionReference[] Assign(InputSystemUIInputModule module, InputActionAsset asset)
        {
            InputActionReference[] references =
            {
                InputActionReference.Create(asset.FindAction(MapName + "/Point", true)),
                InputActionReference.Create(asset.FindAction(MapName + "/Click", true)),
                InputActionReference.Create(asset.FindAction(MapName + "/RightClick", true)),
                InputActionReference.Create(asset.FindAction(MapName + "/MiddleClick", true)),
                InputActionReference.Create(asset.FindAction(MapName + "/ScrollWheel", true))
            };

            module.actionsAsset = asset;
            module.point = references[0];
            module.leftClick = references[1];
            module.rightClick = references[2];
            module.middleClick = references[3];
            module.scrollWheel = references[4];
            return references;
        }
    }
}
