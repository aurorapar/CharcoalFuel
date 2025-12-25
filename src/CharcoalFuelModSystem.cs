using HarmonyLib;
using Vintagestory.API.Common;

namespace charcoalfuel;

public class CharcoalFuelModSystem : ModSystem
{
    Harmony? _harmony;
    
    public override void Start(ICoreAPI api)
    {
        _harmony = new Harmony(Mod.Info.ModID);
        _harmony.PatchAll();
    }
    
    public override void Dispose() 
    {
        _harmony?.UnpatchAll(Mod.Info.ModID);
    }
}