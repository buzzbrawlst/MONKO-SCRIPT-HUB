using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Synchronises a player's chosen avatar colour through Photon Custom Properties.
    /// Attach to the network avatar that owns the PhotonView.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunPlayerColourSync : MonoBehaviourPunCallbacks
    {
        private const string ColourProperty = "monkoAvatarColour";

        [SerializeField] private Renderer[] colourRenderers;
        [SerializeField] private Color fallbackColour = Color.white;

        private MaterialPropertyBlock propertyBlock;

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        private void Start()
        {
            ApplyOwnerColour();
        }

        /// <summary>Call on the local player's avatar to publish a new colour.</summary>
        public void SetLocalColour(Color colour)
        {
            if (!photonView.IsMine || !PhotonNetwork.InRoom)
                return;

            Vector3 rgb = new Vector3(colour.r, colour.g, colour.b);
            Hashtable properties = new Hashtable
            {
                { ColourProperty, rgb }
            };

            PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
            ApplyColour(colour);
        }

        public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
        {
            if (photonView.Owner == targetPlayer && changedProps.ContainsKey(ColourProperty))
                ApplyOwnerColour();
        }

        private void ApplyOwnerColour()
        {
            if (photonView.Owner == null ||
                !photonView.Owner.CustomProperties.TryGetValue(ColourProperty, out object value) ||
                !(value is Vector3 rgb))
            {
                ApplyColour(fallbackColour);
                return;
            }

            ApplyColour(new Color(rgb.x, rgb.y, rgb.z, 1f));
        }

        private void ApplyColour(Color colour)
        {
            if (colourRenderers == null)
                return;

            foreach (Renderer targetRenderer in colourRenderers)
            {
                if (targetRenderer == null)
                    continue;

                targetRenderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor("_Color", colour);
                propertyBlock.SetColor("_BaseColor", colour);
                targetRenderer.SetPropertyBlock(propertyBlock);
            }
        }
    }
}
