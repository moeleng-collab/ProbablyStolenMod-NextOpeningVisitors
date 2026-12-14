using System;

namespace NextOpeningVisitors
{
    internal static class AmmoItemFactory
    {
        internal static GameItem CreateAmmo(AmmoSpec spec)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(spec.Id)
                .SetSpriteAndShapeFromMod(AmmoItemIds.ManifestId, spec.Id);
            item.name = AmmoItemLocalization.AmmoName(spec.Id);
            item.flavorText = AmmoItemLocalization.AmmoFlavor(spec.Id);
            item.EnableManufacturer(AmmoItemIds.Manufacturer);
            item.SetValue(spec.Value);
            if (spec.IsContraband)
                ContrabandHelper.InitContrabandItem(item, spec.ContrabandLevel);
            item.SetGameItemType("AMMUNITION");
            item.ModifyTag("GUN_CALIBER_TAG", state => state.Enable().SetInt(spec.Caliber));
            item.ModifyTag("AMMO_TYPE_TAG", state => state.Enable().SetString(spec.AmmoType));
            return item;
        }

        internal static GameItem CreateChip(ChipSpec spec)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(spec.Id)
                .SetSpriteAndShapeFromMod(AmmoItemIds.ManifestId, spec.Id);
            item.name = AmmoItemLocalization.ChipName(spec.Id);
            item.shortDescription = AmmoItemLocalization.ChipDescription();
            item.unitValue = AmmoItemIds.ChipValue;
            AudioHelper.InitSmallModule(item);

            bool manufacturing = FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing);
            if (!AmmoManufacturingRules.ShouldAttachPrinterRecipes(manufacturing))
            {
                DebugLog.Log(
                    "Ammo manufacturing is off; registered chip '" + spec.Id +
                    "' as a save-compatibility item without a printer recipe.");
                return item;
            }

            item.EnableTag("PRINTER_CHIP_TAG");
            MachineProgressHelper.SetDualAdditionalRequiredItem(
                item,
                (itemID: spec.IngredientId, count: 1),
                (itemID: AmmoItemIds.Gunpowder, count: 1));
            MachineProgressHelper.InitProgressSourceItem(
                item,
                AmmoItemIds.ChipWorkload,
                AmmoItemIds.ChipOutputItemId,
                useDefaultTooltip: true,
                AmmoItemIds.ChipCaseOutputCount,
                spec.RequiresMetalModule ? AmmoItemIds.MetalPrintingModuleTag : null);
            return item;
        }

        internal static GameItem CreateGunpowder()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(AmmoItemIds.Gunpowder)
                .SetSpriteAndShapeFromMod(AmmoItemIds.ManifestId, AmmoItemIds.Gunpowder);
            // Official sampling uses cell-center alpha; lock a solid 3x2.
            item.SetShape(new GridShapeBuilder().SetData(AmmoItemIds.GunpowderShapeCells, AmmoItemIds.GunpowderShapeWidth));
            item.name = AmmoItemLocalization.GunpowderName();
            item.flavorText = AmmoItemLocalization.GunpowderFlavor();
            item.SetGameItemType("MATERIAL");
            item.unitValue = AmmoItemIds.GunpowderValue;
            return item;
        }

        internal static GameItem CreateAmmoCase()
        {
            (PixelWindow window, GameInventory inventory) = DirectoryUtils.CreateInventoryWindow(
                AmmoItemIds.AmmoCaseWindowWidth,
                AmmoItemIds.AmmoCaseWindowHeight);
            GameItem item = ItemDirectory.CreateEmptyItem(AmmoItemIds.AmmoCase)
                .SetContentWindow(window)
                .SetSpriteAndShapeFromMod(AmmoItemIds.ManifestId, AmmoItemIds.AmmoCase);
            // Official sampling uses cell-center alpha after LoadImage flip. Lock a solid 3x3 anyway.
            item.SetShape(new GridShapeBuilder().SetData(AmmoItemIds.AmmoCaseShapeCells, AmmoItemIds.AmmoCaseShapeWidth));
            item.name = AmmoItemLocalization.AmmoCaseName();
            item.flavorText = AmmoItemLocalization.AmmoCaseFlavor();
            item.unitValue = AmmoItemIds.AmmoCaseEmptyValue;
            AmmoCaseHelper.AttachInventory(item, inventory);
            return item;
        }
    }
}
