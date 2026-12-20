using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>Broadcasts named Animator triggers to the room for avatar emotes.</summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunEmoteSync : MonoBehaviourPun
    {
        [SerializeField] private Animator avatarAnimator;
        [SerializeField] private string[] allowedTriggers = System.Array.Empty<string>();

        public void PlayEmote(int emoteIndex)
        {
            if (!PhotonNetwork.InRoom || allowedTriggers == null || emoteIndex < 0 || emoteIndex >= allowedTriggers.Length) return;
            photonView.RPC(nameof(PlayEmoteForAll), RpcTarget.All, emoteIndex);
        }

        [PunRPC]
        private void PlayEmoteForAll(int emoteIndex)
        {
            if (avatarAnimator == null || allowedTriggers == null || emoteIndex < 0 || emoteIndex >= allowedTriggers.Length) return;
            string trigger = allowedTriggers[emoteIndex];
            if (!string.IsNullOrEmpty(trigger)) avatarAnimator.SetTrigger(trigger);
        }
    }
}