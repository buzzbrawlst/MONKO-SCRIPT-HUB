using UnityEngine;

namespace Monko.Horror
{
    /// <summary>Marks a trigger volume as a hiding location and tracks its occupant.</summary>
    [RequireComponent(typeof(Collider))]
    public class HidingSpot : MonoBehaviour
    {
        public string playerTag = "Player";
        public bool hidePlayerVisuals = true;
        public GameObject[] visualsToHide;

        private GameObject occupant;

        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(playerTag) || occupant != null) return;
            occupant = other.gameObject;
            if (hidePlayerVisuals)
                foreach (GameObject visual in visualsToHide)
                    if (visual != null) visual.SetActive(false);
        }

        private void OnTriggerExit(Collider other)
        {
            if (occupant == null || (other.gameObject != occupant && !other.transform.IsChildOf(occupant.transform))) return;
            ExitHidingSpot();
        }

        public bool IsOccupiedBy(GameObject player) => occupant == player;

        public void ExitHidingSpot()
        {
            occupant = null;
            foreach (GameObject visual in visualsToHide)
                if (visual != null) visual.SetActive(true);
        }
    }
}