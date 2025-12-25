using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace charcoalfuel;

[HarmonyPatch(typeof(BlockFirepit), "IsFirewoodPile")]
public class IsFirewoodPilePatch
{
    
    public static void Postfix(IWorldAccessor world, BlockPos pos, ref bool __result)
    {
        if (__result == false)
        {
            var beg = world.BlockAccessor.GetBlockEntity<BlockEntityGroundStorage>(pos);
            if (beg == null)
            {
                __result = false;
                return;
            }

            if (beg.Inventory[0]?.Itemstack?.Item == null)
            {
                __result = false;
                return;
            }

            __result = (bool) beg.Inventory[0]?.Itemstack?.Item.Attributes.IsTrue("firepitConstructable");
        }
    }
}   
