using UnityEngine;
using System.IO;

namespace FlavorJourney.RogueLite
{
public static class SaveSystem
{
    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");
    
    /// <summary>
    /// 保存游戏（带错误处理）
    /// </summary>
    public static bool SaveGame(GameState state)
    {
        try
        {
            string json = JsonUtility.ToJson(state, true);
            string tempPath = SaveFilePath + ".tmp";
            File.WriteAllText(tempPath, json);
            if (File.Exists(tempPath))
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Copy(SaveFilePath, SaveFilePath + ".bak", true);
                }
                File.Move(tempPath, SaveFilePath);
                Debug.Log($"[存档] 游戏已保存至: {SaveFilePath}");
                return true;
            }
            Debug.LogError("[存档] 临时文件创建失败");
            return false;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[存档] 保存失败: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// 加载游戏（带错误处理）
    /// </summary>
    public static GameState LoadGame()
    {
        try
        {
            if (!File.Exists(SaveFilePath))
            {
                Debug.LogWarning("[存档] 没有找到存档文件");
                return null;
            }
            string json = File.ReadAllText(SaveFilePath);
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError("[存档] 存档文件为空");
                return TryLoadBackup();
            }
            GameState state = JsonUtility.FromJson<GameState>(json);
            if (state == null)
            {
                Debug.LogError("[存档] 存档文件损坏");
                return TryLoadBackup();
            }
            Debug.Log("[存档] 游戏已加载");
            return state;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[存档] 加载失败: {e.Message}");
            return TryLoadBackup();
        }
    }
    
    private static GameState TryLoadBackup()
    {
        string backupPath = SaveFilePath + ".bak";
        if (File.Exists(backupPath))
        {
            Debug.Log("[存档] 尝试加载备份存档...");
            try
            {
                string json = File.ReadAllText(backupPath);
                return JsonUtility.FromJson<GameState>(json);
            }
            catch
            {
                Debug.LogError("[存档] 备份存档也已损坏");
            }
        }
        return null;
    }
    
    public static bool HasSaveFile()
    {
        return File.Exists(SaveFilePath);
    }
    
    public static void DeleteSave()
    {
        if (File.Exists(SaveFilePath))
        {
            File.Delete(SaveFilePath);
            Debug.Log("[存档] 存档已删除");
        }
    }
}
}