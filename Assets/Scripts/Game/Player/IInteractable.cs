using UnityEngine;

namespace PFGame.Player
{
    public interface IInteractable
    {
        public void ProcessInteractable();

        public void OnSelected();
    }
}
