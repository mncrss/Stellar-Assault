using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int score;
    public int lives0;
    public int lives1;
    public int playerCount;
    public float spawnInterval;
}

public class SaveSystem
{
    private string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "save.json"); }
    }

    public bool HasSave()
    {
        return File.Exists(FilePath);
    }

    public void Save(SaveData data)
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public SaveData Load()
    {
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
    }

    public void Delete()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
        }
    }
}