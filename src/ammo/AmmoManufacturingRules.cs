using System;

namespace NextOpeningVisitors
{
    internal static class AmmoManufacturingRules
    {
        internal const ModFeature Feature = ModFeature.AmmoManufacturing;
        internal const int FeatureId = 15;

        internal static bool ShouldRegisterItems(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static bool ShouldRunPrinterAndStockHooks(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static void ApplyRegistration(bool featureEnabled, Action register, Action unregister)
        {
            if (ShouldRegisterItems(featureEnabled)) register();
            else unregister();
        }
    }

    internal sealed class AmmoItemRegistrationCoordinator
    {
        private bool _hooked;
        private bool _wantRegistered;
        private bool _itemsRegistered;

        internal bool Hooked => _hooked;
        internal bool WantRegistered => _wantRegistered;
        internal bool ItemsRegistered => _itemsRegistered;

        internal void EnsureHooked(Action subscribe)
        {
            if (_hooked) return;
            subscribe();
            _hooked = true;
        }

        internal void Register(Action subscribe, Func<bool> addItems)
        {
            _wantRegistered = true;
            EnsureHooked(subscribe);
            TryAdd(addItems);
        }

        internal void Unregister(Action removeItems)
        {
            _wantRegistered = false;
            TryRemove(removeItems);
        }

        internal void Release(Action unsubscribe, Action removeItems)
        {
            _wantRegistered = false;
            TryRemove(removeItems);
            if (!_hooked) return;
            unsubscribe();
            _hooked = false;
        }

        internal void OnDirectoryAvailable(Func<bool> addItems, Action removeItems)
        {
            _itemsRegistered = false;
            if (_wantRegistered) TryAdd(addItems);
            else TryRemove(removeItems);
        }

        private void TryAdd(Func<bool> addItems)
        {
            if (_itemsRegistered) return;
            if (addItems()) _itemsRegistered = true;
        }

        private void TryRemove(Action removeItems)
        {
            if (!_itemsRegistered) return;
            removeItems();
            _itemsRegistered = false;
        }
    }
}
