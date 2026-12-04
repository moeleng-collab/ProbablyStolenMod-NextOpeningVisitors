using System;
using System.Collections.Generic;
using NextOpeningVisitors;

internal static class AmmoItemRulesTests
{
    internal static void Run(Action<bool, string> assert)
    {
        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        string[] ids = AmmoItemIds.AllIds();
        assert(ids.Length == 20, "The catalog has 6 ammo items, 12 chips, gunpowder, and ammo_case");
        assert(new HashSet<string>(ids).Count == 20, "Every catalog ID is unique");
        assert(Array.IndexOf(ids, "small_pistol_ammo") < 0, "The catalog does not overwrite official ammo IDs");
        assert(Array.IndexOf(ids, "heavy_pistol_ammo") < 0, "The catalog does not overwrite official 10mm ammo IDs");
        assert(Array.IndexOf(ids, "printer_chip_22_mag") < 0, "The catalog does not overwrite official magazine chips");
        assert(Array.IndexOf(ids, AmmoItemIds.OfficialAmmoBoxId) < 0, "The catalog does not register official ammo_box");
        assert(Array.IndexOf(ids, AmmoItemIds.AmmoCase) >= 0, "The catalog includes the new ammo_case item");

        assert(AmmoItemIds.CommonAmmoValue == 30L, "Common new ammo uses the official 10mm price");
        assert(AmmoItemIds.ApAmmoValue == 36L, "AP new ammo uses the official 10mm AP price");
        assert(AmmoItemIds.NonLethalAmmoValue == 24L, "Non-lethal new ammo uses the official 10mm non-lethal price");
        assert(AmmoItemIds.GunpowderValue == 20L, "Gunpowder sells for 20");
        assert(AmmoItemIds.ChipValue == 250L, "Printer chips use the planned 250 price aligned with printer_chip_22_mag");
        assert(AmmoItemIds.ChipWorkload == 35, "Chip workload is 35");
        assert(AmmoItemIds.ChipOutputCount == 15, "Each finished chip fill contains 15 inventory ammo items");
        assert(AmmoItemIds.ChipCaseOutputCount == 1, "Each finished chip outputs one ammo_case");
        assert(AmmoItemIds.ChipOutputItemId == AmmoItemIds.AmmoCase, "Chip jobs target the new ammo_case rather than loose ammo");
        assert(AmmoItemIds.AmmoCaseEmptyValue == 1L, "An empty ammo_case has unit value 1");
        assert(AmmoItemIds.AmmoCaseWindowWidth == 5, "Ammo case content window is five cells wide");
        assert(AmmoItemIds.AmmoCaseWindowHeight == 3, "Ammo case content window is three cells tall");
        assert(AmmoItemIds.AmmoCaseCapacity == 15, "Ammo case capacity is 15");
        assert(AmmoItemIds.ChipStockChanceCommon == 25, "Common chips use a 25 roll like printer_chip_10_mag");
        assert(AmmoItemIds.ChipStockChanceAp == 20, "AP chips use a 20 roll like printer_chip_10_mag_ext");
        assert(AmmoItemIds.ChipStockChanceNonLethal == 15, "Non-lethal chips use a 15 roll like printer_chip_10_mag_high");
        assert(AmmoItemIds.GunsmithCommonCopies == 4, "Lower-level gunsmith uses four official common-ammo rolls");
        assert(AmmoItemIds.GunsmithCommonChance == 50, "Each gunsmith common-ammo roll is 50 percent like official .22 and 10mm");

        assert(AmmoItemIds.Ammo.Length == 6, "Six new ammo variants are defined");
        foreach (AmmoSpec ammo in AmmoItemIds.Ammo)
        {
            bool expectedContraband = ammo.AmmoType != AmmoItemIds.NonLethalAmmo;
            assert(ammo.IsContraband == expectedContraband, ammo.Id + " contraband matches official lethal/non-lethal rules");
            assert(ammo.Caliber == 45 || ammo.Caliber == 12, ammo.Id + " uses caliber 45 or 12");
            foreach (string locale in locales)
            {
                assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.AmmoName(ammo.Id, locale)), ammo.Id + " name localized for " + locale);
                assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.AmmoFlavor(ammo.Id, locale)), ammo.Id + " flavor localized for " + locale);
            }
        }

        string zhAp = AmmoItemLocalization.AmmoName("revolver_ammo_p", "zh");
        assert(zhAp.Contains("穿甲") && !zhAp.Contains("穿甲弹"), "New AP ammo uses （穿甲） like official .22, not （穿甲弹）");
        string zhChipAp = AmmoItemLocalization.ChipNameFormat("printer_chip_10_ammo_p", "zh");
        assert(zhChipAp.Contains("穿甲") && !zhChipAp.Contains("穿甲弹"), "10mm AP chip display names also use （穿甲）");
        assert(AmmoItemLocalization.AmmoName("revolver_ammo", "nl") == AmmoItemLocalization.AmmoName("revolver_ammo", "en"), "Unsupported locales fall back to English");

        assert(AmmoItemIds.Chips.Length == 12, "Twelve printer chips are defined");
        foreach (ChipSpec chip in AmmoItemIds.Chips)
        {
            bool expectMetal = chip.IngredientId != AmmoItemIds.PrinterPlastic;
            assert(chip.RequiresMetalModule == expectMetal, chip.Id + " metal-module flag follows official scrap/ingot versus plastic rules");
            assert(chip.IngredientId == AmmoItemIds.ScrapMetal || chip.IngredientId == AmmoItemIds.MetalIngot || chip.IngredientId == AmmoItemIds.PrinterPlastic, chip.Id + " uses a locked ingredient");
            foreach (string locale in locales)
            {
                string format = AmmoItemLocalization.ChipNameFormat(chip.Id, locale);
                assert(format.Contains("{0}"), chip.Id + " name format has an official count placeholder in " + locale);
                string name = AmmoItemLocalization.ChipName(chip.Id, locale);
                assert(name.Contains("15"), chip.Id + " formatted name uses output count 15 in " + locale);
                assert(!name.Contains("{0}"), chip.Id + " formatted name substitutes the placeholder in " + locale);
                assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.ChipDescription(locale)), "Chip description localized for " + locale);
            }
        }

        foreach (string locale in locales)
        {
            assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.GunpowderName(locale)), "Gunpowder name localized for " + locale);
            assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.GunpowderFlavor(locale)), "Gunpowder flavor localized for " + locale);
        }
        assert(AmmoItemLocalization.GunpowderName("zh") == "火药", "Chinese gunpowder name is exact");
        assert(AmmoItemIds.GunpowderShapeWidth == 3, "Gunpowder occupancy is three cells wide");
        assert(AmmoItemIds.GunpowderShapeHeight == 2, "Gunpowder occupancy is two cells tall");
        assert(AmmoItemIds.GunpowderShapeCells.Length == AmmoItemIds.GunpowderShapeWidth * AmmoItemIds.GunpowderShapeHeight, "Gunpowder occupancy cells fill a complete 3x2 rectangle");
        foreach (byte cell in AmmoItemIds.GunpowderShapeCells)
            assert(cell == 1, "Gunpowder occupancy is locked to a full 3x2 and does not depend on icon center pixels");

        assert(AmmoItemIds.AmmoCaseShapeWidth == 3, "Ammo case occupancy is three cells wide");
        assert(AmmoItemIds.AmmoCaseShapeHeight == 3, "Ammo case occupancy is three cells tall");
        assert(AmmoItemIds.AmmoCaseShapeCells.Length == AmmoItemIds.AmmoCaseShapeWidth * AmmoItemIds.AmmoCaseShapeHeight, "Ammo case occupancy cells fill a complete 3x3 rectangle");
        foreach (byte cell in AmmoItemIds.AmmoCaseShapeCells)
            assert(cell == 1, "Ammo case occupancy is locked to a full 3x3 and does not depend on icon center pixels");

        foreach (string locale in locales)
        {
            assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.AmmoCaseName(locale)), "Ammo case name localized for " + locale);
            assert(!string.IsNullOrWhiteSpace(AmmoItemLocalization.AmmoCaseFlavor(locale)), "Ammo case flavor localized for " + locale);
        }
        assert(AmmoItemLocalization.AmmoCaseName("zh") == "弹药盒", "Chinese ammo case name is exact");
        assert(AmmoItemLocalization.AmmoCaseName("en") == "Ammo Case", "English ammo case name is exact");
        assert(AmmoItemLocalization.AmmoCaseName("nl") == AmmoItemLocalization.AmmoCaseName("en"), "Unsupported locales fall back to English for ammo_case");

        var printerTitlesZh = new HashSet<string>();
        var printerTitlesEn = new HashSet<string>();
        foreach (ChipSpec chip in AmmoItemIds.Chips)
        {
            assert(AmmoItemIds.UsesQualifiedAmmoCaseTitle(chip.Id, AmmoItemIds.AmmoCase) &&
                AmmoItemIds.PrinterRecipeAmmoId(chip.Id) == chip.TargetAmmoId,
                "Every manufacturing chip qualifies for a caliber-specific ammo-case recipe title");
            string ammoZh = AmmoItemLocalization.AmmoName(chip.TargetAmmoId, "zh");
            string ammoEn = AmmoItemLocalization.AmmoName(chip.TargetAmmoId, "en");
            assert(ammoZh != chip.TargetAmmoId && ammoEn != chip.TargetAmmoId,
                "Recipe ammo ids have display names: " + chip.Id);
            string zh = AmmoItemLocalization.PrinterRecipeTitle(
                chip.Id, AmmoItemIds.AmmoCase, AmmoItemLocalization.AmmoCaseName("zh"), ammoZh, "ignored", "zh");
            string en = AmmoItemLocalization.PrinterRecipeTitle(
                chip.Id, AmmoItemIds.AmmoCase, AmmoItemLocalization.AmmoCaseName("en"), ammoEn, "ignored", "en");
            assert(zh != AmmoItemLocalization.AmmoCaseName("zh") && zh.Contains("弹药盒") && zh.Contains(ammoZh),
                "Chinese printer title names the cartridge for " + chip.Id);
            assert(en != AmmoItemLocalization.AmmoCaseName("en") && en.Contains("Ammo Case") && en.Contains(ammoEn),
                "English printer title names the cartridge for " + chip.Id);
            assert(printerTitlesZh.Add(zh) && printerTitlesEn.Add(en),
                "Printer recipe titles are unique for " + chip.Id);
        }
        assert(printerTitlesZh.Count == AmmoItemIds.Chips.Length &&
            printerTitlesEn.Count == AmmoItemIds.Chips.Length,
            "All twelve manufacturing chips have distinct printer recipe titles");
        assert(AmmoItemLocalization.PrinterRecipeTitle(
                "printer_chip_22_mag", "22_mag", "10发弹匣", null, "chip", "zh") == "10发弹匣",
            "Vanilla chips keep the official target-item display name");
        assert(AmmoItemIds.ChipOutputItemId == AmmoItemIds.AmmoCase,
            "Print output is still the generic ammo_case item");

        assert(AmmoCaseRules.TagsNeverApplied.Length == 5, "Ammo case never applies container or official ammo-box tags");
        assert(Array.IndexOf(AmmoCaseRules.TagsNeverApplied, AmmoCaseRules.ContainerTag) >= 0, "CONTAINER_TAG is never applied");
        assert(Array.IndexOf(AmmoCaseRules.TagsNeverApplied, AmmoCaseRules.BackpackTag) >= 0, "BACKPACK_TAG is never applied");
        assert(Array.IndexOf(AmmoCaseRules.TagsNeverApplied, AmmoCaseRules.LockedContainerTag) >= 0, "LOCKED_CONTAINER_TAG is never applied");
        assert(Array.IndexOf(AmmoCaseRules.TagsNeverApplied, AmmoCaseRules.OfficialAmmoBoxTag) >= 0, "AMMO_BOX_TAG is never applied");
        assert(Array.IndexOf(AmmoCaseRules.TagsNeverApplied, AmmoCaseRules.OfficialAmmoBoxPackagedTag) >= 0, "AMMO_BOX_PACKAGED_TAG is never applied");

        assert(AmmoCaseRules.MayAccept(true, true, false, "small_pistol_ammo"), "Owned 1x1 ammunition can go in the case");
        assert(AmmoCaseRules.MayAccept(true, true, false, AmmoItemIds.RevolverAmmo), "Owned new ammunition can go in the case");
        assert(!AmmoCaseRules.MayAccept(false, true, false, "small_pistol_ammo"), "Unowned ammunition cannot go in the case");
        assert(!AmmoCaseRules.MayAccept(true, false, false, "small_pistol_ammo"), "Non-ammunition items cannot go in the case");
        assert(!AmmoCaseRules.MayAccept(true, true, true, "ammo_box"), "Official ammo boxes cannot go in the case");
        assert(!AmmoCaseRules.MayAccept(true, true, false, AmmoItemIds.AmmoCase), "An ammo_case cannot be placed inside another ammo_case");
        assert(!AmmoCaseRules.MayAccept(true, true, false, null), "Items without an identifier cannot go in the case");

        int caliber;
        assert(!AmmoCaseRules.TryGetSingleContentCaliber(Array.Empty<int?>(), out caliber), "An empty case has no sellable caliber");
        assert(AmmoCaseRules.TryGetSingleContentCaliber(new int?[] { 45 }, out caliber) && caliber == 45, "A single-caliber case keeps that caliber");
        assert(AmmoCaseRules.TryGetSingleContentCaliber(new int?[] { 12, 12, 12 }, out caliber) && caliber == 12, "Multiple items of one caliber stay a single caliber");
        assert(!AmmoCaseRules.TryGetSingleContentCaliber(new int?[] { 45, 12 }, out caliber), "Mixed calibers are not sellable as ammunition");
        assert(!AmmoCaseRules.TryGetSingleContentCaliber(new int?[] { 45, null }, out caliber), "A child without a caliber makes the case mixed");
    }
}
