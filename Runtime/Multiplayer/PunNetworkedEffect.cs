using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>Broadcasts a one-shot particle/audio effect to all room clients.</summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunNetworkedEffect : MonoBehaviourPun
    {
        [SerializeField] private ParticleSystem particles;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private bool useWorldPosition;
        [SerializeField] private Transform effectPoint;

        public void PlayForEveryone()
        {
            if (!PhotonNetwork.InRoom) return;
            Vector3 position = effectPoint != null ? effectPoint.position : transform.position;
            photonView.RPC(nameof(PlayRemoteEffect), RpcTarget.All, position);
        }

        [PunRPC]
        private void PlayRemoteEffect(Vector3 position)
        {
            if (useWorldPosition && particles != null)
                particles.transform.position = position;
            if (particles != null) particles.Play(true);
            if (audioSource != null) audioSource.Play();
        }
    }
}