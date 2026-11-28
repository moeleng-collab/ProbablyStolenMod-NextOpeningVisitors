using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    [HarmonyPatch(typeof(GameItemElement), nameof(GameItemElement.Validate))]
    internal static class DemandHighlightValidatePatch
    {
        private static void Postfix(GameItemElement __instance)
        {
            try { DemandHighlightUI.Register(__instance); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not register an item highlight. " + exception.Message);
            }
        }
    }

    internal static class DemandHighlightUI
    {
        private static readonly Dictionary<GameItemElement, DemandHighlightFrame> Frames =
            new Dictionary<GameItemElement, DemandHighlightFrame>();
        private static readonly List<GameItemElement> PruneBuffer = new List<GameItemElement>();
        private static readonly List<GameItemElement> ScanBuffer = new List<GameItemElement>();
        private static readonly HashSet<GameInventory> RootSet = new HashSet<GameInventory>();
        private static readonly List<GameItem> OpenModdableGuns = new List<GameItem>();
        private static readonly HashSet<GameItem> OpenGunVisited = new HashSet<GameItem>();
        private static DemandHighlightHost? _host;
        private static bool _enabled;

        internal static void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            if (!enabled)
            {
                Shutdown();
                return;
            }
            EnsureHost();
        }

        internal static void Register(GameItemElement element)
        {
            if (!_enabled || element == null || element.middle == null || Frames.ContainsKey(element)) return;
            Frames.Add(element, new DemandHighlightFrame(element));
        }

        internal static void RefreshNow()
        {
            if (!_enabled) return;
            PruneDestroyed();

            PlayerStore? store = PlayerStore.Instance;
            EmporiumEntry? emporium = EmporiumEntry.Instance;
            if (store == null || emporium == null)
            {
                HideAll();
                return;
            }

            StoreClient? client = store.currentClientInstance?.GetClientBlueprint();
            bool inspection = client != null &&
                FeatureSettings.IsEnabled(ModFeature.SecurityInspectionHighlight) &&
                client.clientIntent == StoreClient.ClientIntent.INSPECTION;
            bool gunsmith = client != null &&
                FeatureSettings.IsEnabled(ModFeature.GunsmithHighlight) &&
                DemandHighlightRules.IsGunsmithOrder(
                    client.clientIntent == StoreClient.ClientIntent.GUNSMITH, client.gunOrderData != null);
            bool buying = client != null &&
                FeatureSettings.IsEnabled(ModFeature.CustomerDemandHighlight) && client.IsClientBuying();
            RefreshOpenModdableGuns(emporium);
            bool panelParts = DemandHighlightRules.ShouldHighlightOpenPanelParts(
                FeatureSettings.IsEnabled(ModFeature.GunsmithHighlight),
                inspection, gunsmith, OpenModdableGuns.Count > 0);
            if (!DemandHighlightRules.ShouldScanHighlights(
                true, inspection, gunsmith, buying,
                FeatureSettings.IsEnabled(ModFeature.GunsmithHighlight),
                OpenModdableGuns.Count > 0))
            {
                HideAll();
                return;
            }

            var levels = new Dictionary<GameItem, DemandHighlightLevel>();
            var visited = new HashSet<GameItem>();
            RootSet.Clear();
            AddRoot(emporium.invElement, inspection, true);
            AddRoot(emporium.frontInvinvElement, inspection, true);
            AddRoot(emporium.backInvinvElement, inspection, true);
            AddRoot(emporium.showcaseElement, inspection, true);
            AddRoot(emporium.hiddenElement, inspection, true);
            if (inspection && DemandHighlightRules.ShouldInspectTrash(true, client!.isLazyInspector))
                AddRoot(emporium.trashInvElement, true, true);
            AddRoot(emporium.backInvinvElementCounter, inspection, false);
            AddRoot(emporium.bazarLeftinvElement, inspection, false);
            AddRoot(emporium.soldElement, inspection, false);

            foreach (GameInventory root in RootSet)
            {
                if (root == null || root.childItems == null) continue;
                if (inspection && root == emporium.hiddenElement &&
                    (StorePoster.Instance == null || !StorePoster.Instance.isPulled)) continue;
                foreach (GameItem item in root.childItems)
                    EvaluateTree(item, client, inspection, gunsmith, buying, panelParts, 0, visited, levels);
            }

            if (DemandHighlightRules.ShouldUseGunsmithItemScanRange(gunsmith, panelParts))
            {
                // Printed guns can remain in a machine output inventory outside the shop roots.
                ScanBuffer.Clear();
                foreach (GameItemElement element in Frames.Keys)
                    if (element != null && !visited.Contains(element)) ScanBuffer.Add(element);
                foreach (GameItemElement element in ScanBuffer)
                {
                    if (element == null || visited.Contains(element) || !GeneralHelper.IsItemOwned(element)) continue;
                    EvaluateTree(element, client, false, gunsmith, buying, panelParts, 0, visited, levels);
                }
                ScanBuffer.Clear();
            }

            foreach (KeyValuePair<GameItemElement, DemandHighlightFrame> pair in Frames)
            {
                DemandHighlightLevel level = DemandHighlightLevel.None;
                if (pair.Key != null) levels.TryGetValue(pair.Key, out level);
                pair.Value.Apply(level);
            }
        }

        private static void AddRoot(GameInventory? root, bool inspection, bool nativeInspectionRoot)
        {
            if (root != null && (!inspection || nativeInspectionRoot)) RootSet.Add(root);
        }

        private static DemandHighlightLevel EvaluateTree(GameItem? item, StoreClient? client, bool inspection, bool gunsmith,
            bool buying, bool panelParts, int depth, HashSet<GameItem> visited,
            Dictionary<GameItem, DemandHighlightLevel> levels)
        {
            if (item == null || depth > DemandHighlightRules.MaximumDepth || !visited.Add(item))
                return DemandHighlightLevel.None;

            bool behindLock = item.IsTag("ITEM_BEHIND_LOCK_TAG");
            bool blocksSearch = inspection && ContrabandHelper.IsBlockSearchContainer(item);
            if (behindLock || blocksSearch || item.unitCount <= 0)
            {
                levels[item] = DemandHighlightLevel.None;
                return DemandHighlightLevel.None;
            }

            bool matches;
            if (inspection)
                matches = IsInspectable(item);
            else
            {
                matches = false;
                if (gunsmith && client != null) matches = IsGunsmithDemand(client, item);
                if (buying && client != null)
                    matches = DemandHighlightRules.UnionBuyingWithPanel(
                        matches, client.IsClientBuyingThisItem(item, true));
                if (panelParts)
                    matches = DemandHighlightRules.UnionBuyingWithPanel(matches, IsOpenPanelInstallablePart(item));
            }
            DemandHighlightLevel result = DemandHighlightRules.Classify(matches,
                StolenHelper.IsStolenItem(item), ContrabandHelper.IsContraband(item));

            bool lockedContainer = LockHelper.IsCurrentlyLocked(item);
            if (DemandHighlightRules.CanDescend(inspection, behindLock, lockedContainer, blocksSearch))
            {
                foreach (GameItem child in GraphUtils.FindChildrenType<GameItem>(item))
                    result = DemandHighlightRules.Merge(result,
                        EvaluateTree(child, client, inspection, gunsmith, buying, panelParts, depth + 1, visited, levels));
            }

            levels[item] = result;
            if (item is GameItemElement element) Register(element);
            return result;
        }

        private static bool IsGunsmithDemand(StoreClient client, GameItem item)
        {
            return IsGunsmithWeapon(client, item) || IsGunsmithPart(client, item);
        }

        private static bool IsGunsmithWeapon(StoreClient client, GameItem item)
        {
            GunOrderData? order = client.gunOrderData;
            if (order == null || order.isServiceOrder || !item.IsTag("ADV_GUN_TAG")) return false;
            bool caliberAccepted = true;
            if (order.mandatoryRequirements != null)
            {
                foreach (GunOrderRequirement requirement in order.mandatoryRequirements)
                {
                    if (requirement != null && requirement.isCaliber && !requirement.IsMet(item))
                    {
                        caliberAccepted = false;
                        break;
                    }
                }
            }
            return DemandHighlightRules.MatchesGunsmithWeapon(false, true, caliberAccepted);
        }

        private static bool IsGunsmithPart(StoreClient client, GameItem item)
        {
            GunOrderData? order = client.gunOrderData;
            if (order == null || !item.IsTag("WEAPON_MOD_TAG")) return false;
            GameItem? orderGun = GunOrderData.ResolveOrderGun();
            bool installed = IsInstalledOnGun(item, orderGun);
            bool compatible = CanOfficiallyInstall(orderGun, item);
            bool anyMandatoryUnmet = HasUnmetMandatory(order, orderGun);
            bool matchesMandatory = MatchesAnyRequirement(item, order.mandatoryRequirements, orderGun);
            return DemandHighlightRules.ShouldHighlightGunsmithPart(
                true, orderGun != null, compatible, installed, anyMandatoryUnmet, matchesMandatory);
        }

        private static bool HasUnmetMandatory(GunOrderData order, GameItem? orderGun)
        {
            if (order.mandatoryRequirements == null) return false;
            foreach (GunOrderRequirement requirement in order.mandatoryRequirements)
            {
                if (requirement == null) continue;
                bool requirementMet = orderGun != null && requirement.IsMet(orderGun);
                if (DemandHighlightRules.IsGunsmithRequirementPending(requirementMet)) return true;
            }
            return false;
        }

        private static bool IsOpenModdableGun(GameItem? item)
        {
            if (item == null || !item.IsTag("ADV_GUN_TAG") || !item.IsGameItemType("MODDABLE")) return false;
            PixelWindow? window = item.contentWindow;
            return window != null && window.IsVisible();
        }

        private static void RefreshOpenModdableGuns(EmporiumEntry emporium)
        {
            OpenModdableGuns.Clear();
            OpenGunVisited.Clear();
            foreach (GameItemElement element in Frames.Keys)
                CollectOpenModdableGun(element);
            CollectOpenFromInventory(emporium.invElement, 0);
            CollectOpenFromInventory(emporium.frontInvinvElement, 0);
            CollectOpenFromInventory(emporium.backInvinvElement, 0);
            CollectOpenFromInventory(emporium.showcaseElement, 0);
            CollectOpenFromInventory(emporium.hiddenElement, 0);
            CollectOpenFromInventory(emporium.backInvinvElementCounter, 0);
            CollectOpenFromInventory(emporium.bazarLeftinvElement, 0);
            CollectOpenFromInventory(emporium.soldElement, 0);
            OpenGunVisited.Clear();
        }

        private static void CollectOpenFromInventory(GameInventory? root, int depth)
        {
            if (root == null || root.childItems == null) return;
            foreach (GameItem item in root.childItems)
                CollectOpenModdableTree(item, depth);
        }

        private static void CollectOpenModdableTree(GameItem? item, int depth)
        {
            if (item == null || depth > DemandHighlightRules.MaximumDepth || !OpenGunVisited.Add(item)) return;
            CollectOpenModdableGun(item);
            foreach (GameItem child in GraphUtils.FindChildrenType<GameItem>(item))
                CollectOpenModdableTree(child, depth + 1);
        }

        private static void CollectOpenModdableGun(GameItem? item)
        {
            if (!IsOpenModdableGun(item) || item == null || OpenModdableGuns.Contains(item)) return;
            OpenModdableGuns.Add(item);
        }

        private static bool IsInstalledOnGun(GameItem part, GameItem? gun)
        {
            if (gun == null || part == null) return false;
            GameItem? parent = GraphUtils.FindParentType<GameItem>(part);
            return parent == gun;
        }

        private static bool CanOfficiallyInstall(GameItem? gun, GameItem part)
        {
            if (gun == null || part == null) return false;
            return gun.TryFindOneValidInventorySlot(part) != null;
        }

        private static bool IsOpenPanelInstallablePart(GameItem item)
        {
            if (!item.IsTag("WEAPON_MOD_TAG")) return false;
            bool installed = false;
            bool installable = false;
            foreach (GameItem gun in OpenModdableGuns)
            {
                if (IsInstalledOnGun(item, gun)) installed = true;
                else if (CanOfficiallyInstall(gun, item)) installable = true;
            }
            return DemandHighlightRules.MatchesOpenPanelPart(true, installed, installable);
        }

        private static bool MatchesAnyRequirement(GameItem item, List<GunOrderRequirement>? requirements,
            GameItem? orderGun)
        {
            if (requirements == null) return false;
            foreach (GunOrderRequirement requirement in requirements)
            {
                if (requirement == null) continue;
                bool requirementMet = orderGun != null && requirement.IsMet(orderGun);
                if (!DemandHighlightRules.IsGunsmithRequirementPending(requirementMet)) continue;
                if (MatchesRequirement(item, requirement)) return true;
            }
            return false;
        }

        private static bool MatchesRequirement(GameItem item, GunOrderRequirement requirement)
        {
            if (requirement.id == "GUN_SIZE_TAG")
                return DemandHighlightRules.MatchesGunsmithSizePart(true, requirement.isMustBeLargerThan);
            if (requirement.id == "GUN_SUPPRESSED_TAG")
            {
                int level = item.IsGameItemType("MAKESHIFT") ? 1 : 2;
                return DemandHighlightRules.MatchesGunsmithSuppressor(true,
                    item.IsTag("MOD_SUPPRESSOR_TAG"), level, requirement.value);
            }
            if (!TryGetPartStatTags(requirement.id, out string percentTag, out string flatTag)) return false;
            int percent = item.GetTagReadonly(percentTag).GetInt();
            int flat = item.GetTagReadonly(flatTag).GetInt();
            return DemandHighlightRules.MatchesGunsmithStatPart(true,
                requirement.isMustBeLargerThan, percent, flat);
        }

        private static bool TryGetPartStatTags(string requirementId, out string percentTag, out string flatTag)
        {
            switch (requirementId)
            {
                case "GUN_CURRENT_FIREPOWER_TAG":
                    percentTag = "GUN_FIREPOWER_TAG";
                    flatTag = "MOD_BASE_FIREPOWER_TAG";
                    return true;
                case "GUN_CURRENT_STYLE_TAG":
                    percentTag = "GUN_STYLE_TAG";
                    flatTag = "MOD_BASE_STYLE_TAG";
                    return true;
                case "GUN_CURRENT_RELIABILITY_TAG":
                    percentTag = "GUN_RELIABILITY_TAG";
                    flatTag = "MOD_BASE_RELIABILITY_TAG";
                    return true;
                case "GUN_CURRENT_RECOIL_TAG":
                    percentTag = "GUN_RECOIL_TAG";
                    flatTag = "MOD_BASE_RECOIL_TAG";
                    return true;
                case "GUN_CURRENT_ERGONOMICS_TAG":
                    percentTag = "GUN_ERGONOMICS_TAG";
                    flatTag = "MOD_BASE_ERGONOMICS_TAG";
                    return true;
                case "GUN_CURRENT_ACCURACY_TAG":
                    percentTag = "GUN_ACCURACY_TAG";
                    flatTag = "MOD_BASE_ACCURACY_TAG";
                    return true;
                default:
                    percentTag = "";
                    flatTag = "";
                    return false;
            }
        }

        private static bool IsInspectable(GameItem item)
        {
            // Same read-only tag checks as 0.46D InspectItem, without its per-refresh Debug.Log.
            if (item.IsTag("ITEM_BEHIND_LOCK_TAG") || item.IsTag("ITEM_HIDDEN_TAG") || item.IsTag("LOCKED_TAG"))
                return false;
            bool stolen = item.IsTag("STOLEN_TAG");
            bool contraband = item.IsTag("CONTRABAND_ITEM_TAG");
            if (!stolen && !contraband) return false;
            return stolen || item.GetTagReadonly("CONTRABAND_LEVEL").GetString() != "CONTRABAND_LEVEL_NONE";
        }

        private static void EnsureHost()
        {
            if (_host != null) return;
            var hostObject = new GameObject("NextOpeningVisitors.DemandHighlightHost");
            UnityEngine.Object.DontDestroyOnLoad(hostObject);
            _host = hostObject.AddComponent<DemandHighlightHost>();
        }

        private static void PruneDestroyed()
        {
            PruneBuffer.Clear();
            foreach (KeyValuePair<GameItemElement, DemandHighlightFrame> pair in Frames)
            {
                if (pair.Key == null || pair.Key.IsDestroyed())
                {
                    pair.Value.Destroy();
                    PruneBuffer.Add(pair.Key!);
                }
            }
            foreach (GameItemElement element in PruneBuffer) Frames.Remove(element);
            PruneBuffer.Clear();
        }

        private static void HideAll()
        {
            foreach (DemandHighlightFrame frame in Frames.Values) frame.Apply(DemandHighlightLevel.None);
        }

        private static void Shutdown()
        {
            if (_host != null) UnityEngine.Object.Destroy(_host.gameObject);
            _host = null;
            foreach (DemandHighlightFrame frame in Frames.Values) frame.Destroy();
            Frames.Clear();
            RootSet.Clear();
            OpenModdableGuns.Clear();
            OpenGunVisited.Clear();
            PruneBuffer.Clear();
            ScanBuffer.Clear();
        }
    }

    internal sealed class DemandHighlightHost : MonoBehaviour
    {
        private float _timer = 0.25f;
        private string? _lastErrorSignature;
        private int _suppressedRepeats;

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < 0.25f) return;
            _timer = 0f;
            try
            {
                DemandHighlightUI.RefreshNow();
                if (_lastErrorSignature != null)
                {
                    NextOpeningVisitorsMod.Log?.Log("Item highlight refresh recovered. Suppressed identical errors: " +
                        _suppressedRepeats + ".");
                    _lastErrorSignature = null;
                    _suppressedRepeats = 0;
                }
            }
            catch (Exception exception)
            {
                string signature = exception.GetType().FullName + "|" + exception.StackTrace;
                if (signature == _lastErrorSignature)
                {
                    _suppressedRepeats++;
                    return;
                }
                _lastErrorSignature = signature;
                _suppressedRepeats = 0;
                NextOpeningVisitorsMod.Log?.Warning("Could not refresh item highlights. " +
                    "Identical errors will be suppressed until recovery or a stack change.\n" + exception);
            }
        }
    }

    internal sealed class DemandHighlightFrame
    {
        private readonly GameItemElement _element;
        private readonly List<TreeNodeRender> _real = new List<TreeNodeRender>();
        private readonly List<TreeNodeRender> _fake = new List<TreeNodeRender>();

        internal DemandHighlightFrame(GameItemElement element)
        {
            _element = element;
        }

        internal void Apply(DemandHighlightLevel level)
        {
            if (_element == null || _element.middle == null) return;

            var settings = UISettings.current;
            Color color = GetColor(level);
            float thickness = settings == null ? 1f : DemandHighlightRules.BorderWidth(settings.gridSize);
            bool visible = settings != null && level != DemandHighlightLevel.None && _element.unitCount > 0;
            bool fakeVisible = visible && _element.fakeBackground != null &&
                _element.fakeBackground.image != null && _element.fakeBackground.image.enabled;

            List<HighlightEdge> edges = visible
                ? ReadExternalEdges(_element)
                : new List<HighlightEdge>();
            if (edges.Count == 0) visible = false;

            if (visible)
            {
                if (_element.middle == null || _element.fakeMiddle == null) return;
                EnsurePool(_real, _element.middle, edges.Count);
                EnsurePool(_fake, _element.fakeMiddle, edges.Count);
            }

            int gridSize = settings == null ? 0 : settings.gridSize;
            ApplyPool(_real, edges, gridSize, thickness, color, visible);
            ApplyPool(_fake, edges, gridSize, thickness, color, visible && fakeVisible);
        }

        private static List<HighlightEdge> ReadExternalEdges(GameItemElement element)
        {
            GridShape? shape = element.modifiedShape ?? element.shape;
            if (shape == null) return new List<HighlightEdge>();
            int width = shape.maxX - shape.minX + 1;
            int height = shape.maxY - shape.minY + 1;
            if (width <= 0 || height <= 0) return new List<HighlightEdge>();
            byte[] data = new byte[width * height];
            int minX = shape.minX;
            int minY = shape.minY;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    data[y * width + x] = shape.Get(minX + x, minY + y);
                }
            }
            return DemandHighlightShapeRules.ExternalEdges(width, height, data);
        }

        private static void EnsurePool(List<TreeNodeRender> pool, TreeNodeRender parent, int needed)
        {
            while (pool.Count < needed)
                pool.Add(CreateEdgeNode(parent, pool.Count));
        }

        private static TreeNodeRender CreateEdgeNode(TreeNodeRender parent, int index)
        {
            TreeNodeRender node = TreeNodeRender.Instantiate().SetParent(parent);
            node.gameObject.name = "NextOpeningVisitors.DemandHighlight." + index;
            node.image.sprite = null;
            node.image.raycastTarget = false;
            node.image.enabled = false;
            RectTransform rect = node.rectTransform;
            // Same local space as official pin overlays on middle / fakeMiddle.
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.SetAsLastSibling();
            return node;
        }

        private static void ApplyPool(List<TreeNodeRender> pool, List<HighlightEdge> edges,
            int gridSize, float thickness, Color color, bool visible)
        {
            int shown = visible ? edges.Count : 0;
            for (int i = 0; i < pool.Count; i++)
            {
                TreeNodeRender node = pool[i];
                if (node == null || node.image == null || node.rectTransform == null) continue;
                if (i >= shown)
                {
                    node.image.enabled = false;
                    continue;
                }
                PlaceEdge(node, edges[i], gridSize, thickness, color);
            }
        }

        private static void PlaceEdge(TreeNodeRender node, HighlightEdge edge, int gridSize, float thickness, Color color)
        {
            float cell = gridSize;
            float t = thickness;
            if (t < 1f) t = 1f;
            if (t > cell) t = cell;
            float inset = t * 2f < cell ? t : 0f;
            float px = edge.X * cell;
            float py = -edge.Y * cell;
            RectTransform rect = node.rectTransform;
            switch (edge.Side)
            {
                case HighlightEdgeSide.Top:
                    rect.anchoredPosition = new Vector2(px, py);
                    rect.sizeDelta = new Vector2(cell, t);
                    break;
                case HighlightEdgeSide.Bottom:
                    rect.anchoredPosition = new Vector2(px, py - cell + t);
                    rect.sizeDelta = new Vector2(cell, t);
                    break;
                case HighlightEdgeSide.Left:
                    rect.anchoredPosition = new Vector2(px, py - inset);
                    rect.sizeDelta = new Vector2(t, cell - 2f * inset);
                    break;
                default:
                    rect.anchoredPosition = new Vector2(px + cell - t, py - inset);
                    rect.sizeDelta = new Vector2(t, cell - 2f * inset);
                    break;
            }
            rect.SetAsLastSibling();
            node.image.color = color;
            node.image.enabled = true;
        }

        private static Color GetColor(DemandHighlightLevel level)
        {
            switch (level)
            {
                case DemandHighlightLevel.Contraband: return new Color32(238, 74, 74, 245);
                case DemandHighlightLevel.Stolen: return new Color32(245, 184, 65, 245);
                case DemandHighlightLevel.Demand: return new Color32(70, 220, 110, 245);
                default: return Color.clear;
            }
        }

        internal void Destroy()
        {
            DestroyNodes(_real);
            DestroyNodes(_fake);
        }

        private static void DestroyNodes(List<TreeNodeRender> nodes)
        {
            foreach (TreeNodeRender node in nodes)
                if (node != null) UnityEngine.Object.Destroy(node.gameObject);
            nodes.Clear();
        }
    }
}
