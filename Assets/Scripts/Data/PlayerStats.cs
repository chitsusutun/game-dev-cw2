using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using RPGM.Core;
using RPGM.Gameplay;

public static class PlayerStats
{
    public enum SwanQuestStage
    {
        TalkToCountess,
        TalkToCount,
        ReturnToCountess,
        Finished
    }

    public enum LionQuestStage
    {
        TalkToLion,
        SearchKitchen,
        FoundWine,
        Finished
    }

    public enum BearQuestStage
    {
        TalkToBear,
        CollectMoneyInAlley,
        ReturnToBear,
        Finished
    }

    public enum FoxQuestStage
    {
        TalkToFox,
        TalkToWorker,
        ReturnToFox,
        Finished
    }   

    public static int status = 0;
    public static int pride = 20;
    public static int rivalStatus = 0;

    // Rival persistence across scenes
    public static bool rivalActivated = false;
    public static float rivalFrozenUntil = 0f;

    // Cutscene completion flags
    public static bool alleyOpeningPlayed = false;
    public static bool kitchenArrivalPlayed = false;
    public static bool banquetEntryPlayed = false;
    public static bool murderer = false;

    // Quest stages
    public static SwanQuestStage swanQuestStage = SwanQuestStage.TalkToCountess;
    public static LionQuestStage lionQuestStage = LionQuestStage.TalkToLion;
    public static BearQuestStage bearQuestStage = BearQuestStage.TalkToBear;
    public static FoxQuestStage foxQuestStage = FoxQuestStage.TalkToFox;


    // Tracks which cabinet indices in the kitchen have already been searched
    public static HashSet<int> searchedCabinetIndices = new HashSet<int>();

    // Pending state applied right after a saved scene finishes loading
    private static bool hasPendingLoadState = false;
    private static bool hasPendingLoadPosition = false;
    private static Vector3 pendingLoadPosition;
    private static string pendingObjectiveText = "";
    public static string currentObjective = "";

    public static void IncreasePride(int amount) => pride = Mathf.Clamp(pride + amount, 0, 100);
    public static void DecreasePride(int amount) => pride = Mathf.Clamp(pride - amount, 0, 100);
    public static void IncreaseStatus(int amount) => status = Mathf.Clamp(status + amount, 0, 100);
    public static void IncreaseRivalStatus(int amount) => rivalStatus = Mathf.Clamp(rivalStatus + amount, 0, 100);
    public static void DecreaseRivalStatus(int amount) => rivalStatus = Mathf.Clamp(rivalStatus - amount, 0, 100);

    public static void ResetStats()
    {
        status = 0;
        pride = 20;
        rivalStatus = 0;

        rivalActivated = false;
        rivalFrozenUntil = 0f;

        alleyOpeningPlayed = false;
        kitchenArrivalPlayed = false;
        banquetEntryPlayed = false;
        murderer = false;

        swanQuestStage = SwanQuestStage.TalkToCountess;
        lionQuestStage = LionQuestStage.TalkToLion;
        bearQuestStage = BearQuestStage.TalkToBear;
        foxQuestStage = FoxQuestStage.TalkToFox;

        searchedCabinetIndices.Clear();
        hasPendingLoadState = false;
        hasPendingLoadPosition = false;
        pendingObjectiveText = "";
        currentObjective = "";
    }

    // --- PLAYERPREFS SAVE & LOAD SYSTEM ---

    public static bool HasSaveData()
    {
        return PlayerPrefs.GetInt("Save_Exists", 0) == 1;
    }

    public static void SaveGame()
    {
        PlayerPrefs.SetInt("Save_Exists", 1);

        // Stats
        PlayerPrefs.SetInt("Save_Status", status);
        PlayerPrefs.SetInt("Save_Pride", pride);
        PlayerPrefs.SetInt("Save_RivalStatus", rivalStatus);
        PlayerPrefs.SetInt("Save_RivalActivated", rivalActivated ? 1 : 0);
        PlayerPrefs.SetInt("Save_HasKeyCard", PickpocketTarget.hasKeyCard ? 1 : 0);

        // Cutscenes
        PlayerPrefs.SetInt("Save_AlleyPlayed", alleyOpeningPlayed ? 1 : 0);
        PlayerPrefs.SetInt("Save_KitchenPlayed", kitchenArrivalPlayed ? 1 : 0);
        PlayerPrefs.SetInt("Save_BanquetPlayed", banquetEntryPlayed ? 1 : 0);
        PlayerPrefs.SetInt("Save_Murderer", murderer ? 1 : 0);

        // Quest Stages
        PlayerPrefs.SetInt("Save_SwanStage", (int)swanQuestStage);
        PlayerPrefs.SetInt("Save_LionStage", (int)lionQuestStage);
        PlayerPrefs.SetInt("Save_BearStage", (int)bearQuestStage);
        PlayerPrefs.SetInt("Save_FoxStage", (int)foxQuestStage);

        // Searched Kitchen Cabinets
        PlayerPrefs.SetString("Save_SearchedCabinets", string.Join(",", searchedCabinetIndices));

        // Tasks & Current Objective Text
        PlayerPrefs.SetString("Save_TasksJson", GameTaskTracker.ExportTasksJson());
        string objToSave = !string.IsNullOrEmpty(currentObjective)
            ? currentObjective
            : GetCurrentObjectiveFallback();
        PlayerPrefs.SetString("Save_ObjectiveText", objToSave);

        // Current Scene & Player Coordinates
        string currentScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("Save_SceneName", currentScene);

        GameModel model = Schedule.GetModel<GameModel>();
        if (model != null && model.player != null)
        {
            Vector3 pos = model.player.transform.position;
            PlayerPrefs.SetFloat("Save_PosX", pos.x);
            PlayerPrefs.SetFloat("Save_PosY", pos.y);
            PlayerPrefs.SetFloat("Save_PosZ", pos.z);
            PlayerPrefs.SetInt("Save_HasPos", 1);
        }
        else
        {
            PlayerPrefs.SetInt("Save_HasPos", 0);
        }

        PlayerPrefs.Save();
        Debug.Log($"[SaveSystem] Game saved in scene '{currentScene}'.");
    }

    // Determines the exact objective text based on active quest stage/task so it never saves blank
    private static string GetCurrentObjectiveFallback()
    {
        if (!GameTaskTracker.IsTaskCompleted("pickpocket_id") && alleyOpeningPlayed)
            return "Task: Approach the Worker and hold [E] while they aren't looking to pickpocket their ID.";

        if (!GameTaskTracker.IsTaskCompleted("explore_kitchen") && kitchenArrivalPlayed)
            return "Explore the kitchen and find a way to enter the party.";

        if (!GameTaskTracker.IsTaskCompleted("task1") && banquetEntryPlayed)
        {
            if (swanQuestStage == SwanQuestStage.TalkToCountess) return "Help Countess Swan";
            if (swanQuestStage == SwanQuestStage.TalkToCount) return "Find Count Swan and speak to him.";
            if (swanQuestStage == SwanQuestStage.ReturnToCountess) return "Speak to Countess Swan again.";
        }

        if (!GameTaskTracker.IsTaskCompleted("task2") && GameTaskTracker.IsTaskCompleted("task1"))
        {
            if (lionQuestStage == LionQuestStage.TalkToLion) return "Speak to Lord Lion.";
            if (lionQuestStage == LionQuestStage.SearchKitchen) return "Search for the wine bottle in the kitchen.";
            if (lionQuestStage == LionQuestStage.FoundWine) return "Return the wine bottle to Lord Lion.";
        }

        if (!GameTaskTracker.IsTaskCompleted("task3") && GameTaskTracker.IsTaskCompleted("task2"))
        {
            if (bearQuestStage == BearQuestStage.TalkToBear) return "Speak to Baroness Bear.";
            if (bearQuestStage == BearQuestStage.CollectMoneyInAlley) return "Go to the alley and look for the money.";
            if (bearQuestStage == BearQuestStage.ReturnToBear) return "Return to Baroness Bear.";
        }
        if (!GameTaskTracker.IsTaskCompleted("task4") && GameTaskTracker.IsTaskCompleted("task3"))
        {
            if (foxQuestStage == FoxQuestStage.TalkToFox) return "Speak to Viscount Fox.";
            if (foxQuestStage == FoxQuestStage.TalkToWorker) return "Go to the alley and speak to the worker.";
            if (foxQuestStage == FoxQuestStage.ReturnToFox) return "Return to the banquet hall and speak to Viscount Fox.";
        }
        

        // Fallback: return the description of the latest incomplete task
        string latestActive = "";
        foreach (var task in GameTaskTracker.GetAllTasks())
        {
            if (!task.isCompleted)
                latestActive = task.description;
        }
        return latestActive;
    }

    public static void LoadGame()
    {
        if (!HasSaveData())
        {
            Debug.LogWarning("[SaveSystem] No save data found.");
            return;
        }

        Time.timeScale = 1f;

        // Stats
        status = PlayerPrefs.GetInt("Save_Status", 0);
        pride = PlayerPrefs.GetInt("Save_Pride", 20);
        rivalStatus = PlayerPrefs.GetInt("Save_RivalStatus", 0);
        rivalActivated = PlayerPrefs.GetInt("Save_RivalActivated", 0) == 1;
        rivalFrozenUntil = 0f;
        PickpocketTarget.hasKeyCard = PlayerPrefs.GetInt("Save_HasKeyCard", 0) == 1;

        if (rivalActivated)
        {
            RivalBackgroundTracker.EnsureExists();
        }

        // Cutscenes
        alleyOpeningPlayed = PlayerPrefs.GetInt("Save_AlleyPlayed", 0) == 1;
        kitchenArrivalPlayed = PlayerPrefs.GetInt("Save_KitchenPlayed", 0) == 1;
        banquetEntryPlayed = PlayerPrefs.GetInt("Save_BanquetPlayed", 0) == 1;
        murderer = PlayerPrefs.GetInt("Save_Murderer", 0) == 1;

        // Quest Stages
        swanQuestStage = (SwanQuestStage)PlayerPrefs.GetInt("Save_SwanStage", 0);
        lionQuestStage = (LionQuestStage)PlayerPrefs.GetInt("Save_LionStage", 0);
        bearQuestStage = (BearQuestStage)PlayerPrefs.GetInt("Save_BearStage", 0);
        foxQuestStage = (FoxQuestStage)PlayerPrefs.GetInt("Save_FoxStage", 0);

        // Searched Kitchen Cabinets
        searchedCabinetIndices.Clear();
        string cabinetsRaw = PlayerPrefs.GetString("Save_SearchedCabinets", "");
        if (!string.IsNullOrEmpty(cabinetsRaw))
        {
            foreach (string part in cabinetsRaw.Split(','))
            {
                if (int.TryParse(part, out int idx))
                    searchedCabinetIndices.Add(idx);
            }
        }

        // Import tasks silently (do NOT touch UI while still on the Home Screen!)
        GameTaskTracker.ImportTasksJson(PlayerPrefs.GetString("Save_TasksJson", ""), syncUI: false);

        currentObjective = PlayerPrefs.GetString("Save_ObjectiveText", "");
        if (string.IsNullOrEmpty(currentObjective))
        {
            currentObjective = GetCurrentObjectiveFallback();
        }

        if (PlayerPrefs.GetInt("Save_HasPos", 0) == 1)
        {
            pendingLoadPosition = new Vector3(
                PlayerPrefs.GetFloat("Save_PosX", 0f),
                PlayerPrefs.GetFloat("Save_PosY", 0f),
                PlayerPrefs.GetFloat("Save_PosZ", 0f)
            );
            hasPendingLoadPosition = true;
        }
        else
        {
            hasPendingLoadPosition = false;
        }

        hasPendingLoadState = true;

        SceneManager.sceneLoaded -= OnSavedSceneLoaded;
        SceneManager.sceneLoaded += OnSavedSceneLoaded;

        string savedScene = PlayerPrefs.GetString("Save_SceneName", "Alley");
        SceneManager.LoadScene(savedScene);

    }

    private static void OnSavedSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSavedSceneLoaded;

        if (!hasPendingLoadState) return;
        hasPendingLoadState = false;

        // Restore player position
        if (hasPendingLoadPosition)
        {
            hasPendingLoadPosition = false;
            GameModel model = Schedule.GetModel<GameModel>();
            if (model != null && model.player != null)
            {
                model.player.transform.position = pendingLoadPosition;
            }
        }

        // Sync TaskListManager & restore the saved objective text now that the new scene's UI is active
        if (TaskListManager.Instance != null)
        {
            TaskListManager.Instance.SyncFromTracker(false);
            TaskListManager.Instance.SetObjectiveText(currentObjective);
        }
    }

    public static void DeleteSaveData()
    {
        PlayerPrefs.DeleteKey("Save_Exists");
        PlayerPrefs.Save();
    }
}