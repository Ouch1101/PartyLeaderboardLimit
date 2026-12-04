using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;

namespace PartyLeaderboardLimit
{
    public class MenuConfigButton
    {
        private PartyFlowCoordinator _partyFlowCoordinator = null!;
        private MenuButton _menuButton = null!;

        public void Init()
        {
            _partyFlowCoordinator = BeatSaberUI.CreateFlowCoordinator<PartyFlowCoordinator>();

            _menuButton = new MenuButton("Party Leaderboard Limit", OpenMenu);

            MenuButtons.Instance.RegisterButton(_menuButton);
            //Plugin.Log.Info("menu button created");
        }

        private void OpenMenu()
        {
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(
                _partyFlowCoordinator
            );
            //Plugin.Log.Info("open menu");
        }

        public void Dispose()
        {
            if (MenuButtons.Instance != null)
            {
                MenuButtons.Instance.UnregisterButton(_menuButton);
                //Plugin.Log.Info("menu button disposed");
            }
        }
    }
}