using System;
using System.Collections;
using System.Collections.Generic;
using SSW.App;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.DevTools;
using SSW.Play;
using SSW.PixelUI;
using SSW.Tutorial;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.Stage
{
    internal sealed class ShopDirector : IStageMode
    {
        private const float FadeInSeconds = 0.55f;
        private const float ExitFadeSeconds = 0.5f;
        private const float BannerSeconds = 3f;

        private readonly UiosContext context;
        private readonly MonoBehaviour host;
        private readonly SaveData save;
        private readonly TeacherComputer computer;
        private readonly PlayerStats stats = new PlayerStats();
        private readonly UpgradeLoadout loadout;
        private readonly StageArena arena;
        private readonly ShopLedger ledger;
        private readonly StageKeys keys;
        private readonly List<ShopStall> stalls = new List<ShopStall>(ShopLayout.StallCount);
        private readonly ShopCounter counter;
        private ShopStall current;
        private GuideWindow guide;
        private Coroutine flow;
        private bool leaving;

        public ShopDirector(UiosContext context, PlaySprites sprites, MonoBehaviour host, SaveData save, int computerIndex)
        {
            this.context = context;
            this.host = host;
            this.save = save;
            computer = TeacherComputers.All[computerIndex];
            loadout = new UpgradeLoadout(save.cardIds);
            loadout.Apply(stats);
            arena = new StageArena(context.Ui, sprites, computerIndex, stats, loadout, Mathf.Min(StageProgress.StartingHealth(save), stats.MaxHealth));
            arena.Field.Infection.Enabled = false;
            foreach (AugmentRecord record in save.augments)
            {
                AugmentInfo info = AugmentCatalog.FindById(record.id);
                if (info != null)
                {
                    arena.Install(info);
                }
            }

            ledger = ShopLedger.For(save);
            Vector2Int screen = context.Ui.Screen.VirtualSize;
            List<ShopOffer> offers = Offers();
            for (int i = 0; i < offers.Count; i++)
            {
                stalls.Add(new ShopStall(context.Ui, offers[i], ShopLayout.StallPosition(i, screen), Buy));
            }

            counter = new ShopCounter(context.Ui, string.Format(ShopTexts.CounterTitleFormat, computer.Name), ShopLayout.CounterPosition(screen), () => AskLeave(false), () => AskLeave(true));
            keys = new StageKeys(context.Ui, arena.Programs, () => AskLeave(false), ShowStats);
            context.Ui.Keys.Push(keys);
            context.Ui.Windows.SpacePressesControls = false;
        }

        private PixelUi Ui => context.Ui;
        private string Title => string.Format(ShopTexts.TitleFormat, computer.Name);
        private string ShopId => NodeMap.ShopId(computer);

        public DebugScene CreateDebugScene()
        {
            return new DebugScene(Title, () => save, _ => SaveDebugEdit(), arena.Field);
        }

        public void Begin()
        {
            Ui.Transition.Cover(Color.black);
            arena.SetControls(false);
            ShowWallet();
            context.Sound.PlayMusic(BgmTrack.Desktop);
            flow = host.StartCoroutine(Run());
        }

        public void Tick(float deltaTime)
        {
            arena.Field.Paused = leaving || Ui.Windows.HasModal;
            arena.Tick(deltaTime);
            if (!arena.Field.Paused)
            {
                TrackStall();
            }
        }

        public void Dispose()
        {
            if (flow != null)
            {
                host.StopCoroutine(flow);
                flow = null;
            }

            guide?.Destroy();
            context.Sound.StopMusic();
            Ui.Keys.Remove(keys);
            foreach (ShopStall stall in stalls)
            {
                stall.Close();
            }

            counter.Close();
            arena.Dispose();
        }

        private IEnumerator Run()
        {
            arena.Hud.SetStatus(Title);
            yield return Ui.Transition.FadeInRoutine(FadeInSeconds);
            arena.LockLayout();
            arena.SetControls(true);
            Ui.Sound.Play(UiSound.Notify);
            guide = new GuideWindow(Ui, ShopTexts.Banner, Array.Empty<string>());
            guide.SlideIn(StatusHud.ReservedWidth);
            float end = Time.unscaledTime + BannerSeconds;
            while (Time.unscaledTime < end)
            {
                yield return null;
            }

            bool closed = false;
            guide.Complete(() => closed = true);
            while (!closed)
            {
                yield return null;
            }

            guide = null;
            flow = null;
        }

        private List<ShopOffer> Offers()
        {
            List<ShopOffer> offers = new List<ShopOffer>(ShopLayout.StallCount);
            foreach (AugmentInfo info in ledger.Featured(ShopLayout.StallCount - 1))
            {
                offers.Add(new ShopOffer(string.Format(ShopTexts.StallTitleFormat, info.Name), info.Name, info.IconName, info.Summary, info.Cost, ShopTexts.InstallAction, UiSound.Install, () => InstallBlock(info), () => Install(info)));
            }

            offers.Add(new ShopOffer(ShopTexts.HealTitle, NetworkTexts.HealName, PixelIcons.Heal, string.Format(NetworkTexts.HealSummaryFormat, ShopLedger.HealAmount), ShopLedger.HealCost, ShopTexts.HealAction, UiSound.PowerUp, HealBlock, Heal));
            return offers;
        }

        private string InstallBlock(AugmentInfo info)
        {
            if (ledger.Owns(info))
            {
                return NetworkTexts.InstalledLabel;
            }

            return ledger.CanInstall(info) ? string.Empty : ShopTexts.Poor;
        }

        private bool Install(AugmentInfo info)
        {
            if (!ledger.TryInstall(info))
            {
                return false;
            }

            arena.Install(info);
            return true;
        }

        private string HealBlock()
        {
            if (ledger.HasHealed(ShopId))
            {
                return NetworkTexts.HealDoneLabel;
            }

            if (ledger.Health >= ledger.MaxHealth)
            {
                return ShopTexts.Full;
            }

            return ledger.CanHeal(ShopId) ? string.Empty : ShopTexts.Poor;
        }

        private bool Heal()
        {
            if (!ledger.TryHeal(ShopId))
            {
                return false;
            }

            arena.Player.Health.Set(Mathf.Min(save.currentHealth, stats.MaxHealth), stats.MaxHealth);
            return true;
        }

        private void TrackStall()
        {
            Vector2Int point = Vector2Int.FloorToInt(arena.Player.Body.Center);
            ShopStall found = null;
            foreach (ShopStall stall in stalls)
            {
                if (stall.Contains(point))
                {
                    found = stall;
                    break;
                }
            }

            if (found == current)
            {
                return;
            }

            if (current != null)
            {
                current.SetNear(false);
            }

            current = found;
            if (current == null)
            {
                counter.ShowHint();
                return;
            }

            current.SetNear(true);
            counter.ShowOffer(current.Offer);
            Ui.Sound.Play(UiSound.Click);
        }

        private void Buy(ShopStall stall)
        {
            ShopOffer offer = stall.Offer;
            string body = string.Format(NetworkTexts.BuyBodyFormat, offer.Name, offer.Cost, ledger.Levels - offer.Cost);
            Ui.MessageBoxes.Show(NetworkTexts.BuyTitle, body, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
            {
                if (result == MessageBoxResult.Yes)
                {
                    Complete(offer);
                }
            });
        }

        private void Complete(ShopOffer offer)
        {
            if (!offer.TryBuy())
            {
                Ui.Sound.Play(UiSound.Deny);
                return;
            }

            Ui.Sound.Play(offer.BoughtSound);
            TrySave();
            foreach (ShopStall stall in stalls)
            {
                stall.Refresh();
            }

            ShowWallet();
        }

        private void ShowWallet()
        {
            counter.ShowWallet(ledger.Levels, ledger.Health, ledger.MaxHealth);
            arena.Hud.SetLevel(save.levels, new Experience(save.exp, save.expLevels).Ratio);
        }

        private void ShowStats()
        {
            if (Ui.Windows.HasModal || leaving)
            {
                return;
            }

            StageStatsWindow.Open(Ui, stats, loadout, save.levels);
        }

        private void AskLeave(bool next)
        {
            if (Ui.Windows.HasModal || leaving)
            {
                return;
            }

            Ui.MessageBoxes.Show(NetworkTexts.LeaveShopTitle, NetworkTexts.LeaveShopBody, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
            {
                if (result == MessageBoxResult.Yes)
                {
                    LeaveShop(next);
                }
            }, 1);
        }

        private void LeaveShop(bool next)
        {
            ledger.MarkVisited(ShopId);
            save.mapComputerId = computer.Id;
            string sceneName = SceneNames.UserSelect;
            if (next && CampaignRoute.TryNext(save, out CampaignStep step))
            {
                save.currentStageId = step.Node.Id;
                sceneName = SceneNames.Stage;
            }

            if (TrySave())
            {
                Leave(sceneName);
            }
        }

        private void Leave(string sceneName)
        {
            leaving = true;
            arena.SetControls(false);
            context.Sound.StopMusic();
            Ui.Cursor.Push(PixelCursorShape.Busy);
            host.StartCoroutine(SceneTransitions.FadeAndLoad(Ui, context.Scenes, sceneName, ExitFadeSeconds));
        }

        private void SaveDebugEdit()
        {
            TrySave();
            foreach (ShopStall stall in stalls)
            {
                stall.Refresh();
            }

            ShowWallet();
        }

        private bool TrySave()
        {
            try
            {
                context.Saves.Save(save);
                return true;
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                Ui.MessageBoxes.Show(Title, string.Format(StageTexts.SaveFailedFormat, exception.Message), MessageBoxIcon.Error, MessageBoxButtons.Ok);
                return false;
            }
        }
    }
}
