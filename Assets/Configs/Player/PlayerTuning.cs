// Assets/Configs/PlayerTuning.cs
using UnityEngine;

[CreateAssetMenu(menuName="Configs/Player Tuning")]
public class PlayerTuning : ScriptableObject {
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float airSpeed = 10f;
    public float airSpeedClamp = 0.1f;
    public float turnSpeed = 17.5f;
    public float turnSpeedAir = 7.5f;

    [Header("Animation Magnitudes")]
    public float idleMag = 0.1f;
    public float walkMag = 0.2f;
    public float runMag = 0.7f;
    public int idleFrames = 4;
    public int walkFrames = 4;

    [Header("Animation Params")]
    public float idleAnimParam = 0f;
    public float walkAnimParam = 0.7f;
    public float runAnimParam = 1f;

    [Header("Jump / Gravity")]
    public float jumpVelocity = 10f;
    public int jumpLockFrames = 3;
    public float gravity = -0.4f;
    public float groundedGravity = -4f;

    [Header("Interaction")]
    public float pushPower = 2f;
    public float throwPower = 250f;

    [Header("Shield")]
    public float shieldMaxAngle = 20f;
}
