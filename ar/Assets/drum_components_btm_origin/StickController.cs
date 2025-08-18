using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StickController : MonoBehaviour
{
    public Transform pivot;          // StickLeftPivot or StickRightPivot
    public Transform restingPoint;   // Stick resting position
    public float moveSpeed = 10f;    // Speed for returning
    public float strikeSpeedMultiplier = 20f; // Scale strike speed with velocity
    public AudioClip snareClip;
    public AudioClip tomClip;
    public AudioClip crashClip;
    public AudioClip rideClip;
    private AudioSource audioSource;

    private Coroutine currentHitRoutine;

    // Direct references to hit points
    public Transform snareHitPoint;
    public Transform tomHitPoint;
    public Transform crashCymbalHitPoint;
    public Transform rideCymbalHitPoint;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false; // don’t play automatically
    }

    public void HandleDrumHit(string stickSide, string drumType, float velocity)
    {
        // Only respond to this stick
        if ((stickSide == "left" && pivot.name.Contains("Left")) ||
            (stickSide == "right" && pivot.name.Contains("Right")))
        {
            Transform hitPoint = null;
            switch (drumType)
            {
                case "Snare":
                    hitPoint = snareHitPoint;
                    break;
                case "Tom":
                    hitPoint = tomHitPoint;
                    break;
                case "CrashCymbal":
                    hitPoint = crashCymbalHitPoint;
                    break;
                case "RideCymbal":
                    hitPoint = rideCymbalHitPoint;
                    break;
            }
            if (hitPoint != null)
            {
                // Stop previous hit of this stick only
                if (currentHitRoutine != null)
                    StopCoroutine(currentHitRoutine);

                currentHitRoutine = StartCoroutine(HitDrum(hitPoint.position, drumType, velocity));
            }
        }
    }

    private IEnumerator HitDrum(Vector3 hitPos, string drumType, float velocity)
    {
        Vector3 startPos = pivot.position;
        Vector3 strikePos = hitPos;

        // Move down to hitpoint (speed depends on velocity)
        float t = 0f;
        float strikeSpeed = Mathf.Lerp(10f, strikeSpeedMultiplier, velocity);
        while (t < 1f)
        {
            t += Time.deltaTime * strikeSpeed;
            pivot.position = Vector3.Lerp(startPos, strikePos, t);
            yield return null;
        }

        switch (drumType)
        {
            case "Snare":
                audioSource.volume = 1.0f;
                audioSource.PlayOneShot(snareClip, velocity);
                break;
            case "Tom":
                audioSource.volume = 0.7f;
                audioSource.PlayOneShot(tomClip, velocity);
                break;
            case "CrashCymbal":
                audioSource.volume = 0.7f;
                audioSource.PlayOneShot(crashClip, velocity);
                break;
            case "RideCymbal":
                audioSource.volume = 0.7f;
                audioSource.PlayOneShot(rideClip, velocity);
                break;
        }

        // Return to resting position
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            pivot.position = Vector3.Lerp(pivot.position, restingPoint.position, t);
            yield return null;
        }
    }
}
