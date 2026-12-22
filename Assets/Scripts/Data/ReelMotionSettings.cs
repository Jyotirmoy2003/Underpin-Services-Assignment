using UnityEngine;

namespace SlotGame.Data
{
    /// <summary>Feel of the reels. Distances are measured in symbols, so they do not depend on resolution.</summary>
    [CreateAssetMenu(menuName = "Slot Game/Reel Motion", fileName = "ReelMotionSettings")]
    public sealed class ReelMotionSettings : ScriptableObject
    {
        [Header("Start")]
        [Tooltip("How far a reel pulls back before it launches.")]
        [Min(0f)] public float WindUpDistance = 0.25f;
        [Min(0.01f)] public float WindUpDuration = 0.14f;
        [Min(0.01f)] public float AccelerationDuration = 0.3f;

        [Header("Spin")]
        [Tooltip("Symbols per second at full speed.")]
        [Min(1f)] public float TopSpeed = 24f;
        [Tooltip("Time at full speed before the first reel starts to stop.")]
        [Min(0f)] public float SpinDuration = 0.7f;
        [Tooltip("Delay between one reel stopping and the next one braking.")]
        [Min(0f)] public float StopInterval = 0.1f;

        [Header("Stop")]
        [Min(1f)] public float BrakingDistance = 5f;
        [Tooltip("Used for the last reel while the others already match, to build tension.")]
        [Min(1f)] public float SuspenseBrakingDistance = 17f;
        [Min(0f)] public float OvershootDistance = 0.2f;
        [Min(0.01f)] public float SettleDuration = 0.2f;

        [Header("Motion blur")]
        [Tooltip("Extra vertical stretch of the symbols at top speed.")]
        [Range(0f, 1f)] public float SpeedStretch = 0.3f;
        [Range(0f, 1f)] public float TopSpeedAlpha = 0.75f;
    }
}
