using System.Text;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Monko.ScriptHub
{
    /// <summary>Simple room roster for a legacy Unity UI Text component.</summary>
    public sealed class PunRoomRoster : MonoBehaviourPunCallbacks
    {
        [SerializeField] private Text rosterText;
        [SerializeField] private bool showActorNumbers;

        private void OnEnable() => Refresh();
        public override void OnJoinedRoom() => Refresh();
        public override void OnPlayerEnteredRoom(Player newPlayer) => Refresh();
        public override void OnPlayerLeftRoom(Player otherPlayer) => Refresh();

        private void Refresh()
        {
            if (rosterText == null) return;
            if (!PhotonNetwork.InRoom) { rosterText.text = "Not in a room"; return; }
            StringBuilder builder = new StringBuilder();
            builder.Append("PLAYERS  ").Append(PhotonNetwork.CurrentRoom.PlayerCount).Append('/').Append(PhotonNetwork.CurrentRoom.MaxPlayers);
            foreach (Player player in PhotonNetwork.PlayerList)
            {
                builder.Append('\n').Append(player.IsLocal ? "• " : "  ");
                builder.Append(string.IsNullOrEmpty(player.NickName) ? "Player" : player.NickName);
                if (showActorNumbers) builder.Append("  #").Append(player.ActorNumber);
                if (player.IsMasterClient) builder.Append("  [HOST]");
            }
            rosterText.text = builder.ToString();
        }
    }
}