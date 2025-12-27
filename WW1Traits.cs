using NeoModLoader.api;

namespace WW1Mod
{
    public static class WW1Traits
    {
        public static ActorTrait shellShock;

        public static void Register()
        {
            shellShock = new ActorTrait
            {
                id = "shell_shock",
                name = "Shell Shock",
                description = "Severe psychological trauma from constant bombardment.",
                icon = "icon_mad",
                opposite = false
            };

            ActorTraitLibrary.add(shellShock);
        }
    }
}
