using System.Collections.Generic;
using SSW.Core.Save;

namespace SSW.Tutorial
{
    internal static class TutorialProgress
    {
        public static SaveData Complete(SaveData data, int currentHealth, int maxHealth, IEnumerable<string> installedAugments)
        {
            data.tutorialCleared = true;
            data.maxHealth = maxHealth;
            data.currentHealth = currentHealth;
            foreach (string id in installedAugments)
            {
                if (!Contains(data.augments, id))
                {
                    data.augments.Add(new AugmentRecord(id, false));
                }
            }

            return data;
        }

        private static bool Contains(List<AugmentRecord> records, string id)
        {
            foreach (AugmentRecord record in records)
            {
                if (record.id == id)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
