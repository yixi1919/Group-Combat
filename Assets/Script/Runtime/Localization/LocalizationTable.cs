using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocalizationTable", menuName = "Game/Data/Localization Table")]
public sealed class LocalizationTable : ScriptableObject
{
    [Serializable]
    public class Entry { public string key; public string chinese; public string english; }
    public List<Entry> entries = new List<Entry>();
}
