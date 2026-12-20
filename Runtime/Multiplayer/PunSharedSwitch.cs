using Photon.Pun;
using UnityEngine;
using UnityEngine.Events;

namespace Monko.ScriptHub
{
    /// <summary>Master Client-authoritative replicated on/off switch.</summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunSharedSwitch : MonoBehaviourPun, IPunObservable
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Vector3 offEuler;
        [SerializeField] private Vector3 onEuler = new Vector3(0f, 0f, 35f);
        [SerializeField] private UnityEvent onTurnedOn;
        [SerializeField] private UnityEvent onTurnedOff;

        private bool isOn;
        private bool receivedInitialState;

        public bool IsOn => isOn;

        public void RequestToggle()
        {
            if (PhotonNetwork.InRoom)
                photonView.RPC(nameof(ToggleOnMaster), RpcTarget.MasterClient);
        }

        [PunRPC]
        private void ToggleOnMaster(PhotonMessageInfo info)
        {
            if (!PhotonNetwork.IsMasterClient || info.Sender == null) return;
            SetState(!isOn);
        }

        private void SetState(bool value)
        {
            if (isOn == value && receivedInitialState) return;
            isOn = value;
            receivedInitialState = true;
            ApplyVisual();
            if (isOn) onTurnedOn?.Invoke(); else onTurnedOff?.Invoke();
        }

        private void ApplyVisual()
        {
            if (visual != null) visual.localRotation = Quaternion.Euler(isOn ? onEuler : offEuler);
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting && PhotonNetwork.IsMasterClient) stream.SendNext(isOn);
            else if (!stream.IsWriting) SetState((bool)stream.ReceiveNext());
        }
    }
}