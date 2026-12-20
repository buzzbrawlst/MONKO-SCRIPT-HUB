using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Synchronises the network avatar root, head and hand visual poses.
    /// Attach this to the same GameObject as the PhotonView.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class NetworkAvatarPoseSync : MonoBehaviour, IPunObservable
    {
        [Header("Avatar Visuals")]
        [SerializeField] private Transform avatarRoot;
        [SerializeField] private Transform head;
        [SerializeField] private Transform leftHand;
        [SerializeField] private Transform rightHand;

        [Header("Interpolation")]
        [SerializeField, Min(0f)] private float positionLerpSpeed = 18f;
        [SerializeField, Min(0f)] private float rotationLerpSpeed = 18f;

        private PhotonView photonView;
        private Vector3 targetRootPosition;
        private Quaternion targetRootRotation;
        private Vector3 targetHeadPosition;
        private Quaternion targetHeadRotation;
        private Vector3 targetLeftHandPosition;
        private Quaternion targetLeftHandRotation;
        private Vector3 targetRightHandPosition;
        private Quaternion targetRightHandRotation;
        private bool hasReceivedPose;

        private void Awake()
        {
            photonView = GetComponent<PhotonView>();
            if (avatarRoot == null) avatarRoot = transform;
            CacheCurrentPoseAsTarget();
        }

        private void Update()
        {
            if (photonView.IsMine || !hasReceivedPose) return;

            float pt = 1f - Mathf.Exp(-positionLerpSpeed * Time.deltaTime);
            float rt = 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime);

            avatarRoot.position = Vector3.Lerp(avatarRoot.position, targetRootPosition, pt);
            avatarRoot.rotation = Quaternion.Slerp(avatarRoot.rotation, targetRootRotation, rt);

            ApplyLocalPose(head, targetHeadPosition, targetHeadRotation, pt, rt);
            ApplyLocalPose(leftHand, targetLeftHandPosition, targetLeftHandRotation, pt, rt);
            ApplyLocalPose(rightHand, targetRightHandPosition, targetRightHandRotation, pt, rt);
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(avatarRoot.position);
                stream.SendNext(avatarRoot.rotation);
                SendLocalPose(stream, head);
                SendLocalPose(stream, leftHand);
                SendLocalPose(stream, rightHand);
            }
            else
            {
                targetRootPosition = (Vector3)stream.ReceiveNext();
                targetRootRotation = (Quaternion)stream.ReceiveNext();
                ReceiveLocalPose(stream, out targetHeadPosition, out targetHeadRotation);
                ReceiveLocalPose(stream, out targetLeftHandPosition, out targetLeftHandRotation);
                ReceiveLocalPose(stream, out targetRightHandPosition, out targetRightHandRotation);
                hasReceivedPose = true;
            }
        }

        private static void SendLocalPose(PhotonStream stream, Transform target)
        {
            stream.SendNext(target != null ? target.localPosition : Vector3.zero);
            stream.SendNext(target != null ? target.localRotation : Quaternion.identity);
        }

        private static void ReceiveLocalPose(PhotonStream stream, out Vector3 p, out Quaternion r)
        {
            p = (Vector3)stream.ReceiveNext();
            r = (Quaternion)stream.ReceiveNext();
        }

        private static void ApplyLocalPose(Transform target, Vector3 p, Quaternion r, float pt, float rt)
        {
            if (target == null) return;
            target.localPosition = Vector3.Lerp(target.localPosition, p, pt);
            target.localRotation = Quaternion.Slerp(target.localRotation, r, rt);
        }

        private void CacheCurrentPoseAsTarget()
        {
            targetRootPosition = avatarRoot.position;
            targetRootRotation = avatarRoot.rotation;
            CacheLocalPose(head, out targetHeadPosition, out targetHeadRotation);
            CacheLocalPose(leftHand, out targetLeftHandPosition, out targetLeftHandRotation);
            CacheLocalPose(rightHand, out targetRightHandPosition, out targetRightHandRotation);
        }

        private static void CacheLocalPose(Transform target, out Vector3 p, out Quaternion r)
        {
            p = target != null ? target.localPosition : Vector3.zero;
            r = target != null ? target.localRotation : Quaternion.identity;
        }
    }
}