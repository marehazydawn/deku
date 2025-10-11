using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(CinemachineFreeLook))]
public class OOTCameraAdvanced : MonoBehaviour
{
    float yaw; // camera orbit angle in degrees
    float characterTurnRate = 100.0f;

    public Transform target;
    private PlayerActor pA;
    private MovementJumpGravity mJG;
    public float turnFollowSpeed = 5.0f;
    private CinemachineFreeLook freeLook;

    void Awake()
    {
        freeLook = GetComponent<CinemachineFreeLook>();
        pA = GetComponentInParent<PlayerActor>();
        mJG = (MovementJumpGravity)pA.state[(int)PlayerActor.StateIndex.WALKING];

        freeLook.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;
        freeLook.m_YAxis.m_InputAxisName = "";   // disable built-in input
    }
    // constants
    public float maxTurnSpeed = 120f; // deg/sec
    public float clampDelta   = 90f;  // limit how far we chase per update

    void LateUpdate()
    {
        // ... your guards (state, run, s window) ...
        if (pA.stateIndex == PlayerActor.StateIndex.WALKING)
        {
            if (mJG.isRun)
            {
                rotate();
                distance();
            }
            else if(mJG.isIdle)
            {
                DelayedAngleWeightedTurn();
            }
        }
    }

    void rotate()
    {
        float current = freeLook.m_XAxis.Value;
        float targetYaw = target.eulerAngles.y;

        // 1) work in relative space
        float delta = Mathf.DeltaAngle(current, targetYaw);

        if (delta <= 135 && delta >= -135)
        {
            // 2) limit how far we try to chase this frame (prevents mid-facing surge)
            delta = Mathf.Clamp(delta, -clampDelta, clampDelta);
            float limitedTarget = current + delta;

            // 3) keep your LerpAngle "feel"
            float lerped = Mathf.LerpAngle(current, limitedTarget, turnFollowSpeed * Time.deltaTime);

            // 4) cap the actual step to a constant angular speed
            float maxStep = maxTurnSpeed * Time.deltaTime;
            float step = Mathf.Clamp(Mathf.DeltaAngle(current, lerped), -maxStep, maxStep);

            freeLook.m_XAxis.Value = Mathf.Repeat(current + step, 360f);
        }
    }

    float yFollowSpeed = 2;

    void distance()
    {
        // Example: map “facing camera” → lower rig, “away” → upper rig
        Vector3 camFwd = (target.position - freeLook.State.FinalPosition);
        camFwd.y = 0; camFwd.Normalize();
        Vector3 targFwd = target.forward; targFwd.y = 0; targFwd.Normalize();
        float dot = Vector3.Dot(targFwd, camFwd);   // -1..1

        float targetY = Mathf.InverseLerp(-1f, 1f, dot); // 0..1
        float yT = 1f - Mathf.Exp(-yFollowSpeed * Time.deltaTime); // smoothing
        freeLook.m_YAxis.Value = Mathf.Lerp(freeLook.m_YAxis.Value, targetY, yT);
    }

    [Header("Delay")]
    public float recenterDelay = 1.5f;     // seconds
    public float angleDeadZone = 2f;       // deg; treat as aligned

    [Header("Follow Feel")]
    public float baseFollowHz = 2.0f;      // baseline responsiveness
    public float angleBoost = 1.5f;        // extra speed at large angles
    public float maxLerpPerSec = 0.9f;     // safety cap (0..1 per second)

    float delayTimer;
    float lastCharYaw;

    void DelayedAngleWeightedTurn()
    {
        float charYaw = target.eulerAngles.y;
        float camYaw  = freeLook.m_XAxis.Value;

        // angle difference [-180,180]
        float d = Mathf.DeltaAngle(camYaw, charYaw);
        float ad = Mathf.Abs(d);

        // reset delay when character keeps turning meaningfully
        if (Mathf.Abs(Mathf.DeltaAngle(lastCharYaw, charYaw)) > 0.1f)
            delayTimer = 0f;
        else
            delayTimer += Time.deltaTime;
        lastCharYaw = charYaw;
        
        if (ad <= angleDeadZone) return;      // already aligned

        if (delayTimer < recenterDelay) return; // still waiting

        // angle-weighted smoothing: faster for big angles, eases near target
        // convert Hz to exponential smoothing factor
        float hz = baseFollowHz * (1f + angleBoost * Mathf.Clamp01(ad / 180f));
        float t = 1f - Mathf.Exp(-hz * Time.deltaTime);
        t = Mathf.Min(t, maxLerpPerSec * Time.deltaTime); // safety cap

        freeLook.m_XAxis.Value = Mathf.LerpAngle(camYaw, charYaw, t);
    }
}
