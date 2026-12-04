using BeatSaberMarkupLanguage;
using HMUI;

namespace PartyLeaderboardLimit;

public class PartyFlowCoordinator : FlowCoordinator
{
    private readonly PartyViewController _partyViewController = BeatSaberUI.CreateViewController<PartyViewController>();

    // Called immediately when the flow coordinator is activated
    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        if (firstActivation)
        {
            // Sets the title text in the top bar
            SetTitle("PartyLeaderboardLimit");
            showBackButton = true;
            //Plugin.Log.Info("party flow coordinator first activation");
        }

        if (addedToHierarchy)
        {
            ProvideInitialViewControllers(_partyViewController);
            //Plugin.Log.Info("party flow coordinator added to hierarchy");
        }
    }

    protected override void BackButtonWasPressed(ViewController topViewController)
    {
        BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);
        //Plugin.Log.Info("party flow coordinator back button pressed");
    }
}

