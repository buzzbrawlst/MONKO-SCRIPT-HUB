using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Ownership-based network grabbable. Call TryGrab(handAnchor), then
    /// Release(handVelocity, handAngularVelocity).
    /// Configure the PhotonView Ownership Transfer option as Takeover.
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
        private Vector3 targetVelocity;
        private Vector3 targetAngularVelocity;
        private bool networkGrabbed;
        private bool hasReceivedState;

        public bool IsGrabbed => networkGrabbed;

        private void Awake()
        {
            photonView = GetComponent<PhotonView>();
            body = GetComponent<Rigidbody>();
            targetPosition = body.position;
            targetRotation = body.rotation;
        }

        public bool TryGrab(Transform handAnchor)
        {
            if (handAnchor == null || !PhotonNetwork.InRoom || networkGrabbed)
                return false;

            if (!photonView.IsMine)
            {
                if (photonView.OwnershipTransfer == OwnershipOption.Fixed)
                    return false;

                photonView.TransferOwnership(PhotonNetwork.LocalPlayer);
            }

            localHandAnchor = handAnchor;
            networkGrabbed = true;
            return true;
        }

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

            if (!hasReceivedState) return;

            float pt = 1f - Mathf.Exp(-positionLerpSpeed * Time.deltaTime);
            float rt = 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime);

            if (networkGrabbed)
            {
                body.isKinematic = true;
                body.position = Vector3.Lerp(body.position, targetPosition, pt);
                body.rotation = Quaternion.Slerp(body.rotation, targetRotation, rt);
            }
            else
            {
                body.isKinematic = false;
                body.position = Vector3.Lerp(body.position, targetPosition, pt);
                body.rotation = Quaternion.Slerp(body.rotation, targetRotation, rt);
                body.velocity = Vector3.Lerp(body.velocity, targetVelocity, pt);
                body.angularVelocity = Vector3.Lerp(body.angularVelocity, targetAngularVelocity, pt);
            }
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(body.position);
                stream.SendNext(body.rotation);
                stream.SendNext(body.velocity);
                stream.SendNext(body.angularVelocity);
                stream.SendNext(networkGrabbed);
            }
            else
            {
                targetPosition = (Vector3)stream.ReceiveNext();
                targetRotation = (Quaternion)stream.ReceiveNext();
                targetVelocity = (Vector3)stream.ReceiveNext();
                targetAngularVelocity = (Vector3)stream.ReceiveNext();
                networkGrabbed = (bool)stream.ReceiveNext();
                hasReceivedState = true;
            }
        }
    }
}