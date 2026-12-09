using SSW.App;
using SSW.Core.Save;
using SSW.Play;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.Stage
{
    internal static class StageModes
    {
        public static IStageMode Create(UiosContext context, PlaySprites sprites, MonoBehaviour host)
        {
            SaveData save = LoadSave(context.Saves);
            if (NodeMap.TryFindShop(save.currentStageId, out int computerIndex))
            {
                return new ShopDirector(context, sprites, host, save, computerIndex);
            }

            return new StageDirector(context, sprites, host, save);
        }

        private static SaveData LoadSave(SaveStore saves)
        {
            try
            {
                SaveLoadResult loaded = saves.Load();
                return loaded.Status == SaveLoadStatus.Loaded ? loaded.Data : new SaveData();
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                return new SaveData();
            }
        }
    }
}
