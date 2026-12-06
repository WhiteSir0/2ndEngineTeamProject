using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FxLayer
    {
        private readonly RectTransform[] roots;
        private readonly PixelPost post;

        public FxLayer(RectTransform parent, PixelPost post)
        {
            this.post = post;
            RectTransform root = PixelNode.Create("Fx", parent);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            PixelFxShape[] shapes = (PixelFxShape[])Enum.GetValues(typeof(PixelFxShape));
            roots = new RectTransform[shapes.Length];
            foreach (PixelFxShape shape in shapes)
            {
                RectTransform layer = PixelNode.Create(shape.ToString(), root);
                PixelNode.Stretch(layer, 0, 0, 0, 0);
                roots[(int)shape] = layer;
            }
        }

        public FxView Create(PixelFxShape shape, string name)
        {
            return new FxView(roots[(int)shape], name, post.Fx(shape), shape);
        }
    }
}
