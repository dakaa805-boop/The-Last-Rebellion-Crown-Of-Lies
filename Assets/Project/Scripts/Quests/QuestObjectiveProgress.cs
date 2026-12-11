
using System;

[Serializable]
public class QuestObjectiveProgress
{
    public int currentAmount;
    public int requiredAmount;

    public bool IsCompleted =>
        currentAmount >= requiredAmount;

    public QuestObjectiveProgress(int required)
    {
        currentAmount = 0;
        requiredAmount = Math.Max(1, required);
    }

    public void AddProgress(int amount)
    {
        currentAmount = Math.Min(
            currentAmount + Math.Max(0, amount),
            requiredAmount
        );
    }
}
