using System.Collections;
using System.Text;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Monko.ScriptHub
{
    /// <summary>Local UI feed for players joining and leaving the current room.</summary>
    public sealed class PunJoinLeaveFeed : MonoBehaviourPunCallbacks
    {
        [SerializeField] private Text feedText;
        [SerializeField, Min(1)] private int maxMessages = 4;
        [SerializeField, Min(1f)] private float messageLifetime = 5f;
        private readonly StringBuilder messages = new StringBuilder();
        private Coroutine clearRoutine;

        public override void OnPlayerEnteredRoom(Player newPlayer) => AddMessage(DisplayName(newPlayer) + " joined");
        public override void OnPlayerLeftRoom(Player otherPlayer) => AddMessage(DisplayName(otherPlayer) + " left");

        private static string DisplayName(Player player) =>
            string.IsNullOrEmpty(player.NickName) ? "Player" : player.NickName;

        private void AddMessage(string message)
        {
            if (feedText == null) return;
            string[] lines = messages.ToString().Split('\n');
            messages.Clear();
            int start = Mathf.Max(0, lines.Length - maxMessages + 1);
            for (int i = start; i < lines.Length; i++)
                if (!string.IsNullOrEmpty(lines[i])) messages.AppendLine(lines[i]);
            messages.Append(message);
            feedText.text = messages.ToString();
            if (clearRoutine != null) StopCoroutine(clearRoutine);
            clearRoutine = StartCoroutine(ClearAfterDelay());
        }

        private IEnumerator ClearAfterDelay()
        {
            yield return new WaitForSeconds(messageLifetime);
            messages.Clear();
            if (feedText != null) feedText.text = string.Empty;
            clearRoutine = null;
        }
    }
}