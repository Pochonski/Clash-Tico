using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using ClashTico.Presentation.Arena;

namespace ClashTico.Editor
{
    public static class MeshToPrefabBuilder
    {
        private const string MODELS_ROOT = "Assets/Models";
        private const string PREFABS_ROOT = "Assets/Prefabs";

        [MenuItem("Clash Tico/Build 3D Prefabs from Models")]
        public static void BuildAll()
        {
            Build("Arena", "arena", "Arena", "Arena_3D");
            Build("Towers/GreenPrincess", "tower_green", "Towers", "PrincessTower_Green");
            Build("Towers/RedPrincess", "tower_red", "Towers", "PrincessTower_Red");
            Build("Towers/GreenVolcano", "volcano_green", "Towers", "Volcano_Green");
            Build("Towers/RedVolcano", "volcano_red", "Towers", "Volcano_Red");

            AssetDatabase.Refresh();
            Debug.Log("[Builder] Done! Prefabs created with materials. Then run Assign Prefabs to Scene.");
        }

        [MenuItem("Clash Tico/Assign Prefabs to Scene")]
        public static void AssignToScene()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Builder] Cannot assign prefabs during Play Mode. Exit Play Mode first.");
                return;
            }

            var ctrl = Object.FindFirstObjectByType<ArenaController>();
            if (ctrl == null)
            {
                Debug.LogError("[Builder] No ArenaController found in the current scene.");
                return;
            }

            var serialized = new SerializedObject(ctrl);
            serialized.Update();

            serialized.FindProperty("_arenaPrefab").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{PREFABS_ROOT}/Arena/Arena_3D.prefab");
            serialized.FindProperty("_volcanoGreenPrefab").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{PREFABS_ROOT}/Towers/Volcano_Green.prefab");
            serialized.FindProperty("_volcanoRedPrefab").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{PREFABS_ROOT}/Towers/Volcano_Red.prefab");
            serialized.FindProperty("_towerGreenPrefab").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{PREFABS_ROOT}/Towers/PrincessTower_Green.prefab");
            serialized.FindProperty("_towerRedPrefab").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{PREFABS_ROOT}/Towers/PrincessTower_Red.prefab");

            serialized.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(ctrl.gameObject.scene);

            Debug.Log("[Builder] Prefabs assigned to ArenaController. Save the scene and press Play.");
        }

        [MenuItem("Clash Tico/Add 3D Lighting to Scene")]
        public static void AddLighting()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Builder] Cannot add lighting during Play Mode. Exit Play Mode first.");
                return;
            }

            if (Object.FindFirstObjectByType<Light>() != null)
            {
                Debug.Log("[Builder] Scene already has a light source.");
                return;
            }

            var go = new GameObject("Directional Light", typeof(Light));
            var light = go.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.shadows = LightShadows.Soft;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.MarkSceneDirty(go.scene);
            Debug.Log("[Builder] Directional Light added to scene.");
        }

        [MenuItem("Clash Tico/Test Spawn 3D Model")]
        public static void TestSpawn()
        {
            TestSpawnModel("PrincessTower_Green", "Towers/PrincessTower_Green.prefab");
        }

        [MenuItem("Clash Tico/Test Spawn Arena")]
        public static void TestSpawnArena()
        {
            TestSpawnModel("Arena_3D", "Arena/Arena_3D.prefab");
        }

        private static void TestSpawnModel(string name, string prefabRelPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PREFABS_ROOT}/{prefabRelPath}");
            if (prefab == null)
            {
                Debug.LogError($"[Builder] Prefab not found: {PREFABS_ROOT}/{prefabRelPath}. Run Build 3D Prefabs first.");
                return;
            }

            var existing = GameObject.Find($"TEST_{name}");
            if (existing != null) Object.DestroyImmediate(existing);

            if (Object.FindFirstObjectByType<Light>() == null)
            {
                var lightGo = new GameObject("Temp Directional Light", typeof(Light));
                var light = lightGo.GetComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1f;
                light.shadows = LightShadows.Soft;
                lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                Debug.Log("[Builder] Added temporary light for test.");
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = $"TEST_{name}";
            instance.transform.position = new Vector3(9f, 12f, 0f);
            instance.transform.rotation = prefab.transform.rotation;

            var mr = instance.GetComponentInChildren<MeshRenderer>();
            var mf = instance.GetComponentInChildren<MeshFilter>();
            if (mr != null)
                Debug.Log($"[Builder] MeshRenderer bounds center={mr.bounds.center} size={mr.bounds.size} enabled={mr.enabled}");
            if (mf != null)
                Debug.Log($"[Builder] MeshFilter mesh={mf.sharedMesh?.name} vertexCount={mf.sharedMesh?.vertexCount}");
            if (mr == null && mf == null)
                Debug.LogError("[Builder] NO MeshRenderer or MeshFilter found on prefab!");

            Selection.activeGameObject = instance;
            SceneView.FrameLastActiveSceneView();
            Debug.Log($"[Builder] Spawned test {name} at (9,12,0).");
        }

        private static void Build(string modelSubdir, string modelName, string prefabSubdir, string prefabName)
        {
            string fbxPath = $"{MODELS_ROOT}/{modelSubdir}/{modelName}.fbx";
            if (!File.Exists(fbxPath))
            {
                Debug.LogWarning($"[Builder] FBX not found: {fbxPath}");
                return;
            }

            ConfigureImport(fbxPath);
            string matPath = CreateMaterial($"{MODELS_ROOT}/{modelSubdir}", modelName);
            CreatePrefab(fbxPath, $"{PREFABS_ROOT}/{prefabSubdir}/{prefabName}.prefab", matPath);
        }

        private static string CreateMaterial(string texturesDir, string name)
        {
            string materialDir = $"{texturesDir}/Materials";
            string materialPath = $"{materialDir}/{name}.mat";

            if (!AssetDatabase.IsValidFolder(materialDir))
            {
                string parent = Path.GetDirectoryName(materialDir).Replace("\\", "/");
                string leaf = Path.GetFileName(materialDir);
                if (!AssetDatabase.IsValidFolder(parent))
                    AssetDatabase.CreateFolder(Path.GetDirectoryName(parent).Replace("\\", "/"), Path.GetFileName(parent));
                AssetDatabase.CreateFolder(parent, leaf);
            }

            var mat = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (mat != null) return materialPath;

            var shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, materialPath);

            SetTex(mat, "_MainTex", $"{texturesDir}/{name}.png");
            SetTex(mat, "_BumpMap", $"{texturesDir}/{name}_normal.png");
            SetTex(mat, "_MetallicGlossMap", $"{texturesDir}/{name}_metallic.png");
            SetTex(mat, "_EmissionMap", $"{texturesDir}/{name}_emission.png");

            mat.EnableKeyword("_NORMALMAP");
            mat.EnableKeyword("_METALLICGLOSSMAP");
            mat.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(mat);

            Debug.Log($"[Builder] Created material: {materialPath}");
            return materialPath;
        }

        private static void SetTex(Material m, string prop, string path)
        {
            if (!File.Exists(path)) return;
            var tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (tex != null) m.SetTexture(prop, tex);
        }

        private static void AssignMaterial(GameObject go, string materialPath)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (mat == null) { Debug.LogWarning($"[Builder] Material not found: {materialPath}"); return; }

            var renderers = go.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length == 0) { Debug.LogWarning($"[Builder] No MeshRenderer on {go.name}"); return; }

            foreach (var r in renderers)
            {
                var shared = r.sharedMaterials;
                if (shared == null || shared.Length == 0)
                    r.sharedMaterials = new Material[] { mat };
                else
                {
                    for (int i = 0; i < shared.Length; i++)
                        shared[i] = mat;
                    r.sharedMaterials = shared;
                }
            }
            Debug.Log($"[Builder] Assigned {mat.name} to {renderers.Length} renderer(s) on {go.name}");
        }

        private static void ConfigureImport(string fbxPath)
        {
            var importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer == null) return;

            bool dirty = false;

            if (importer.globalScale != 1f)
            {
                importer.globalScale = 1f;
                dirty = true;
            }

            if (importer.materialImportMode != ModelImporterMaterialImportMode.None)
            {
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                dirty = true;
            }

            if (dirty)
            {
                importer.SaveAndReimport();
                AssetDatabase.Refresh();
            }
        }

        private static void CreatePrefab(string fbxPath, string prefabPath, string materialPath)
        {
            string dir = Path.GetDirectoryName(prefabPath).Replace("\\", "/");
            EnsureFolderExists(dir);

            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbx == null) { Debug.LogError($"[Builder] Cannot load: {fbxPath}"); return; }

            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existing != null)
            {
                var contents = PrefabUtility.LoadPrefabContents(prefabPath);
                try
                {
                    var t = contents.transform;
                    t.localPosition = Vector3.zero;
                    t.localRotation = Quaternion.identity;
                    t.localScale = fbx.transform.localScale;
                    AssignMaterial(contents, materialPath);
                    PrefabUtility.SaveAsPrefabAsset(contents, prefabPath);
                }
                finally { PrefabUtility.UnloadPrefabContents(contents); }
                Debug.Log($"[Builder] Updated prefab: {prefabPath}");
            }
            else
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                instance.transform.localScale = fbx.transform.localScale;
                AssignMaterial(instance, materialPath);
                var saved = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
                Object.DestroyImmediate(instance);
                if (saved != null) Debug.Log($"[Builder] Created prefab: {prefabPath}");
                else Debug.LogError($"[Builder] Failed to create: {prefabPath}");
            }
        }

        private static void EnsureFolderExists(string path)
        {
            path = path.Replace("\\", "/");
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            if (!AssetDatabase.IsValidFolder(parent))
                EnsureFolderExists(parent);
            string leaf = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
