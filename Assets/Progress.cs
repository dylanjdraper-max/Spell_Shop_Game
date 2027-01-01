using System;
using System.IO;
using UnityEngine;

public partial class Shop
{
    ShopSave save;
    string savePath;
    bool recovered, protectSave;

    // Year One has a separate timeline. Leave old files and preferences intact.
    void LoadProgress()
    {
        save = new ShopSave();
        if (preview || development) return;
        string root = Application.isEditor ? Application.persistentDataPath :
            Path.GetDirectoryName(Application.dataPath);
        savePath = Path.Combine(root, "Saves", "Books-v2.txt");
        try
        {
            save = ShopSave.Load(savePath, out recovered) ?? new ShopSave();
            if (recovered) Debug.LogWarning("Loaded last good shop backup.");
            if (save.Served < 0 || save.Served > ShopData.VisitCount)
                throw new InvalidDataException("Unknown campaign position");
        }
        catch (Exception error) when (error is IOException || error is InvalidDataException || error is UnauthorizedAccessException)
        {
            protectSave = true;
            save = new ShopSave();
            Debug.LogError("Existing save protected. " + error.Message);
        }
    }

    // Smoke test only. No live saves or Windows preferences are touched.
    void CheckSaveRoundTrip()
    {
        string path = Path.Combine(Path.GetTempPath(), "Briarwick-" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            var probe = new ShopSave { Started = true, Served = 1 };
            probe.Write(path);
            probe.Served = 2;
            probe.Write(path);
            bool fallback;
            bool ok = ShopSave.Load(path, out fallback).Served == 2 && !fallback;
            File.WriteAllText(path, "interrupted");
            ok = ok && ShopSave.Load(path, out fallback).Served == 1 && fallback;
            Debug.Log("Save and recovery check: " + ok);
        }
        finally
        {
            File.Delete(path);
            File.Delete(path + ".bak");
        }
    }

    bool Persist()
    {
        if (preview || development) return true;
        if (!protectSave)
        {
            try
            {
                save.Write(savePath, recovered);
                recovered = false;
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is InvalidDataException)
            {
                Debug.LogError("Cannot save shop progress. " + error.Message);
            }
        }
        Tell("Progress could not be saved. Check the Saves folder.");
        return false;
    }

    bool ClearCampaign()
    {
        var previous = save;
        save = new ShopSave { ProfessorSort = previous.ProfessorSort };
        if (Persist()) return true;
        save = previous;
        return false;
    }

    void SaveDraft()
    {
        if (preview || data.Done || data.Closing) return;
        string draft = data.Snapshot(copied, crossed);
        if (data.Practicing) save.Practice = draft;
        else save.Draft = draft;
        Persist();
    }
}
