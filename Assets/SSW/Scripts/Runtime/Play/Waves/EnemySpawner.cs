using UnityEngine;

namespace SSW.Play
{
    public sealed class EnemySpawner
    {
        private const float EdgeMargin = 14f;
        private const float PopupLift = 14f;
        private const float PopupSpread = 150f;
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
            Vector2 edge = PerimeterPoint(area, order, out int facing);
            switch (kind)
            {
                case WaveSpawnKind.ErrorPopup:
                    float slot = (order + 1f) / (count + 1f);
                    float left = Mathf.Lerp(area.xMin + 10f, area.xMax - 122f, slot);
                    float spread = (order - (count - 1) * 0.5f) * PopupSpread;
                    float lift = order * PopupLift;
                    float top = Mathf.Clamp(area.yMin + 34f + (order % 3) * 44f, area.yMin + 24f, area.yMax - 90f);
                    field.Spawn(new ErrorPopup(field, new Vector2(left, top), order * 1.3f, spread, lift));
                    break;
                case WaveSpawnKind.SecurityGuard:
                    field.Spawn(new SecurityGuard(field, GuardPost(order, area), order * 0.7f));
                    break;
                case WaveSpawnKind.UnityCube:
                    field.Spawn(new UnityCube(field, new Vector2(order % 2 == 0 ? area.xMin + 28f : area.xMax - 28f, area.yMin + CubeTop + (order % 4) * 52f)));
                    break;
                case WaveSpawnKind.ClubSite:
                    float siteLeft = Mathf.Lerp(area.xMin + 16f, area.xMax - ClubSite.Width - 16f, (order + 1f) / (count + 1f));
                    field.Spawn(new ClubSite(field, new Vector2(siteLeft, 36f + (order % 2) * 32f), order * 1.7f));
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

        private static Vector2 PerimeterPoint(Rect area, int order, out int facing)
        {
            int side = order % 4;
            switch (side)
            {
                case 0:
                    facing = 1;
                    return new Vector2(area.xMin + EdgeMargin, Random.Range(area.yMin + 42f, area.yMax - 24f));
                case 1:
                    facing = -1;
                    return new Vector2(area.xMax - EdgeMargin, Random.Range(area.yMin + 42f, area.yMax - 24f));
                case 2:
                    facing = 1;
                    return new Vector2(Random.Range(area.xMin + 36f, area.xMax - 36f), area.yMin + 32f);
                default:
                    facing = -1;
                    return new Vector2(Random.Range(area.xMin + 36f, area.xMax - 36f), area.yMax - 14f);
            }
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

        private Vector2 GuardPost(int order, Rect area)
        {
            int count = field.Platforms.Count;
            if (count > 1)
            {
                WindowPlatform platform = field.Platforms[1 + order % (count - 1)];
                Rect box = platform.WorldRect;
                return new Vector2(Mathf.Clamp(box.center.x, area.xMin + 24f, area.xMax - 24f), Mathf.Clamp(box.center.y, area.yMin + 40f, area.yMax - 24f));
            }

            return PerimeterPoint(area, order, out _);
        }
    }
}
