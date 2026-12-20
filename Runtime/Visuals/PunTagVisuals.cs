using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Broadcasts a tag-feedback visual to everyone in the room.
    /// Call BroadcastTagEffect only after your tag rules confirm a valid tag.
    /// This component handles visuals, not tag detection or game authority.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunTagVisuals : MonoBehaviour
    {
        [SerializeField] private ParticleSystem tagParticles;
        [SerializeField] private GameObject tagIndicator;
        [SerializeField, Min(0.05f)] private float indicatorDuration = 1.25f;

        private float indicatorTimer;

        /// <summary>Broadcasts the visual event to all clients in the room.</summary>
        public void BroadcastTagEffect()
        {
            if (!PhotonNetwork.InRoom)
                return;

            PhotonView view = GetComponent<PhotonView>();
            view.RPC(nameof(RPC_ShowTagEffect), RpcTarget.All);
        }

        [PunRPC]
        private void RPC_ShowTagEffect()
        {
            if (tagParticles != null)
                tagParticles.Play(true);

            if (tagIndicator != null)
            {
                tagIndicator.SetActive(true);
                indicatorTimer = indicatorDuration;
            }
        }

        private void Update()
        {
            if (tagIndicator == null || !tagIndicator.activeSelf)
                return;

            indicatorTimer -= Time.deltaTime;
            if (indicatorTimer <= 0f)
                tagIndicator.SetActive(false);
        }
    }
}
