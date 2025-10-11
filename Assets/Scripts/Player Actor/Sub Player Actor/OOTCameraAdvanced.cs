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
}
