using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class BlueScreenAttack : IBossAttack
    {
        private const float WarnSeconds = 2.2f;
        private const float FlashSeconds = 0.6f;
        private const int Damage = 24;
        private static readonly Color Blue = new Color32(0x00, 0x00, 0xAA, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly Image screen;
        private float time;
        private bool struck;

        public BlueScreenAttack(Playfield field)
        {
            this.field = field;
            root = PixelNode.Create("BlueScreen", field.ActorRoot);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            screen = PixelNode.AddImage(root, null, Blue);
            screen.raycastTarget = false;
            PixelTheme theme = field.Ui.Theme;
            RectTransform text = PixelNode.Create("Text", root);
            text.anchorMin = new Vector2(0f, 0.5f);
            text.anchorMax = new Vector2(1f, 0.5f);
            text.pivot = new Vector2(0.5f, 0.5f);
            text.sizeDelta = new Vector2(0f, 44f);
            text.anchoredPosition = Vector2.zero;
            PixelLabel.Create(text, new RectInt(0, 0, Mathf.RoundToInt(field.World.Area.width), 44), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Center, PixelTextVertical.Middle), ":(  치명적인 오류가 발생했습니다.\n창 안의 발판으로 대피하십시오!", false);
            root.gameObject.SetActive(false);
        }

        public string Message => "블루스크린 강제 실행!\n창 안으로 대피하십시오.";

        public void Begin(Rect boss)
        {
            time = 0f;
            struck = false;
            root.gameObject.SetActive(true);
            root.SetAsLastSibling();
            field.Play(UiSound.Error);
        }

        public bool Tick(float deltaTime, Rect boss)
        {
            time += deltaTime;
            if (time < WarnSeconds)
            {
                float pulse = Mathf.FloorToInt(time * 6f) % 2 == 0 ? 0.22f : 0.38f;
                screen.color = new Color(Blue.r, Blue.g, Blue.b, pulse);
                return false;
            }

            screen.color = new Color(Blue.r, Blue.g, Blue.b, 0.85f);
            if (!struck)
            {
                struck = true;
                field.Play(UiSound.Static);
                field.Shake(5f, 0.5f);
                VirusPlayer player = field.Player;
                if (!Playfield.IsOnWindow(player.Body))
                {
                    player.TakeDamage(Damage, player.Body.Center + Vector2.down);
                }
            }

            if (time < WarnSeconds + FlashSeconds)
            {
                return false;
            }

            Cancel();
            return true;
        }

        public void Cancel()
        {
            root.gameObject.SetActive(false);
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
