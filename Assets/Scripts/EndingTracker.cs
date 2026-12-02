using UnityEngine;

public static class EndingTracker
{
    public enum Ending
    {
        Good,
        Neutral,
        Bad
    }

    private const string Prefix = "EndingUnlocked_";

    public static void UnlockEnding(Ending ending)
    {
        if (IsUnlocked(ending))
            return;

        PlayerPrefs.SetInt(Prefix + ending, 1);
        PlayerPrefs.Save();

        Debug.Log("New ending unlocked: " + ending);
        Debug.Log("Total unique endings: " + GetUnlockedCount());
    }

    public static bool IsUnlocked(Ending ending)
    {
        return PlayerPrefs.GetInt(Prefix + ending, 0) == 1;
    }

    public static int GetUnlockedCount()
    {
        int count = 0;

        foreach (Ending ending in System.Enum.GetValues(typeof(Ending)))
        {
            if (IsUnlocked(ending))
                count++;
        }

        return count;
    }

    public static void ResetEndings()
    {
        foreach (Ending ending in System.Enum.GetValues(typeof(Ending)))
        {
            PlayerPrefs.DeleteKey(Prefix + ending);
        }

        PlayerPrefs.Save();
    }
}