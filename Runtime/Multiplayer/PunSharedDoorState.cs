using Photon.Pun;
using UnityEngine;
using UnityEngine.Events;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Master Client-authoritative shared door. Add this PhotonView to the
    /// door root and assign a hinge pivot. Call RequestToggle from an in-range
    /// local interaction. Remote clients only render the replicated rotation.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunSharedDoorState : MonoBehaviourPun, IPunObservable
    {
        [SerializeField] private Transform hinge;
        [SerializeField] private Vector3 closedEuler;
        [SerializeField] private Vector3 openEuler = new Vector3(0f, 90f, 0f);
        [SerializeField, Min(0.1f)] private float degreesPerSecond = 180f;
        [SerializeField] private UnityEvent onOpened;
        [SerializeField] private UnityEvent onClosed;

        private bool isOpen;
        private Quaternion targetRotation;
        private bool initialised;

        private void Awake()
        {
            if (hinge == null) hinge = transform;
            targetRotation = Quaternion.Euler(closedEuler);
            hinge.localRotation = targetRotation;
        }

        public void RequestToggle()
        {
            if (!PhotonNetwork.InRoom) return;
            photonView.RPC(nameof(RequestToggleOnMaster), RpcTarget.MasterClient);
        }

        [PunRPC]
        private void RequestToggleOnMaster(PhotonMessageInfo info)
        {
            if (!PhotonNetwork.IsMasterClient || info.Sender == null) return;
            SetOpen(!isOpen);
        }

        private void SetOpen(bool value)
        {
            if (isOpen == value) return;
            isOpen = value;
            targetRotation = Quaternion.Euler(isOpen ? openEuler : closedEuler);
            if (isOpen) onOpened?.Invoke(); else onClosed?.Invoke();
        }

        private void Update()
        {
            if (PhotonNetwork.IsMasterClient)
            {
                Quaternion target = Quaternion.Euler(isOpen ? openEuler : closedEuler);
                hinge.localRotation = Quaternion.RotateTowards(hinge.localRotation, target, degreesPerSecond * Time.deltaTime);
            }
            else if (initialised)
            {
                hinge.localRotation = Quaternion.RotateTowards(hinge.localRotation, targetRotation, degreesPerSecond * Time.deltaTime);
            }
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting && PhotonNetwork.IsMasterClient)
            {
                stream.SendNext(isOpen);
                stream.SendNext(hinge.localRotation);
            }
            else if (!stream.IsWriting)
            {
                bool receivedOpen = (bool)stream.ReceiveNext();
                targetRotation = (Quaternion)stream.ReceiveNext();
                if (!initialised || receivedOpen != isOpen)
                {
                    isOpen = receivedOpen;
                    initialised = true;
                    if (isOpen) onOpened?.Invoke(); else onClosed?.Invoke();
                }
            }
        }
    }
}