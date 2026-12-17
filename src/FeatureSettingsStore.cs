using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal interface IGlobalFeatureStore
    {
        bool TryRead(string key, out bool value);
        void Write(string key, bool value);
    }

    internal sealed class MemoryFeatureStore : IGlobalFeatureStore
    {
        internal readonly Dictionary<string, bool> Values = new Dictionary<string, bool>();

        public bool TryRead(string key, out bool value)
        {
            return Values.TryGetValue(key, out value);
        }

        public void Write(string key, bool value)
        {
            Values[key] = value;
        }
    }

    internal static class GlobalFeatureSettings
    {
        internal static string Key(ModFeature feature)
        {
            if (feature == ModFeature.SelectiveContaminantAdsorbent)
                return "selectiveContaminantAdsorbent";
            if (feature == ModFeature.PitcherFilterSwap)
                return "pitcherFilterSwap";
            // v2: retired ammo manufacturing defaults off; ignore the old key so prior "true"
            // values do not keep the superseded printer-crafting path enabled after vanilla
            // Ammo Reloading Press shipped.
            if (feature == ModFeature.AmmoManufacturing)
                return "feature.AmmoManufacturing.v2";
            return "feature." + feature;
        }

        internal static bool DefaultEnabled(ModFeature feature)
        {
            return feature != ModFeature.AmmoManufacturing
                && feature != ModFeature.SeedGeneEditor;
        }

        internal static bool Read(IGlobalFeatureStore store, ModFeature feature)
        {
            if (store != null && store.TryRead(Key(feature), out bool value))
                return value;
            return DefaultEnabled(feature);
        }

        internal static void Write(IGlobalFeatureStore store, ModFeature feature, bool enabled)
        {
            store.Write(Key(feature), enabled);
        }

        internal static void WriteAll(IGlobalFeatureStore store, bool enabled)
        {
            foreach (ModFeature feature in FeatureCatalog.All)
                store.Write(Key(feature), enabled);
        }

        internal static FeatureSettingsState ToState(IGlobalFeatureStore store)
        {
            var state = new FeatureSettingsState();
            foreach (ModFeature feature in FeatureCatalog.All)
                state.Set(feature, Read(store, feature));
            return state;
        }
    }
}
