using Photon.Pun;
using UnityEngine;
using UnityEngine.Events;

namespace Monko.ScriptHub
{
    /// <summary>One-time shared pickup controlled by the Master Client.</summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunSharedCollectible : MonoBehaviourPun, IPunObservable
    {
        [SerializeField] private GameObject visualRoot;
        [SerializeField] private Collider pickupCollider;
        [SerializeField] private UnityEvent onCollected;
        private bool collected;

        private void Awake()
        {
            if (visualRoot == null) visualRoot = gameObject;
            if (pickupCollider == null) pickupCollider = GetComponent<Collider>();
            ApplyCollectedState();
        }

        public void RequestCollect()
        {
            if (!PhotonNetwork.InRoom || collected) return;
            photonView.RPC(nameof(CollectOnMaster), RpcTarget.MasterClient);
        }

        [PunRPC]
        private void CollectOnMaster(PhotonMessageInfo info)
        {
            if (!PhotonNetwork.IsMasterClient || info.Sender == null || collected) return;
            collected = true;
            ApplyCollectedState();
            onCollected?.Invoke();
        }

        private void ApplyCollectedState()
        {
            if (visualRoot != null) visualRoot.SetActive(!collected);
            if (pickupCollider != null) pickupCollider.enabled = !collected;
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting && PhotonNetwork.IsMasterClient) stream.SendNext(collected);
            else if (!stream.IsWriting)
            {
                bool next = (bool)stream.ReceiveNext();
                if (next != collected)
                {
                    collected = next;
                    ApplyCollectedState();
                    if (collected) onCollected?.Invoke();
                }
            }
        }
    }
}