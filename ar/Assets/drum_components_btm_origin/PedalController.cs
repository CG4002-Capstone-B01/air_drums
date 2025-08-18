using UnityEngine;
using System.Collections;

public class PedalController : MonoBehaviour
{
    [Header("Pedal Parts (Assign in Inspector)")]
    public Transform pedalFootRestPivot;   // Pivot object at hinge of foot rest
    public Transform pedalBeaterPivot;     // Pivot object at hinge of beater

    [Header("Foot Rest Settings")]
    public float footRestUpAngle = 0f;         // Resting angle (foot up)
    public float footRestDownAngle = -25f;     // Angle when pressed
    public float footRestMoveSpeed = 6f;       // Speed for return
    public float footRestStrikeMultiplier = 12f; // Strike speed scales with velocity

    [Header("Beater Settings")]
    public float beaterRestAngle = -45f;       // Angle back (resting)
    public float beaterHitAngle = 20f;         // Angle forward hitting drum
    public float beaterMoveSpeed = 8f;         // Speed for return
    public float beaterStrikeMultiplier = 16f; // Strike speed scales with velocity

    [Header("Audio")]
    public AudioClip bassDrumClip;
    private AudioSource audioSource;

    private Coroutine currentRoutine;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// Trigger a pedal hit from outside (e.g. DrumInputManager).
    /// </summary>
    public void HandlePedalHit(float velocity)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(HitBassDrum(velocity));
    }


    private IEnumerator HitBassDrum(float velocity)
    {
        // --- FOOT REST MOTION ---
        float startFoot = pedalFootRestPivot.localEulerAngles.x;
        float strikeFoot = footRestDownAngle;
        float t = 0f;
        float strikeSpeed = Mathf.Lerp(footRestMoveSpeed, footRestStrikeMultiplier, velocity);

        while (t < 1f)
        {
            t += Time.deltaTime * strikeSpeed;
            float angle = Mathf.LerpAngle(startFoot, strikeFoot, t);
            pedalFootRestPivot.localEulerAngles = new Vector3(angle, 0, 0);

            // Map footboard to beater simultaneously
            float footT = Mathf.InverseLerp(footRestUpAngle, footRestDownAngle, angle);
            float beaterTarget = Mathf.Lerp(beaterRestAngle, beaterHitAngle, footT);
            float beaterAngle = Mathf.LerpAngle(pedalBeaterPivot.localEulerAngles.x, beaterTarget, t);
            pedalBeaterPivot.localEulerAngles = new Vector3(beaterAngle, 0, 0);

            yield return null;
        }

        // --- PLAY SOUND ---
        if (bassDrumClip != null)
            audioSource.PlayOneShot(bassDrumClip, velocity);

        // --- RETURN TO RESTING POSITION ---
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * footRestMoveSpeed;
            float angle = Mathf.LerpAngle(pedalFootRestPivot.localEulerAngles.x, footRestUpAngle, t);
            pedalFootRestPivot.localEulerAngles = new Vector3(angle, 0, 0);

            float beaterAngle = Mathf.LerpAngle(pedalBeaterPivot.localEulerAngles.x, beaterRestAngle, t * beaterMoveSpeed);
            pedalBeaterPivot.localEulerAngles = new Vector3(beaterAngle, 0, 0);

            yield return null;
        }
    }
}
