using MelonLoader;

[assembly: MelonInfo(typeof(MovementPlus.Core), "MovementPlus", "1.0.0", "Exil", null)]
[assembly: MelonGame("AnUnfinishedGameCompany", "UnfinishedGame")]

namespace MovementPlus
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("MovementPlus initialized");
        }
    }
}