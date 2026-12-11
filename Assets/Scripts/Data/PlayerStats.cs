using System.Collections.Generic;
using UnityEngine;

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

    // Quest stages
    public static SwanQuestStage swanQuestStage = SwanQuestStage.TalkToCountess;
    public static LionQuestStage lionQuestStage = LionQuestStage.TalkToLion;

    // Tracks which cabinet indices in the kitchen have already been searched
    public static HashSet<int> searchedCabinetIndices = new HashSet<int>();

    public static void IncreasePride(int amount)
    {
        pride = Mathf.Clamp(pride + amount, 0, 100);
    }

    public static void DecreasePride(int amount)
    {
        pride = Mathf.Clamp(pride - amount, 0, 100);
    }

    public static void IncreaseStatus(int amount)
    {
        status = Mathf.Clamp(status + amount, 0, 100);
    }

    public static void IncreaseRivalStatus(int amount)
    {
        rivalStatus = Mathf.Clamp(rivalStatus + amount, 0, 100);
    }

    public static void DecreaseRivalStatus(int amount)
    {
        rivalStatus = Mathf.Clamp(rivalStatus - amount, 0, 100);
    }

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

        swanQuestStage = SwanQuestStage.TalkToCountess;
        lionQuestStage = LionQuestStage.TalkToLion;

        searchedCabinetIndices.Clear();
    }
}