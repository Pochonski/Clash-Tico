using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using ClashTico.Infrastructure.CardAssets;
using ClashTico.Infrastructure.Persistence;

namespace ClashTico.Editor
{
    public class CardCreatorWindow : EditorWindow
    {
        private static readonly List<CardSeed> CardSeeds = new List<CardSeed>
        {
            new CardSeed("la_llorona", "La Llorona", 4, "Espíritu femenino que camina por riberas llorando.", true, 900, 60, "Physical", 1.5f, 1.0f, 1),
            new CardSeed("la_cegua", "La Cegua", 3, "Mujer hermosa de día, bestia equina de noche.", true, 600, 90, "Physical", 2.5f, 0.8f, 1),
            new CardSeed("el_cadejo", "El Cadejo", 5, "Perro fantasmal protector del caminante.", true, 1400, 90, "Physical", 2.0f, 1.2f, 1),
            new CardSeed("el_pisiuicas", "El Pisiuicas (Diablo)", 6, "El diablo tico que pacta y cumple a medias.", true, 1200, 150, "Magical", 2.0f, 1.0f, 1),
            new CardSeed("el_duende", "El Duende", 2, "Pequeño ser travieso que suelta duendecitos.", true, 250, 25, "Physical", 2.5f, 0.6f, 1),
            new CardSeed("la_mona", "La Mona", 3, "Mono grande aterrador con brazos largos que salta entre carriles.", true, 1100, 110, "Physical", 2.2f, 1.0f, 1),
            new CardSeed("la_muerte", "La Muerte", 5, "La Parca. Invoca guadaña y resucita una vez.", true, 1000, 130, "Magical", 1.5f, 1.5f, 1),
            new CardSeed("la_tulevieja", "La Tulevieja", 4, "Anciana que protege ríos y lanza raíces enraizantes.", true, 500, 40, "Magical", 1.5f, 1.0f, 2),
            new CardSeed("el_jinete", "El Jinete Sin Cabeza", 5, "Jinete montado en caballo oscuro con linterna de calabaza.", true, 1100, 120, "Physical", 3.0f, 1.0f, 1),
            new CardSeed("el_malacrianza", "El Malacrianza", 6, "Toro bravo negro e indómito que carga sin control.", true, 1600, 180, "Physical", 3.0f, 1.1f, 1),
            new CardSeed("la_bruja", "La Bruja", 4, "Bruja flotante con cohetes mágicos y conjuros AoE.", true, 450, 70, "Magical", 2.0f, 1.0f, 5),
        };

        private static readonly CardSeed CarretaSeed = new CardSeed(
            "la_carreta", "La Carreta sin Bueyes", 4,
            "Estructura estática que invoca bueyes fantasma invisibles.",
            false, 800, 0, "Physical", 0, 0, 0);

        [MenuItem("Clash Tico/Card Creator")]
        public static void ShowWindow()
        {
            GetWindow<CardCreatorWindow>("Clash Tico Card Creator");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Clash Tico — Card Creator", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "Genera las 12 cartas del folklore costarricense como ScriptableObjects " +
                "en Assets/ScriptableObjects/Cards/ y crea el CardCatalog.asset en " +
                "Assets/ScriptableObjects/Decks/. Ejecutar solo una vez.",
                MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("Crear 12 cartas + CardCatalog", GUILayout.Height(40)))
            {
                CreateAllCardsAndCatalog();
            }
        }

        private static void CreateAllCardsAndCatalog()
        {
            EnsureFolder("Assets/ScriptableObjects");
            EnsureFolder("Assets/ScriptableObjects/Cards");
            EnsureFolder("Assets/ScriptableObjects/Decks");

            var created = new List<string>();
            foreach (var seed in CardSeeds)
            {
                var path = $"Assets/ScriptableObjects/Cards/{seed.Id}.asset";
                if (!File.Exists(path))
                {
                    var asset = ScriptableObject.CreateInstance<UnitCardSO>();
                    ApplySeed(asset, seed);
                    AssetDatabase.CreateAsset(asset, path);
                    AssetDatabase.SaveAssets();
                    created.Add(seed.Id);
                }
            }

            var carretaPath = "Assets/ScriptableObjects/Cards/la_carreta.asset";
            if (!File.Exists(carretaPath))
            {
                var carreta = ScriptableObject.CreateInstance<StructureCardSO>();
                ApplySeed(carreta, CarretaSeed);
                AssetDatabase.CreateAsset(carreta, carretaPath);
                AssetDatabase.SaveAssets();
                created.Add("la_carreta");
            }

            var catalogPath = "Assets/ScriptableObjects/Decks/CardCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<ScriptableObjectCardRepository>(catalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ScriptableObjectCardRepository>();
                AssetDatabase.CreateAsset(catalog, catalogPath);
            }
            var all = new List<CardSO>();
            foreach (var guid in AssetDatabase.FindAssets("t:CardSO", new[] { "Assets/ScriptableObjects/Cards" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<CardSO>(path);
                if (asset != null) all.Add(asset);
            }
            var so = new UnityEditor.SerializedObject(catalog);
            var prop = so.FindProperty("_allCards");
            prop.arraySize = all.Count;
            for (int i = 0; i < all.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Clash Tico",
                $"Cartas creadas: {created.Count}\n" +
                $"CardCatalog actualizado con {all.Count} cartas.",
                "OK");
        }

        private static void ApplySeed(UnitCardSO asset, CardSeed s)
        {
            var so = new UnityEditor.SerializedObject(asset);
            so.FindProperty("_id").stringValue = s.Id;
            so.FindProperty("_displayName").stringValue = s.DisplayName;
            so.FindProperty("_elixirCost").intValue = s.ElixirCost;
            so.FindProperty("_loreText").stringValue = s.Lore;
            so.FindProperty("_maxHp").intValue = s.MaxHp;
            so.FindProperty("_damage").intValue = s.Damage;
            var dtProp = so.FindProperty("_damageType");
            dtProp.enumValueIndex = s.DamageType == "Magical" ? 1 : 0;
            so.FindProperty("_movementSpeed").floatValue = s.MoveSpeed;
            so.FindProperty("_attackSpeed").floatValue = s.AttackSpeed;
            so.FindProperty("_attackRange").intValue = s.AttackRange;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ApplySeed(StructureCardSO asset, CardSeed s)
        {
            var so = new UnityEditor.SerializedObject(asset);
            so.FindProperty("_id").stringValue = s.Id;
            so.FindProperty("_displayName").stringValue = s.DisplayName;
            so.FindProperty("_elixirCost").intValue = s.ElixirCost;
            so.FindProperty("_loreText").stringValue = s.Lore;
            so.FindProperty("_maxHp").intValue = s.MaxHp;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            var parent = Path.GetDirectoryName(folder).Replace("\\", "/");
            var leaf = Path.GetFileName(folder);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        private struct CardSeed
        {
            public string Id;
            public string DisplayName;
            public int ElixirCost;
            public string Lore;
            public bool IsUnit;
            public int MaxHp;
            public int Damage;
            public string DamageType;
            public float MoveSpeed;
            public float AttackSpeed;
            public int AttackRange;
            public CardSeed(string id, string name, int cost, string lore,
                bool isUnit, int hp, int dmg, string type, float move, float atk, int range)
            {
                Id = id;
                DisplayName = name;
                ElixirCost = cost;
                Lore = lore;
                IsUnit = isUnit;
                MaxHp = hp;
                Damage = dmg;
                DamageType = type;
                MoveSpeed = move;
                AttackSpeed = atk;
                AttackRange = range;
            }
        }
    }
}
