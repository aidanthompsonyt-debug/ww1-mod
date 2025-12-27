using NeoModLoader.api;
using UnityEngine;

namespace WW1Mod
{
    public static class TrenchSystem
    {
        public static void Init()
        {
            WorldHooks.ActorUpdate += OnActorUpdate;
        }

        static void OnActorUpdate(Actor actor)
        {
            if (actor == null) return;
            if (actor.asset == null) return;
            if (actor.asset.id != "human") return;
            if (actor.kingdom == null) return;

            if (!EnemyNearby(actor)) return;

            WorldTile tile = actor.currentTile;
            if (tile == null) return;

            // Use hills as "trenches" (common modding trick)
            if (tile.Type.id == "grass")
            {
                MapAction.terraform(tile, TileTypeLibrary.hills);
            }
        }

        static bool EnemyNearby(Actor actor)
        {
            foreach (Actor other in World.world.units)
            {
                if (other == null) continue;
                if (other == actor) continue;
                if (other.kingdom == actor.kingdom) continue;

                float dist = Vector2.Distance(
                    actor.transform.position,
                    other.transform.position
                );

                if (dist < 6f)
                    return true;
            }
            return false;
        }
    }
}
