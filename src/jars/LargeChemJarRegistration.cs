using System;

namespace NextOpeningVisitors
{
    internal static class LargeChemJarRegistration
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
            foreach (string id in LargeChemJarRules.JarIds)
                Add(_directory, id, () => LargeChemJarAdapter.CreateItem(id));
            NextOpeningVisitorsMod.Log?.Log("Registered large jars of dream dust and caffeine tablets.");
            return true;
        }

        private static void Add(ModItemDirectory directory, string id, Func<GameItem> factory)
        {
            if (!directory.Add(id, factory))
                NextOpeningVisitorsMod.Log?.Warning("Could not register item '" + id + "' because the identifier is already present.");
        }

        private static void RemoveItems()
        {
            foreach (string id in LargeChemJarRules.JarIds)
            {
                try
                {
                    _directory?.Remove(id);
                    DirectoryMaster.Remove<GameItem>(id);
                }
                catch (Exception exception)
                {
                    NextOpeningVisitorsMod.Log?.Warning("Could not unregister item '" + id + "'. " + exception.Message);
                }
            }
        }
    }
}
