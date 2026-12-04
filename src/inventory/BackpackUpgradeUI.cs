using System;

namespace NextOpeningVisitors
{
    internal static class BackpackUpgradeUI
    {
        private static bool _registered;

        internal static void Register()
        {
            if (_registered) return;
            ModHook.OnCreateTooltipLate += CreateTooltip;
            _registered = true;
        }

        internal static void Unregister()
        {
            if (!_registered) return;
            ModHook.OnCreateTooltipLate -= CreateTooltip;
            _registered = false;
        }

        private static void CreateTooltip(RichTextBuilder builder, GameItem item)
        {
            if (builder == null || item == null) return;
            if (!BackpackUpgradeRules.ShouldShowUpgradeInfo(
                    FeatureSettings.IsEnabled(ModFeature.BackpackUpgrade),
                    BackpackUpgradeRules.IsSupported(item.identifier))) return;
            try
            {
                string locale = BackpackUpgradeLocalization.CurrentLocale();
                int level = BackpackUpgradeAdapter.GetLevel(item);
                BackpackSize current = BackpackUpgradeRules.GetSize(item.identifier, level);
                builder.AddLine(BackpackUpgradeLocalization.SizeCurrent(locale, level, current),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
                builder.AddLine(BackpackUpgradeLocalization.SizeIngotHint(locale),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightGray);
                if (BackpackUpgradeRules.TryGetNextSize(item.identifier, level,
                        out _, out BackpackSize next, out int added))
                {
                    builder.AddLine(BackpackUpgradeLocalization.SizeNext(locale, next, added),
                        ignoreEmpty: true, RenderHandler.ColorPalette.LightGray);
                }
                else
                {
                    builder.AddLine(BackpackUpgradeLocalization.SizeMax(locale),
                        ignoreEmpty: true, RenderHandler.ColorPalette.LightGray);
                }

                int pages = BackpackUpgradeAdapter.GetPages(item);
                builder.AddLine(BackpackUpgradeLocalization.PagesCurrent(locale, pages),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
                builder.AddLine(pages < BackpackUpgradeRules.MaxPages
                        ? BackpackUpgradeLocalization.PagesNext(locale)
                        : BackpackUpgradeLocalization.PagesMax(locale),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightGray);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    $"Could not create backpack upgrade tooltip for '{item.identifier}' ({item.uniqueId}). " + exception.Message);
            }
        }
    }
}
