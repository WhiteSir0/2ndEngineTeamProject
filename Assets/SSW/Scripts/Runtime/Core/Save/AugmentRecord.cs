using System;

namespace SSW.Core.Save
{
    [Serializable]
    public sealed class AugmentRecord
    {
        public string id = string.Empty;
        public bool permanent;

        public AugmentRecord()
        {
        }

        public AugmentRecord(string id, bool permanent)
        {
            this.id = id;
            this.permanent = permanent;
        }
    }
}
