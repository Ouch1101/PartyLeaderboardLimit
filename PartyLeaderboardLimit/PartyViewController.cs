using System.Collections.Generic;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;

namespace PartyLeaderboardLimit;

[ViewDefinition("PartyLeaderboardLimit.PartyLeaderboardUI.bsml")]
public class PartyViewController : BSMLAutomaticViewController
{
    [UIValue("scoreLimit")]
    private int ScoreLimit
    {
        get => Plugin.Config.ScoreLimit;
        set => Plugin.Config.ScoreLimit = value;
    }

    [UIValue("dropdownOptions")]
    private List<int> _dropdownOptions = [1, 2, 3, 4, 5];

    [UIAction("limitChanged")]
    private void OnLimitChanged(int value)
    {
        ScoreLimit = value;
    }
}