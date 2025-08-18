using UnityEngine;

public class DrumTest : MonoBehaviour
{
    public PedalController bassPedal;
    public StickController leftStick;
    public StickController rightStick;

    public Transform snareHitPoint;
    public Transform tomHitPoint;

    public Transform crashCymbalHitPoint;
    public Transform rideCymbalHitPoint;

    void Update()
    {
        // Press A to hit snare with left stick
        if (Input.GetKeyDown(KeyCode.A))
        {
            leftStick.HandleDrumHit("left", "Snare", 0.7f);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            leftStick.HandleDrumHit("left", "Tom", 0.6f);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            leftStick.HandleDrumHit("left", "CrashCymbal", 0.7f);
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            leftStick.HandleDrumHit("left", "RideCymbal", 0.6f);
        }

        // Press S to hit tom with right stick
        if (Input.GetKeyDown(KeyCode.Z))
        {
            rightStick.HandleDrumHit("right", "Tom", 0.5f);
        }

        // Add more keys for other drums if you want

        if (Input.GetKeyDown(KeyCode.X))
        {
            rightStick.HandleDrumHit("right", "Snare", 0.8f);
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            rightStick.HandleDrumHit("right", "CrashCymbal", 0.5f);
        }

        // Add more keys for other drums if you want

        if (Input.GetKeyDown(KeyCode.V))
        {
            rightStick.HandleDrumHit("right", "RideCymbal", 0.8f);
        }

        // --- BASS PEDAL INPUT ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            bassPedal.HandlePedalHit(0.9f); // velocity value can be adjusted or randomized
        }
    }
}
