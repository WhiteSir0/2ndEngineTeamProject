using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class DanmakuGraphic : MaskableGraphic
    {
        private DanmakuField source;
        private Texture atlas;

        public override Texture mainTexture => atlas;

        public void Bind(DanmakuField field, Texture texture)
        {
            source = field;
            atlas = texture;
            raycastTarget = false;
            SetAllDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (source != null)
            {
                source.Populate(vh);
            }
        }
    }
}
