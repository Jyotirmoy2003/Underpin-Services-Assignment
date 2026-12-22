using System;
using UnityEngine;

namespace SlotGame.Gameplay
{
    /// <summary>Everything about the player that survives closing the game.</summary>
    [Serializable]
    public sealed class PlayerProgress
    {
        private const string SaveKey = "SlotGame.PlayerProgress";

        public long Balance;
        public double JackpotPool;
        public int FreeSpinsRemaining;
        public int FreeSpinBet;

        /// <summary>Returns the saved progress, or null when there is none or it is unreadable.</summary>
        public static PlayerProgress Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            try
            {
                var progress = JsonUtility.FromJson<PlayerProgress>(json);
                return progress != null && progress.Balance >= 0 ? progress : null;
            }
            catch (ArgumentException exception)
            {
                Debug.LogWarning($"Ignoring a damaged save: {exception.Message}");
                return null;
            }
        }

        public void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));

            // WebGL has no reliable quit event, so write to browser storage straight away.
            PlayerPrefs.Save();
        }
    }
}
