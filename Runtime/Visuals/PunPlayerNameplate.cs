using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>Displays the Photon owner's nickname above a network avatar.</summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunPlayerNameplate : MonoBehaviour
    {
        [SerializeField] private TextMesh nameText;
        [SerializeField] private Transform billboard;
        [SerializeField] private bool faceMainCamera = true;
        [SerializeField] private string fallbackName = "Player";

        private PhotonView photonView;
        private string lastDisplayedName;

        private void Awake()
        {
            photonView = GetComponent<PhotonView>();
            if (billboard == null && nameText != null)
                billboard = nameText.transform;
        }

        private void LateUpdate()
        {
            UpdateName();

            if (!faceMainCamera || billboard == null || Camera.main == null)
                return;

            Vector3 direction = Camera.main.transform.position - billboard.position;
            if (direction.sqrMagnitude > 0.0001f)
                billboard.rotation = Quaternion.LookRotation(direction);
        }

        private void UpdateName()
        {
            if (nameText == null || photonView.Owner == null)
                return;

            string playerName = photonView.Owner.NickName;
            if (string.IsNullOrWhiteSpace(playerName))
                playerName = fallbackName;

            if (playerName == lastDisplayedName)
                return;

            lastDisplayedName = playerName;
            nameText.text = playerName;
        }
    }
}