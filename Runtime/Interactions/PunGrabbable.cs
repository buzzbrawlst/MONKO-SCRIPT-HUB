using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Ownership-based network grabbable. Call TryGrab(handAnchor), then
    /// Release(handVelocity, handAngularVelocity).
    /// Configure the PhotonView Ownership Transfer option as Takeover.
    /// Remote copies are kinematic and follow the owner's replicated pose.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PunGrabbable : MonoBehaviour, IPunObservable
    {
        [Header("Grip")]
        [SerializeField] private Vector3 gripPositionOffset;
        [SerializeField] private Vector3 gripRotationOffset;

        [Header("Remote Smoothing")]
        [SerializeField, Min(0f)] private float positionLerpSpeed = 20f;
        [SerializeField, Min(0f)] private float rotationLerpSpeed = 20f;

        private PhotonView photonView;
        private Rigidbody body;
        private Transform localHandAnchor;
        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private bool networkGrabbed;
        private bool hasReceivedState;

        public bool IsGrabbed => networkGrabbed;

        private void Awake()
        {
            photonView = GetComponent<PhotonView>();
            body = GetComponent<Rigidbody>();
            targetPosition = body.position;
            targetRotation = body.rotation;

            // Remote copies are presentation-only; never simulate the same
            // networked rigidbody independently on every client.
            if (!photonView.IsMine)
                body.isKinematic = true;
        }

        /// <summary>
        /// Attempts to take ownership and attach this object to a local hand.
        /// Requires PhotonView Ownership Transfer = Takeover.
        /// </summary>
        public bool TryGrab(Transform handAnchor)
        {
            if (handAnchor == null || !PhotonNetwork.InRoom || networkGrabbed)
                return false;

            if (!photonView.IsMine)
            {
                if (photonView.OwnershipTransfer != OwnershipOption.Takeover)
                {
                    Debug.LogWarning("PunGrabbable requires PhotonView Ownership Transfer = Takeover.", this);
                    return false;
                }

                photonView.TransferOwnership(PhotonNetwork.LocalPlayer);
            }

            localHandAnchor = handAnchor;
            networkGrabbed = true;
            return true;
        }

        /// <summary>
        /// Releases the object. Supply velocities measured from the tracked hand.
        /// </summary>
        public void Release(Vector3 handVelocity, Vector3 handAngularVelocity)
        {
            if (!photonView.IsMine || localHandAnchor == null)
                return;

            localHandAnchor = null;
            networkGrabbed = false;
            body.isKinematic = false;
            body.velocity = handVelocity;
            body.angularVelocity = handAngularVelocity;
        }

        private void Update()
        {
            if (photonView.IsMine)
            {
                if (localHandAnchor != null)
                {
                    body.isKinematic = true;
                    body.position = localHandAnchor.TransformPoint(gripPositionOffset);
                    body.rotation = localHandAnchor.rotation * Quaternion.Euler(gripRotationOffset);
                }
                return;
            }

            // Non-owners only display the latest network state. They do not
            // run their own physics simulation for this shared object.
            body.isKinematic = true;
            if (!hasReceivedState)
                return;

            float pt = 1f - Mathf.Exp(-positionLerpSpeed * Time.deltaTime);
            float rt = 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime);

            body.position = Vector3.Lerp(body.position, targetPosition, pt);
            body.rotation = Quaternion.Slerp(body.rotation, targetRotation, rt);
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(body.position);
                stream.SendNext(body.rotation);
                stream.SendNext(networkGrabbed);
            }
            else
            {
                targetPosition = (Vector3)stream.ReceiveNext();
                targetRotation = (Quaternion)stream.ReceiveNext();
                networkGrabbed = (bool)stream.ReceiveNext();
                hasReceivedState = true;
            }
        }
    }
}