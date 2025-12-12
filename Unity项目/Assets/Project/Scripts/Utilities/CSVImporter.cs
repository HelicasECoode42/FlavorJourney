#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

namespace FlavorJourney.Editor
{
public class CSVImporter : EditorWindow
{
    [MenuItem("Tools/游戏数据导入工具")]
    public static void ShowWindow()
    {
        GetWindow<CSVImporter>("CSV导入工具");
    }
    
    private string csvFolderPath = "Assets/GameData/CSV";
    private string outputFolderPath = "Assets/GameData/ScriptableObjects";
    
    private void OnGUI()
    {
        GUILayout.Label("CSV数据导入工具", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "请确保CSV文件格式正确，且已放置在指定文件夹中。",
            MessageType.Info
        );
        csvFolderPath = EditorGUILayout.TextField("CSV文件夹", csvFolderPath);
        outputFolderPath = EditorGUILayout.TextField("输出文件夹", outputFolderPath);
        GUILayout.Space(10);
        if (GUILayout.Button("1. 导入食材 (Ingredients.csv)", GUILayout.Height(30)))
        {
            ImportIngredients();
        }
        if (GUILayout.Button("2. 导入配方 (Recipes.csv)", GUILayout.Height(30)))
        {
            ImportRecipes();
        }
        if (GUILayout.Button("3. 导入收藏品 (Collectibles.csv)", GUILayout.Height(30)))
        {
            ImportCollectibles();
        }
        GUILayout.Space(20);
        if (GUILayout.Button("? 导入全部数据", GUILayout.Height(50)))
        {
            ImportAll();
        }
    }
    
    private void ImportAll()
    {
        ImportIngredients();
        ImportRecipes();
        ImportCollectibles();
        EditorUtility.DisplayDialog("完成", "所有数据导入完成！", "OK");
    }
    
    private void ImportIngredients()
    {
        string filePath = Path.Combine(csvFolderPath, "Ingredients.csv");
        if (!File.Exists(filePath))
        {
            EditorUtility.DisplayDialog("错误", $"找不到文件: {filePath}", "OK");
            return;
        }
        var lines = File.ReadAllLines(filePath);
        int count = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            var cols = ParseCSVLine(lines[i]);
            if (cols.Length < 7) continue;
            var ingredient = ScriptableObject.CreateInstance<IngredientData>();
            ingredient.id = cols[0];
            ingredient.displayName = cols[1];
            if (System.Enum.TryParse<Rarity>(cols[3], out var rarity))
            {
                ingredient.rarity = rarity;
            }
            ingredient.category = cols[4];
            ingredient.description = cols[6];
            string assetPath = Path.Combine(outputFolderPath, "Ingredients", $"{ingredient.id}.asset");
            SaveAsset(ingredient, assetPath);
            count++;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"? 成功导入{count}个食材");
    }
    
    private void ImportRecipes()
    {
        string filePath = Path.Combine(csvFolderPath, "Recipes.csv");
        if (!File.Exists(filePath))
        {
            EditorUtility.DisplayDialog("错误", $"找不到文件: {filePath}", "OK");
            return;
        }
        var lines = File.ReadAllLines(filePath);
        int count = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            var cols = ParseCSVLine(lines[i]);
            if (cols.Length < 8) continue;
            var recipe = ScriptableObject.CreateInstance<RecipeData>();
            recipe.id = cols[0];
            recipe.displayName = cols[1];
            recipe.requiredIngredients = new List<IngredientData>();
            for (int j = 2; j <= 4; j++)
            {
                if (!string.IsNullOrEmpty(cols[j]) && cols[j] != "-")
                {
                    var ingredient = LoadIngredient(cols[j]);
                    if (ingredient != null)
                    {
                        recipe.requiredIngredients.Add(ingredient);
                    }
                }
            }
            int.TryParse(cols[5], out recipe.baseScore);
            int.TryParse(cols[7], out recipe.sellPriceMin);
            int.TryParse(cols[8], out recipe.sellPriceMax);
            string assetPath = Path.Combine(outputFolderPath, "Recipes", $"{recipe.id}.asset");
            SaveAsset(recipe, assetPath);
            count++;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"? 成功导入{count}个配方");
    }
    
    private void ImportCollectibles()
    {
        string filePath = Path.Combine(csvFolderPath, "Collectibles.csv");
        if (!File.Exists(filePath))
        {
            EditorUtility.DisplayDialog("错误", $"找不到文件: {filePath}", "OK");
            return;
        }
        var lines = File.ReadAllLines(filePath);
        int count = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            var cols = ParseCSVLine(lines[i]);
            if (cols.Length < 7) continue;
            var collectible = ScriptableObject.CreateInstance<CollectibleData>();
            collectible.id = cols[0];
            collectible.displayName = cols[1];
            if (System.Enum.TryParse<EffectType>(cols[3], out var effectType))
            {
                collectible.effectType = effectType;
            }
            float.TryParse(cols[4], out collectible.effectValue);
            collectible.isMultiplicative = cols[5].ToLower() == "multiplicative";
            collectible.description = cols[7];
            string assetPath = Path.Combine(outputFolderPath, "Collectibles", $"{collectible.id}.asset");
            SaveAsset(collectible, assetPath);
            count++;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"? 成功导入{count}个收藏品");
    }
    
    private string[] ParseCSVLine(string line)
    {
        return line.Split(',');
    }
    
    private void SaveAsset(ScriptableObject asset, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        if (File.Exists(path))
        {
            AssetDatabase.DeleteAsset(path);
        }
        AssetDatabase.CreateAsset(asset, path);
    }
    
    private IngredientData LoadIngredient(string id)
    {
        string path = Path.Combine(outputFolderPath, "Ingredients", $"{id}.asset");
        return AssetDatabase.LoadAssetAtPath<IngredientData>(path);
    }
}
}
#endif