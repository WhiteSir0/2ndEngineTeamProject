using System.Collections.Generic;
using UnityEngine;

namespace SSW.PixelUI
{
    [CreateAssetMenu(menuName = "SSW/Pixel Theme", fileName = "PixelTheme")]
    public sealed class PixelTheme : ScriptableObject
    {
        [SerializeField] private PixelUiSprites ui = new PixelUiSprites();
        [SerializeField] private PixelCursorSprites cursors = new PixelCursorSprites();
        [SerializeField] private PixelBrandSprites brand = new PixelBrandSprites();
        [SerializeField] private PixelFonts fonts = new PixelFonts();
        [SerializeField] private PixelPalette palette = new PixelPalette();
        [SerializeField] private PixelEffectShaders effects = new PixelEffectShaders();
        [SerializeField] private List<PixelIconEntry> icons = new List<PixelIconEntry>();

        private Dictionary<string, PixelIconEntry> iconLookup;

        public PixelUiSprites Ui => ui;
        public PixelCursorSprites Cursors => cursors;
        public PixelBrandSprites Brand => brand;
        public PixelFonts Fonts => fonts;
        public PixelPalette Palette => palette;
        public PixelEffectShaders Effects => effects;
        public IReadOnlyList<PixelIconEntry> Icons => icons;

        public Sprite Icon(string name, PixelIconSize size)
        {
            if (!TryGetIcon(name, size, out Sprite sprite))
            {
                throw new KeyNotFoundException("Unknown pixel icon: " + name);
            }

            return sprite;
        }

        public bool TryGetIcon(string name, PixelIconSize size, out Sprite sprite)
        {
            if (IconLookup.TryGetValue(name, out PixelIconEntry entry))
            {
                sprite = entry.Get(size);
                return true;
            }

            sprite = null;
            return false;
        }

        private Dictionary<string, PixelIconEntry> IconLookup
        {
            get
            {
                if (iconLookup == null)
                {
                    iconLookup = new Dictionary<string, PixelIconEntry>(icons.Count);
                    foreach (PixelIconEntry entry in icons)
                    {
                        iconLookup[entry.Name] = entry;
                    }
                }

                return iconLookup;
            }
        }

        private void OnValidate()
        {
            iconLookup = null;
        }
    }
}
