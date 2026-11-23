namespace SSW.PixelUI
{
    public readonly struct PixelCursorRequest
    {
        private readonly PixelCursor cursor;
        private readonly int token;

        internal PixelCursorRequest(PixelCursor cursor, int token)
        {
            this.cursor = cursor;
            this.token = token;
        }

        public void Release()
        {
            if (cursor != null)
            {
                cursor.Release(token);
            }
        }
    }
}
