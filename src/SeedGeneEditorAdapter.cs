namespace NextOpeningVisitors
{
    /// <summary>
    /// Feature toggle bridge and double-click entry for the seed gene editor.
    /// </summary>
    internal static class SeedGeneEditorAdapter
    {
        internal static void Apply(bool enabled)
        {
            SeedGeneEditorUI.SetEnabled(enabled);
            DebugLog.Log(() => "[SeedGeneEditor] Apply enabled=" + enabled);
        }

        internal static bool TryHandleDoubleClick(GameItem item)
        {
            if (!SeedGeneEditorUI.MayEdit(item))
                return false;
            SeedGeneEditorUI.Open(item);
            return true;
        }
    }
}
