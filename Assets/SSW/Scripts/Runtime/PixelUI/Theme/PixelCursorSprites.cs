using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.PixelUI
{
    [Serializable]
    public sealed class PixelCursorSprites
    {
        [SerializeField, PixelAsset("Cursors/cursor_arrow.png")] private Sprite arrow;
        [SerializeField, PixelAsset("Cursors/cursor_hand.png")] private Sprite hand;
        [SerializeField, PixelAsset("Cursors/cursor_text.png")] private Sprite text;
        [SerializeField, PixelAsset("Cursors/cursor_move.png")] private Sprite move;
        [SerializeField, PixelAsset("Cursors/cursor_busy_{0:00}.png", Count = 8)] private Sprite[] busy = new Sprite[0];
        [SerializeField, PixelAsset("Cursors/cursor_working_{0:00}.png", Count = 8)] private Sprite[] working = new Sprite[0];

        public Sprite Arrow => arrow;
        public Sprite Hand => hand;
        public Sprite Text => text;
        public Sprite Move => move;
        public IReadOnlyList<Sprite> Busy => busy;
        public IReadOnlyList<Sprite> Working => working;
    }
}
