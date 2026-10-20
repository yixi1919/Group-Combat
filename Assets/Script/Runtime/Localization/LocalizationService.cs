using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class LocalizationService : MonoBehaviour
{
    private readonly Dictionary<string, LocalizationTable.Entry> entries = new Dictionary<string, LocalizationTable.Entry>();
    public string Language { get; private set; }
    public event Action LanguageChanged;

    private void Awake()
    {
        Language = GameBootstrap.Instance.Settings.Current.language;
        Configure(GameBootstrap.Instance.Assets.Load<LocalizationTable>("LocalizationTable"));
    }

    public void Configure(LocalizationTable table)
    {
        entries.Clear();
        if (table == null) return;
        foreach (var entry in table.entries)
            if (!string.IsNullOrEmpty(entry.key)) entries[entry.key] = entry;
    }

    public void SetLanguage(string language)
    {
        Language = language == "en" ? "en" : "zh-CN";
        GameBootstrap.Instance.Settings.SetLanguage(Language);
        if (LanguageChanged != null) LanguageChanged();
    }

    public string Get(string key)
    {
        LocalizationTable.Entry entry;
        if (!entries.TryGetValue(key, out entry)) return key;
        return Language == "en" ? entry.english : entry.chinese;
    }
}
