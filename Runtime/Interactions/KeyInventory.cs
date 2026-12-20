using System.Collections.Generic;
using UnityEngine;

/// <summary>Local key storage. Add one to the player object that enters key/lock triggers.</summary>
public class KeyInventory : MonoBehaviour
{
    private readonly HashSet<string> keys = new HashSet<string>();
    public bool AddKey(string keyId)
    {
        if (string.IsNullOrWhiteSpace(keyId)) return false;
        return keys.Add(keyId);
    }
    public bool HasKey(string keyId) => !string.IsNullOrWhiteSpace(keyId) && keys.Contains(keyId);
    public bool ConsumeKey(string keyId) => !string.IsNullOrWhiteSpace(keyId) && keys.Remove(keyId);
    public void ClearKeys() => keys.Clear();
}