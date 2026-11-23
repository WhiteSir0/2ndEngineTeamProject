using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PixelHitArea : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
        }
    }
}
