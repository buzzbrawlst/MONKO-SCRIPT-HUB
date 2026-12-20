using Photon.Pun;
using UnityEngine;
using UnityEngine.Events;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Sends a button press to the Master Client, which rate-limits it and
    /// broadcasts a one-shot event. Use the event for doors, lights or alarms.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunSharedButton : MonoBehaviourPun
    {
        [SerializeField, Min(0f)] private float masterCooldown = 1f;
        [SerializeField] private UnityEvent onPressedLocally;
        [SerializeField] private UnityEvent onPressedByAnyone;
        private double nextAllowedPress;

        public void Press()
        {
            if (!PhotonNetwork.InRoom) return;
            onPressedLocally?.Invoke();
            photonView.RPC(nameof(RequestPress), RpcTarget.MasterClient);
        }

        [PunRPC]
        private void RequestPress(PhotonMessageInfo info)
        {
            if (!PhotonNetwork.IsMasterClient || info.Sender == null) return;
            if (PhotonNetwork.Time < nextAllowedPress) return;
            nextAllowedPress = PhotonNetwork.Time + masterCooldown;
            photonView.RPC(nameof(PlayPress), RpcTarget.All);
        }

        [PunRPC]
        private void PlayPress()
        {
            onPressedByAnyone?.Invoke();
        }
    }
}