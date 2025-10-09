using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(CinemachineFreeLook))]
public class OOTCameraAdvanced : MonoBehaviour
{
    [Header("Refs")]
    public Transform target;

    [Header("Radius")]
    public float minRadius = 2.0f;   // toward camera
    public float maxRadius = 6.0f;   // away from camera
    public float radiusSmooth = 0.2f;

    [Header("Height (per rig)")]
    // Height when target faces camera (front) and when facing away (behind)
    public float frontTop = 1.2f, behindTop = 3.0f;
    public float frontMid = 0.8f, behindMid = 2.0f;
    public float frontBot = 0.3f, behindBot = 1.0f;
    public float heightSmooth = 0.25f;

    [Header("Recenter Pulse (C-button feel)")]
    public KeyCode recenterKey = KeyCode.C;
    public float recenterTime = 0.25f;   // how fast to snap behind
    public float recenterPulse = 0.15f;  // how long to keep recenter enabled

    private CinemachineFreeLook fl;
    private float radiusVel;
    private float[] heightVel = new float[3];
    private float pulseTimer;

    public float noTurnConeDeg = 30f;     // degrees toward camera
    public float yawSpeedOutside = 300f;  // your normal X-axis speed
    public float yawSpeedInside = 0f;     // 0 = no turning in cone
    public float coneRadius = 1.8f;       // forced close radius in cone

    void Awake()
    {
        fl = GetComponent<CinemachineFreeLook>();

        fl.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;

        // Set baseline recenter config; we’ll pulse-enable it on demand
        fl.m_RecenterToTargetHeading.m_enabled = false;
        fl.m_RecenterToTargetHeading.m_WaitTime = 0f;
        fl.m_RecenterToTargetHeading.m_RecenteringTime = Mathf.Max(0.01f, recenterTime);

        // Optional: Y recenter to mid-height during pulse
        fl.m_YAxisRecentering.m_enabled = false;
        fl.m_YAxisRecentering.m_WaitTime = 0f;
        fl.m_YAxisRecentering.m_RecenteringTime = Mathf.Max(0.01f, recenterTime);
    }

    void LateUpdate()
    {

    }
}
