using System.Linq;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace charcoalfuel;

[HarmonyPatch(typeof(ItemDryGrass), "OnHeldInteractStart")]
public class OnHeldInteractStart
{
    public static void Postfix(ItemSlot itemslot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handHandling)
    {
    
        IWorldAccessor world = byEntity.World;
        BlockPos onPos = blockSel.DidOffset ? blockSel.Position : blockSel.Position.AddCopy(blockSel.Face);
        Block block = world.BlockAccessor.GetBlock(onPos.DownCopy());
        Block aimedBlock = world.BlockAccessor.GetBlock(blockSel.Position);
        Block firepitBlock = world.GetBlock(new AssetLocation("firepit-construct1"));
        IPlayer byPlayer = byEntity.World.PlayerByUid((byEntity as EntityPlayer)?.PlayerUID);

        if (aimedBlock is BlockGroundStorage)
        {
            var bec = world.BlockAccessor.GetBlockEntity<BlockEntityGroundStorage>(blockSel.Position);
            if (bec.Inventory[3].Empty && bec.Inventory[2].Empty && bec.Inventory[1].Empty)
            {
                if (bec.Inventory[0].StackSize == bec.Capacity)
                {
                    JsonObject attrs = bec.Inventory[0].Itemstack.Item.Attributes;
                    if (!attrs.IsTrue("firepitConstructable"))
                        return;
                    world.BlockAccessor.SetBlock(firepitBlock.BlockId, onPos);
                    if (firepitBlock.Sounds != null) world.PlaySoundAt(firepitBlock.Sounds.Place, blockSel.Position.X, blockSel.Position.InternalY, blockSel.Position.Z, byPlayer);
                    itemslot.Itemstack.StackSize--;

                }
                handHandling = EnumHandHandling.PreventDefault;
                return;
            }
            return;
        }
    }
}   
