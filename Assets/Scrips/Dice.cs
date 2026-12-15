using UnityEngine;

public static class Dice
{
    public static int RollD20()
    {
        return Random.Range(1, 21);
    }

    public static int RollWithAdvantage()
    {
        int firstRoll = RollD20();
        int secondRoll = RollD20();

        return Mathf.Max(firstRoll, secondRoll);
    }

    public static int RollWithDisadvantage()
    {
        int firstRoll = RollD20();
        int secondRoll = RollD20();

        return Mathf.Min(firstRoll, secondRoll);
    }
}