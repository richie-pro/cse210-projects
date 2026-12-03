using System.Collections.Generic;

class QuestSaveData
{
    public int Score { get; set; }
    public List<GoalSaveData> Goals { get; set; } = new List<GoalSaveData>();
}
