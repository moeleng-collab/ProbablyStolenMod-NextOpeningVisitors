from pathlib import Path
import subprocess

root = Path(__file__).resolve().parents[2]
project = Path(__file__).resolve().parent
tests = project / "tests"
dotnet = root / ".port-tools" / "dotnet" / "dotnet.exe"
csc = root / ".port-tools" / "dotnet" / "sdk" / "8.0.427" / "Roslyn" / "bincore" / "csc.dll"
refs = root / ".port-tools" / "dotnet" / "packs" / "Microsoft.NETCore.App.Ref" / "8.0.33" / "ref" / "net8.0"
output = tests / "RulesTests.dll"
args = [str(dotnet), str(csc), "-nologo", "-target:exe", "-langversion:latest", "-nullable:enable", f"-out:{output}", f"-reference:{root / 'Probably Stolen_Data' / 'Managed' / 'Assembly-CSharp.dll'}"]
args.extend(f"-reference:{path}" for path in refs.glob("*.dll"))
args.extend([
    str(project / "src" / "VisitorRules.cs"),
    str(project / "src" / "CooldownResetRules.cs"),
    str(project / "src" / "ModLocalization.cs"),
    str(project / "src" / "PhoneDialogueTextRules.cs"),
    str(project / "src" / "CrimeForecastModels.cs"),
    str(project / "src" / "CrimeForecastRules.cs"),
    str(project / "src" / "CrimeForecastCompatRules.cs"),
    str(project / "src" / "AutoEvidenceCallState.cs"),
    str(project / "src" / "CrimeForecastLocalization.cs"),
    str(project / "src" / "DemandHighlightRules.cs"),
    str(project / "src" / "DemandHighlightShapeRules.cs"),
    str(project / "src" / "AppraisalAssistantRules.cs"),
    str(project / "src" / "BerryAppraisalState.cs"),
    str(project / "src" / "FeatureSettingsState.cs"),
    str(project / "src" / "FeatureSettingsStore.cs"),
    str(project / "src" / "FeatureSettingsLocalization.cs"),
    str(project / "src" / "AssistantLocalization.cs"),
    str(project / "src" / "AssistantAppraisalLocalization.cs"),
    str(project / "src" / "NightOwlRules.cs"),
    str(project / "src" / "NightOwlLocalization.cs"),
    str(project / "src" / "ammo" / "AmmoItemIds.cs"),
    str(project / "src" / "ammo" / "AmmoManufacturingRules.cs"),
    str(project / "src" / "ammo" / "AmmoItemLocalization.cs"),
    str(project / "src" / "ammo" / "AmmoCaseRules.cs"),
    str(project / "src" / "OneClickStockingRules.cs"),
    str(project / "src" / "StockingSearchSettings.cs"),
    str(project / "src" / "StockingSearchLocalization.cs"),
    str(project / "src" / "TradeDealValueRules.cs"),
    str(project / "src" / "TradeTabletLocalization.cs"),
    str(project / "src" / "LockForSaleRules.cs"),
    str(project / "src" / "LockForSaleHookRules.cs"),
    str(project / "src" / "DropperMeasurementRules.cs"),
    str(project / "src" / "DropperMeasurementLocalization.cs"),
    str(project / "src" / "inventory" / "BackpackUpgradeRules.cs"),
    str(project / "src" / "inventory" / "BackpackUpgradeLocalization.cs"),
    str(project / "src" / "printer" / "PrinterChipConfigRules.cs"),
    str(project / "src" / "printer" / "PrinterChipConfigLocalization.cs"),
    str(project / "src" / "printer" / "PrinterChipConfigTabRules.cs"),
    str(project / "src" / "SelectiveAdsorbentRules.cs"),
    str(project / "src" / "SelectiveAdsorbentLocalization.cs"),
    str(project / "src" / "PitcherFilterSwapRules.cs"),
    str(project / "src" / "jars" / "LargeChemJarRules.cs"),
    str(project / "src" / "LockedCrateAutoUnlockRules.cs"),
    str(project / "src" / "CommissaryNightAccessRules.cs"),
    str(project / "src" / "UndergroundExchangeRules.cs"),
    str(project / "src" / "TrashSilhouetteOutlineRules.cs"),
    str(project / "src" / "DebugLogRules.cs"),
    str(project / "src" / "MakeshiftReactorRules.cs"),
    str(project / "src" / "MakeshiftReactorLocalization.cs"),
    str(project / "src" / "NutrifruitNudkaRules.cs"),
    str(project / "src" / "ChemicalReactionSpeedRules.cs"),
    str(project / "src" / "JacksonWednesdayExpansionRules.cs"),
    str(project / "src" / "SeedGeneEditorRules.cs"),
    str(project / "src" / "SeedGeneEditorLocalization.cs"),
    str(project / "src" / "CompactorFullPackAutoMoveRules.cs"),
    str(project / "src" / "AdvancedChemistRules.cs"),
    str(project / "src" / "AdvancedChemistLocalization.cs"),
    str(project / "src" / "ChemistryGuideTextRules.cs"),
    str(project / "src" / "ChemistryGuideLayoutRules.cs"),

    str(project / "src" / "jars" / "LargeChemJarLocalization.cs"),
    str(tests / "AmmoItemRulesTests.cs"),
    str(tests / "OneClickStockingRulesTests.cs"),
    str(tests / "LockForSaleRulesTests.cs"),
    str(tests / "DemandHighlightShapeTests.cs"),
    str(tests / "BackpackUpgradeRulesTests.cs"),
    str(tests / "DropperMeasurementRulesTests.cs"),
    str(tests / "PrinterChipConfigRulesTests.cs"),
    str(tests / "SelectiveAdsorbentRulesTests.cs"),
    str(tests / "PitcherFilterSwapRulesTests.cs"),
    str(tests / "LargeChemJarRulesTests.cs"),
    str(tests / "LockedCrateAutoUnlockRulesTests.cs"),
    str(tests / "CommissaryNightAccessRulesTests.cs"),
    str(tests / "UndergroundExchangeRulesTests.cs"),
    str(tests / "TrashSilhouetteOutlineRulesTests.cs"),
    str(tests / "DebugLogRulesTests.cs"),
    str(tests / "MakeshiftReactorRulesTests.cs"),
    str(tests / "NutrifruitNudkaRulesTests.cs"),
    str(tests / "ChemicalReactionSpeedRulesTests.cs"),
    str(tests / "JacksonWednesdayExpansionRulesTests.cs"),
    str(tests / "SeedGeneEditorRulesTests.cs"),
    str(tests / "CompactorFullPackAutoMoveRulesTests.cs"),
    str(tests / "AdvancedChemistRulesTests.cs"),
    str(tests / "ChemistryGuideTextRulesTests.cs"),
    str(tests / "ChemistryGuideLayoutRulesTests.cs"),
    str(tests / "CrimeForecastCompatRulesTests.cs"),
    str(tests / "RulesTests.cs"),
])
# Windows caps a process command line at 32767 characters; the reference pack has 260+ DLLs.
# Pass the compiler arguments through a csc response file instead.
response_file = tests / "RulesTests.rsp"
response_file.write_text(
    "\n".join('"' + a.replace('"', '\\"') + '"' for a in args[2:]),
    encoding="utf-8",
)
subprocess.run([args[0], args[1], "@" + str(response_file)], check=True, cwd=root)
subprocess.run([str(dotnet), str(output)], check=True, cwd=tests)
