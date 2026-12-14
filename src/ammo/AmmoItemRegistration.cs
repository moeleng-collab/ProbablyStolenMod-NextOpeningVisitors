using System;

namespace NextOpeningVisitors
{
    internal static class AmmoItemRegistration
    {
        private static readonly AmmoItemRegistrationCoordinator Coordinator = new AmmoItemRegistrationCoordinator();
        private static ModItemDirectory? _directory;

        internal static void EnsureDirectoryHook()
        {
            Coordinator.EnsureHooked(Subscribe);
        }

        internal static void Register()
        {
            Coordinator.Register(Subscribe, AddItems);
        }

        internal static void Unregister()
        {
            Coordinator.Unregister(RemoveItems);
        }

        internal static void Release()
        {
            Coordinator.Release(Unsubscribe, RemoveItems);
            _directory = null;
        }

        private static void Subscribe()
        {
            ModHook.OnModItemDirectoryInit += OnItemDirectoryInit;
        }

        private static void Unsubscribe()
        {
            ModHook.OnModItemDirectoryInit -= OnItemDirectoryInit;
        }

        private static void OnItemDirectoryInit(ModItemDirectory directory)
        {
            _directory = directory;
            Coordinator.OnDirectoryAvailable(AddItems, RemoveItems);
        }

        private static bool AddItems()
        {
            if (_directory == null) return false;

            foreach (AmmoSpec ammo in AmmoItemIds.Ammo)
            {
                AmmoSpec captured = ammo;
                Add(_directory, captured.Id, () => AmmoItemFactory.CreateAmmo(captured));
            }

            foreach (ChipSpec chip in AmmoItemIds.Chips)
            {
                ChipSpec captured = chip;
                Add(_directory, captured.Id, () => AmmoItemFactory.CreateChip(captured));
            }

            Add(_directory, AmmoItemIds.Gunpowder, AmmoItemFactory.CreateGunpowder);
            Add(_directory, AmmoItemIds.AmmoCase, AmmoItemFactory.CreateAmmoCase);
            bool manufacturing = FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing);
            NextOpeningVisitorsMod.Log?.Log(
                manufacturing
                    ? "Registered 6 ammo items, 12 printer chips (with recipes), gunpowder, and ammo_case."
                    : "Registered 6 ammo items, 12 printer chips (save-compat, no recipes), gunpowder, and ammo_case.");
            DebugLog.Log(
                manufacturing
                    ? "Ammo manufacturing on: printer recipes and stock hooks are active."
                    : "Ammo manufacturing off: item definitions kept for saves; printer recipes and stock hooks are idle.");
            return true;
        }

        private static void Add(ModItemDirectory directory, string id, Func<GameItem> factory)
        {
            if (!directory.Add(id, factory))
                NextOpeningVisitorsMod.Log?.Warning($"Could not register item '{id}' because the identifier is already present.");
        }

        private static void RemoveItems()
        {
            foreach (string id in AmmoItemIds.AllIds())
            {
                try
                {
                    _directory?.Remove(id);
                    DirectoryMaster.Remove<GameItem>(id);
                }
                catch (Exception exception)
                {
                    NextOpeningVisitorsMod.Log?.Warning($"Could not unregister item '{id}'. " + exception.Message);
                }
            }
        }
    }
}
