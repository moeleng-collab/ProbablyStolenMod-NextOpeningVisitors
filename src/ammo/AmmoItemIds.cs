namespace NextOpeningVisitors
{
    internal readonly struct AmmoSpec
    {
        internal AmmoSpec(string id, int caliber, string ammoType, long value, int contrabandLevel)
        {
            Id = id;
            Caliber = caliber;
            AmmoType = ammoType;
            Value = value;
            ContrabandLevel = contrabandLevel;
        }

        internal string Id { get; }
        internal int Caliber { get; }
        internal string AmmoType { get; }
        internal long Value { get; }
        internal int ContrabandLevel { get; }
        internal bool IsContraband => ContrabandLevel > 0;
    }

    internal readonly struct ChipSpec
    {
        internal ChipSpec(string id, string targetAmmoId, string ingredientId, bool requiresMetalModule, int stockChance)
        {
            Id = id;
            TargetAmmoId = targetAmmoId;
            IngredientId = ingredientId;
            RequiresMetalModule = requiresMetalModule;
            StockChance = stockChance;
        }

        internal string Id { get; }
        internal string TargetAmmoId { get; }
        internal string IngredientId { get; }
        internal bool RequiresMetalModule { get; }
        internal int StockChance { get; }
    }

    internal static class AmmoItemIds
    {
        internal const string ManifestId = "nextopeningvisitors";
        internal const string Manufacturer = "spacer";
        internal const string MetalPrintingModuleTag = "Metal Printing Module";
        internal const string ScrapMetal = "scrap_metal";
        internal const string MetalIngot = "metal_ingot";
        internal const string PrinterPlastic = "printer_plastic";
        internal const string Gunpowder = "gunpowder";
        // Official shape sampling uses each cell's center pixel. The current 48x32
        // gunpowder icon is transparent at the top-left center, so occupancy is
        // locked to a full 3x2 instead of being derived from the sprite.
        internal const int GunpowderShapeWidth = 3;
        internal const int GunpowderShapeHeight = 2;
        internal static readonly byte[] GunpowderShapeCells = { 1, 1, 1, 1, 1, 1 };

        // New item, never official ammo_box. Occupancy is still locked in code
        // after SetSpriteAndShapeFromMod, even though all nine cell centers are opaque.
        internal const string AmmoCase = "ammo_case";
        internal const int AmmoCaseShapeWidth = 3;
        internal const int AmmoCaseShapeHeight = 3;
        internal static readonly byte[] AmmoCaseShapeCells = { 1, 1, 1, 1, 1, 1, 1, 1, 1 };
        internal const int AmmoCaseWindowWidth = 5;
        internal const int AmmoCaseWindowHeight = 3;
        internal const int AmmoCaseCapacity = AmmoCaseWindowWidth * AmmoCaseWindowHeight;
        internal const long AmmoCaseEmptyValue = 1L;
        internal const string AmmunitionTag = "AMMUNITION";
        internal const string OfficialAmmoBoxId = "ammo_box";

        internal const string NormalAmmo = "NORMAL_AMMO";
        internal const string ArmorPiercingAmmo = "ARMOR_PIERCING_AMMO";
        internal const string NonLethalAmmo = "NON_LETHAL_AMMO";

        internal const long CommonAmmoValue = 30L;
        internal const long ApAmmoValue = 36L;
        internal const long NonLethalAmmoValue = 24L;
        internal const long GunpowderValue = 20L;
        internal const long ChipValue = 250L;
        internal const int ChipWorkload = 35;
        internal const int ChipOutputCount = 15;
        internal const int ChipCaseOutputCount = 1;
        internal const string ChipOutputItemId = AmmoCase;
        internal const int CommonContraband = 1;
        internal const int ApContraband = 2;

        internal const int ChipStockChanceCommon = 25;
        internal const int ChipStockChanceAp = 20;
        internal const int ChipStockChanceNonLethal = 15;
        internal const int GunpowderRetiredSecondChance = 50;
        internal const int GunpowderScavRolls = 2;
        internal const int EvidenceAmmoLuck = 33;
        internal const int SecurityShotgunLuck = 55;
        internal const int SecurityShotgunCopies = 2;
        internal const int GunsmithCommonCopies = 4;
        internal const int GunsmithCommonChance = 50;
        internal const float ThiefGunpowderChance = 15f;

        internal const string RevolverAmmo = "revolver_ammo";
        internal const string RevolverAmmoAp = "revolver_ammo_p";
        internal const string RevolverAmmoNl = "revolver_ammo_nl";
        internal const string ShotgunAmmo = "shotgun_ammo";
        internal const string ShotgunAmmoAp = "shotgun_ammo_p";
        internal const string ShotgunAmmoNl = "shotgun_ammo_nl";

        internal static readonly AmmoSpec[] Ammo =
        {
            new AmmoSpec(RevolverAmmo, 45, NormalAmmo, CommonAmmoValue, CommonContraband),
            new AmmoSpec(RevolverAmmoAp, 45, ArmorPiercingAmmo, ApAmmoValue, ApContraband),
            new AmmoSpec(RevolverAmmoNl, 45, NonLethalAmmo, NonLethalAmmoValue, 0),
            new AmmoSpec(ShotgunAmmo, 12, NormalAmmo, CommonAmmoValue, CommonContraband),
            new AmmoSpec(ShotgunAmmoAp, 12, ArmorPiercingAmmo, ApAmmoValue, ApContraband),
            new AmmoSpec(ShotgunAmmoNl, 12, NonLethalAmmo, NonLethalAmmoValue, 0)
        };

        internal static readonly ChipSpec[] Chips =
        {
            new ChipSpec("printer_chip_22_ammo", "small_pistol_ammo", ScrapMetal, true, ChipStockChanceCommon),
            new ChipSpec("printer_chip_22_ammo_p", "small_pistol_ammo_p", MetalIngot, true, ChipStockChanceAp),
            new ChipSpec("printer_chip_22_ammo_nl", "small_pistol_ammo_nl", PrinterPlastic, false, ChipStockChanceNonLethal),
            new ChipSpec("printer_chip_10_ammo", "heavy_pistol_ammo", ScrapMetal, true, ChipStockChanceCommon),
            new ChipSpec("printer_chip_10_ammo_p", "heavy_pistol_ammo_p", MetalIngot, true, ChipStockChanceAp),
            new ChipSpec("printer_chip_10_ammo_nl", "heavy_pistol_ammo_nl", PrinterPlastic, false, ChipStockChanceNonLethal),
            new ChipSpec("printer_chip_45_ammo", RevolverAmmo, ScrapMetal, true, ChipStockChanceCommon),
            new ChipSpec("printer_chip_45_ammo_p", RevolverAmmoAp, MetalIngot, true, ChipStockChanceAp),
            new ChipSpec("printer_chip_45_ammo_nl", RevolverAmmoNl, PrinterPlastic, false, ChipStockChanceNonLethal),
            new ChipSpec("printer_chip_12_ammo", ShotgunAmmo, ScrapMetal, true, ChipStockChanceCommon),
            new ChipSpec("printer_chip_12_ammo_p", ShotgunAmmoAp, MetalIngot, true, ChipStockChanceAp),
            new ChipSpec("printer_chip_12_ammo_nl", ShotgunAmmoNl, PrinterPlastic, false, ChipStockChanceNonLethal)
        };

        internal static readonly string[] ShotgunAmmoIds = { ShotgunAmmo, ShotgunAmmoAp, ShotgunAmmoNl };
        internal static readonly string[] NewCommonAmmoIds = { RevolverAmmo, ShotgunAmmo };

        internal static string[] AllIds()
        {
            string[] ids = new string[Ammo.Length + Chips.Length + 2];
            for (int i = 0; i < Ammo.Length; i++)
                ids[i] = Ammo[i].Id;
            for (int i = 0; i < Chips.Length; i++)
                ids[Ammo.Length + i] = Chips[i].Id;
            ids[Ammo.Length + Chips.Length] = Gunpowder;
            ids[ids.Length - 1] = AmmoCase;
            return ids;
        }

        internal static bool TryGetChip(string id, out ChipSpec spec)
        {
            foreach (ChipSpec chip in Chips)
            {
                if (chip.Id == id)
                {
                    spec = chip;
                    return true;
                }
            }

            spec = default;
            return false;
        }

        // Chips still print the generic ammo_case item, but the printer UI must
        // not use that shared display name or every chip looks identical.
        internal static bool UsesQualifiedAmmoCaseTitle(string? chipId, string? targetItemId)
        {
            return targetItemId == AmmoCase && TryGetChip(chipId ?? "", out _);
        }

        internal static string? PrinterRecipeAmmoId(string? chipId)
        {
            return TryGetChip(chipId ?? "", out ChipSpec spec) ? spec.TargetAmmoId : null;
        }
    }
}
