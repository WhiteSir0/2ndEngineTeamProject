using System.Collections;

namespace SSW.PixelUI
{
    public readonly struct PixelTweenHandle
    {
        private readonly PixelTween tween;
        private readonly int id;

        internal PixelTweenHandle(PixelTween tween, int id)
        {
            this.tween = tween;
            this.id = id;
        }

        public bool IsActive => tween != null && tween.Id == id && tween.Active;

        public void Cancel()
        {
            if (IsActive)
            {
                tween.Kill();
            }
        }

        public void Finish()
        {
            if (IsActive)
            {
                tween.Finish();
            }
        }

        public IEnumerator Wait()
        {
            return WaitWhileActive(tween, id);
        }

        private static IEnumerator WaitWhileActive(PixelTween tween, int id)
        {
            while (tween != null && tween.Id == id && tween.Active)
            {
                yield return null;
            }
        }
    }
}
