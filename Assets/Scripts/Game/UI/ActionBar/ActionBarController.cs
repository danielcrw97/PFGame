using PFGame.Character;
using PFGame.Party;
using PFGame.UI.View;
using UnityEngine;

namespace PFGame.UI.Cotnroller
{
    public class ActionBarController
    {
        ActionBarView _barView;

        public ActionBarController(ActionBarView barView)
        {
            _barView = barView;
        }

        public void Init()
        {
            GameManagerMap.GetManager<GamePartyManager>();
        }

        public void Process()
        {

        }

        public void Cleanup()
        {

        }

        public void UpdateForCharacter(PFHero hero)
        {
            _barView.EnableView();

            _barView.UpdateActionBarWithActions(hero.GetActionBarList());
        }

        public void HideBar()
        {
            _barView.DisableView();
        }
    }
}
