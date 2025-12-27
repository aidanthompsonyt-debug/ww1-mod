using NeoModLoader.api;

namespace WW1Mod
{
    public static class ShellShockSystem
    {
        public static void Init()
        {
            WorldHooks.ActorUpdate += CheckShellShock;
        }

        static void CheckShellShock(Actor actor)
        {
            if (actor == null) return;
            if (actor.data == null) return;

            if (actor.hasTrait(WW1Traits.shellShock.id))
                return;

            // Low health simulates heavy bombardment trauma
            float healthPercent =
                actor.data.health / actor.stats[S.health];

            if (healthPercent < 0.4f)
            {
                actor.addTrait(WW1Traits.shellShock.id);

                actor.stats[S.speed] *= 0.6f;
                actor.stats[S.attack_speed] *= 0.7f;
            }
        }
    }
}
