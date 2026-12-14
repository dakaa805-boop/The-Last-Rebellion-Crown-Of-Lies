using System;
using System.Collections.Generic;

[Serializable]
public class AreaProgressData
{
    public List<string> unlockedAreas = new List<string>();

    public List<string> completedAreas = new List<string>();

    public List<string> completedBattles = new List<string>();

    public string lastVisitedArea;
}