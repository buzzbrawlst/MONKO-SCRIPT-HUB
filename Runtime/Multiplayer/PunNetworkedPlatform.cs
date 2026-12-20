using Photon.Pun;
using UnityEngine;

namespace Monko.ScriptHub
{
    /// <summary>
    /// Master Client drives a looping platform path and streams its pose.
    /// Remote copies are visual-only. This does not automatically carry the
    /// GorillaLocomotion player; integrate rider movement separately.
    /// </summary>
    [RequireComponent(typeof(PhotonView))]
    public sealed class PunNetworkedPlatform : MonoBehaviourPun, IPunObservable
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField, Min(0.01f)] private float speed = 1f;
        [SerializeField] private bool rotateWithPath = true;
        [SerializeField, Min(0f)] private float remoteLerp = 12f;

        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private float progress;
        private int direction = 1;
        private bool receivedPose;

        private void Start()
        {
            if (pointA == null || pointB == null)
            {
                Debug.LogError("PunNetworkedPlatform needs Point A and Point B.", this);
                enabled = false;
                return;
            }
            transform.position = pointA.position;
            targetPosition = transform.position;
            targetRotation = transform.rotation;
        }

        private void Update()
        {
            if (PhotonNetwork.IsMasterClient)
            {
                progress += direction * speed * Time.deltaTime / Vector3.Distance(pointA.position, pointB.position).Max(0.01f);
                if (progress >= 1f) { progress = 1f; direction = -1; }
                if (progress <= 0f) { progress = 0f; direction = 1; }
                transform.position = Vector3.Lerp(pointA.position, pointB.position, progress);
                if (rotateWithPath)
                {
                    Vector3 travel = (pointB.position - pointA.position) * direction;
                    if (travel.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(travel.normalized, Vector3.up);
                }
            }
            else if (receivedPose)
            {
                float t = 1f - Mathf.Exp(-remoteLerp * Time.deltaTime);
                transform.position = Vector3.Lerp(transform.position, targetPosition, t);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, t);
            }
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting && PhotonNetwork.IsMasterClient)
            {
                stream.SendNext(transform.position);
                stream.SendNext(transform.rotation);
            }
            else if (!stream.IsWriting)
            {
                targetPosition = (Vector3)stream.ReceiveNext();
                targetRotation = (Quaternion)stream.ReceiveNext();
                receivedPose = true;
            }
        }
    }

    internal static class PunPlatformFloatExtensions
    {
        public static float Max(this float value, float minimum) => value < minimum ? minimum : value;
    }
}