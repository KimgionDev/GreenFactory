using System.IO;
using System.Linq;
using GreenFactory.Components;
using GreenFactory.Domain;
using UnityEditor;
using UnityEngine;

namespace GreenFactory.Editor
{
    public static class ConveyorPrefabsCreator
    {
        private const string PrefabsFolder = "Assets/Prefabs/Conveyor";
        private const string BinLayerName = "Bin";

        [MenuItem("GreenFactory/Setup/Create Conveyor Prefabs Only")]
        public static void CreatePrefabsOnly()
        {
            Directory.CreateDirectory(PrefabsFolder);

            CreateLanePrefab(
                "MainConveyorLane.prefab",
                "Assets/Art/Sprites/Conveyors/2_4_main_conveyor.png",
                sortingOrder: -5);

            CreateLanePrefab(
                "SubConveyorLane.prefab",
                "Assets/Art/Sprites/Conveyors/2_5_sub_conveyor.png",
                sortingOrder: -4);

            CreateDispenserPrefab();
            CreateDisposalPitPrefab();

            CreateBinPrefab("Bin_Organic.prefab", TrashCategory.Organic, "Assets/Art/Sprites/Bins/4_1_organic_bin.png");
            CreateBinPrefab("Bin_Recyclable.prefab", TrashCategory.Recyclable, "Assets/Art/Sprites/Bins/4_2_recyclable_bin.png");
            CreateBinPrefab("Bin_Hazardous.prefab", TrashCategory.Hazardous, "Assets/Art/Sprites/Bins/4_3_hazardous_bin.png");

            CreateRobotArmPrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ConveyorPrefabsCreator] Created/updated conveyor prefabs in Assets/Prefabs/Conveyor/.");
        }

        private static void CreateLanePrefab(string fileName, string spritePath, int sortingOrder)
        {
            var root = new GameObject(Path.GetFileNameWithoutExtension(fileName));

            SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = LoadFirstSprite(spritePath);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(13f, 1.2f);
            sr.sortingOrder = sortingOrder;

            var start = new GameObject("StartPoint");
            start.transform.SetParent(root.transform, false);
            start.transform.localPosition = new Vector3(-6.5f, 0f, 0f);

            var end = new GameObject("EndPoint");
            end.transform.SetParent(root.transform, false);
            end.transform.localPosition = new Vector3(6.5f, 0f, 0f);

            ConveyorLaneView lane = root.AddComponent<ConveyorLaneView>();
            SetPrivateField(lane, "_startPoint", start.transform);
            SetPrivateField(lane, "_endPoint", end.transform);
            SetPrivateField(lane, "_beltRenderer", sr);

            SaveAndDestroy(root, Path.Combine(PrefabsFolder, fileName));
        }

        private static void CreateDispenserPrefab()
        {
            var root = new GameObject("Dispenser");
            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);

            DispenserView dispenser = root.AddComponent<DispenserView>();
            SetPrivateField(dispenser, "_visualRoot", visual.transform);

            SaveAndDestroy(root, Path.Combine(PrefabsFolder, "Dispenser.prefab"));
        }

        private static void CreateDisposalPitPrefab()
        {
            var root = new GameObject("DisposalPit");

            SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = LoadFirstSprite("Assets/Art/Sprites/Machines/2_6_disposal_pit.png");
            sr.sortingOrder = -3;

            var pitPoint = new GameObject("PitPoint");
            pitPoint.transform.SetParent(root.transform, false);

            DisposalPitView pit = root.AddComponent<DisposalPitView>();
            SetPrivateField(pit, "_pitPoint", pitPoint.transform);

            SaveAndDestroy(root, Path.Combine(PrefabsFolder, "DisposalPit.prefab"));
        }

        private static void CreateBinPrefab(string fileName, TrashCategory category, string spritePath)
        {
            var root = new GameObject(Path.GetFileNameWithoutExtension(fileName));
            int binLayer = LayerMask.NameToLayer(BinLayerName);
            if (binLayer != -1)
            {
                root.layer = binLayer;
            }

            BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(2.0f, 2.0f);

            Sprite[] binFrames = LoadAllSpritesSorted(spritePath);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            SpriteRenderer visualSr = visual.AddComponent<SpriteRenderer>();
            visualSr.sprite = binFrames.Length > 0 ? binFrames[0] : null;
            visualSr.sortingOrder = 2;

            var hoverHighlight = new GameObject("HoverHighlight");
            hoverHighlight.transform.SetParent(root.transform, false);
            SpriteRenderer hoverSr = hoverHighlight.AddComponent<SpriteRenderer>();
            hoverSr.sprite = LoadFirstSprite("Assets/Art/Sprites/VFX/Common/vfx_glow.png");
            hoverSr.color = new Color(1f, 0.95f, 0.5f, 0.45f);
            hoverSr.sortingOrder = 1;
            hoverHighlight.SetActive(false);

            var warningBadge = new GameObject("WarningBadge");
            warningBadge.transform.SetParent(root.transform, false);
            warningBadge.transform.localPosition = new Vector3(0.65f, 0.75f, 0f);
            SpriteRenderer warningSr = warningBadge.AddComponent<SpriteRenderer>();
            warningSr.sprite = LoadFirstSprite("Assets/Art/Sprites/VFX/Common/vfx_ring.png");
            warningSr.color = new Color(1f, 0.8f, 0.1f, 1f);
            warningSr.sortingOrder = 4;
            warningBadge.SetActive(false);

            var fullBadge = new GameObject("FullBadge");
            fullBadge.transform.SetParent(root.transform, false);
            fullBadge.transform.localPosition = new Vector3(0.65f, 0.75f, 0f);
            SpriteRenderer fullSr = fullBadge.AddComponent<SpriteRenderer>();
            fullSr.sprite = LoadFirstSprite("Assets/Art/Sprites/VFX/Common/vfx_ring.png");
            fullSr.color = new Color(1f, 0.25f, 0.2f, 1f);
            fullSr.sortingOrder = 4;
            fullBadge.SetActive(false);

            BinView bin = root.AddComponent<BinView>();
            SetPrivateField(bin, "_category", category);
            SetPrivateField(bin, "_collider", collider);
            SetPrivateField(bin, "_visualRoot", visual.transform);
            SetPrivateField(bin, "_visualRenderer", visualSr);
            SetPrivateField(bin, "_hoverHighlight", hoverHighlight);
            SetPrivateField(bin, "_warningBadge", warningBadge);
            SetPrivateField(bin, "_fullBadge", fullBadge);
            SetPrivateField(bin, "_frames", binFrames);

            SaveAndDestroy(root, Path.Combine(PrefabsFolder, fileName));
        }

        private static void CreateRobotArmPrefab()
        {
            var root = new GameObject("RobotArm");

            var rail = new GameObject("Rail");
            rail.transform.SetParent(root.transform, false);
            SpriteRenderer railSr = rail.AddComponent<SpriteRenderer>();
            railSr.sprite = LoadFirstSprite("Assets/Art/Sprites/Characters/robot_arm_rail.png");
            railSr.drawMode = SpriteDrawMode.Tiled;
            railSr.size = new Vector2(12f, 0.5f);
            railSr.sortingOrder = 105;

            var carriage = new GameObject("Carriage");
            carriage.transform.SetParent(root.transform, false);
            SpriteRenderer carriageSr = carriage.AddComponent<SpriteRenderer>();
            carriageSr.sprite = LoadFirstSprite("Assets/Art/Sprites/Characters/robot_arm_carriage.png");
            carriageSr.sortingOrder = 108;

            var segment = new GameObject("ArmSegment");
            segment.transform.SetParent(root.transform, false);
            SpriteRenderer segmentSr = segment.AddComponent<SpriteRenderer>();
            segmentSr.sprite = LoadFirstSprite("Assets/Art/Sprites/Characters/1_4_arm_segment.png");
            segmentSr.sortingOrder = 106;

            Sprite[] clawFrames = LoadAllSpritesSorted("Assets/Art/Sprites/Characters/1_3_robot_arm_claw.png");
            var claw = new GameObject("Claw");
            claw.transform.SetParent(root.transform, false);
            SpriteRenderer clawSr = claw.AddComponent<SpriteRenderer>();
            clawSr.sprite = clawFrames.Length > 0 ? clawFrames[0] : null;
            clawSr.sortingOrder = 110;

            RobotArmView arm = root.AddComponent<RobotArmView>();
            SetPrivateField(arm, "_railTransform", rail.transform);
            SetPrivateField(arm, "_carriageTransform", carriage.transform);
            SetPrivateField(arm, "_armSegmentTransform", segment.transform);
            SetPrivateField(arm, "_clawTransform", claw.transform);
            SetPrivateField(arm, "_clawRenderer", clawSr);
            SetPrivateField(arm, "_clawFrames", clawFrames);

            SaveAndDestroy(root, Path.Combine(PrefabsFolder, "RobotArm.prefab"));
        }

        private static Sprite LoadFirstSprite(string assetPath)
        {
            return LoadAllSpritesSorted(assetPath).FirstOrDefault();
        }

        private static Sprite[] LoadAllSpritesSorted(string assetPath)
        {
            return AssetDatabase.LoadAllAssetsAtPath(assetPath)
                .OfType<Sprite>()
                .OrderBy(s => ExtractTrailingIndex(s.name))
                .ThenBy(s => s.name, System.StringComparer.Ordinal)
                .ToArray();
        }

        private static int ExtractTrailingIndex(string spriteName)
        {
            if (string.IsNullOrEmpty(spriteName))
            {
                return 0;
            }

            int underscore = spriteName.LastIndexOf('_');
            if (underscore >= 0 && underscore + 1 < spriteName.Length &&
                int.TryParse(spriteName.Substring(underscore + 1), out int idx))
            {
                return idx;
            }

            return 0;
        }

        private static void SaveAndDestroy(GameObject root, string prefabPath)
        {
            string normalizedPath = prefabPath.Replace('\\', '/');
            PrefabUtility.SaveAsPrefabAsset(root, normalizedPath);
            Object.DestroyImmediate(root);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(
                fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(target, value);
            }
        }
    }
}
