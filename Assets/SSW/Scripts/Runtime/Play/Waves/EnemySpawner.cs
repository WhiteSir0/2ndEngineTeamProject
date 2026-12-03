using UnityEngine;

namespace SSW.Play
{
    public sealed class EnemySpawner
    {
        private const float EdgeMargin = 10f;
        private const float PopupLift = 14f;
        private const float PopupSpread = 150f;
        private const float GuardInset = 22f;
        private const float CubeTop = 46f;

        private readonly Playfield field;

        public EnemySpawner(Playfield field)
        {
            this.field = field;
        }

        public WaveSpawnKind MorphInto { get; set; } = WaveSpawnKind.FileWorm;

        public void Spawn(WaveSpawnKind kind, int order, int count)
        {
            Rect area = field.World.Area;
            bool fromLeft = order % 2 == 0;
            Vector2 edge = new Vector2(fromLeft ? area.xMin + EdgeMargin : area.xMax - EdgeMargin, field.World.FloorY);
            int facing = fromLeft ? 1 : -1;
            switch (kind)
            {
                case WaveSpawnKind.ErrorPopup:
                    float slot = (order + 1f) / (count + 1f);
                    float left = Mathf.Lerp(area.xMin, area.xMax, slot) - 50f;
                    float spread = (order - (count - 1) * 0.5f) * PopupSpread;
                    float lift = order * PopupLift;
                    float top = ErrorPopup.HoverTop(field.Player.Body.Feet.y) - lift;
                    field.Spawn(new ErrorPopup(field, new Vector2(left, top), order * 1.3f, spread, lift));
                    break;
                case WaveSpawnKind.SecurityGuard:
                    field.Spawn(new SecurityGuard(field, GuardPost(order), order * 0.7f));
                    break;
                case WaveSpawnKind.UnityCube:
                    field.Spawn(new UnityCube(field, new Vector2(fromLeft ? area.xMin + 24f : area.xMax - 24f, area.yMin + CubeTop + order * 12f)));
                    break;
                case WaveSpawnKind.ClubSite:
                    float siteLeft = Mathf.Lerp(area.xMin, area.xMax, (order + 1f) / (count + 1f)) - ClubSite.Width * 0.5f;
                    field.Spawn(new ClubSite(field, new Vector2(siteLeft, 30f + order * 10f), order * 1.7f));
                    break;
                default:
                    field.Spawn(CreateWalker(kind, edge, facing));
                    break;
            }
        }

        public void SpawnMorphed(Vector2 feet, int facing)
        {
            IPlayActor actor = CreateWalker(MorphInto, feet, facing);
            switch (actor)
            {
                case FileWorm worm:
                    worm.Tint = MorphSlime.MorphTint;
                    break;
                case BodyEnemy enemy:
                    enemy.Tint = MorphSlime.MorphTint;
                    break;
            }

            field.Spawn(actor);
        }

        public static bool CanMorphInto(WaveSpawnKind kind)
        {
            return kind == WaveSpawnKind.FileWorm || kind == WaveSpawnKind.Rider || kind == WaveSpawnKind.Studio || kind == WaveSpawnKind.Singer || kind == WaveSpawnKind.Bear;
        }

        private IPlayActor CreateWalker(WaveSpawnKind kind, Vector2 feet, int facing)
        {
            switch (kind)
            {
                case WaveSpawnKind.Rider:
                    return new RiderThrower(field, feet, facing);
                case WaveSpawnKind.MorphSlime:
                    return new MorphSlime(field, this, feet, facing);
                case WaveSpawnKind.Studio:
                    return new StudioCharger(field, feet, facing);
                case WaveSpawnKind.Singer:
                    return new SingerBalloon(field, feet, facing);
                case WaveSpawnKind.Bear:
                    return new LaserBear(field, feet, facing);
                default:
                    return new FileWorm(field, feet, facing);
            }
        }

        private Vector2 GuardPost(int order)
        {
            int count = field.Platforms.Count;
            if (count == 0)
            {
                return new Vector2(field.World.Area.center.x, field.World.FloorY);
            }

            WindowPlatform platform = count > 1 ? field.Platforms[1 + order % (count - 1)] : field.Platforms[0];
            int lap = count > 1 ? order / (count - 1) : order;
            RectInt ledge = platform.Ledges[0];
            float inset = Mathf.Min(GuardInset, ledge.width * 0.5f) / Mathf.Max(1f, ledge.width);
            return platform.LedgePoint(0, lap % 2 == 0 ? 1f - inset : inset);
        }
    }
}
