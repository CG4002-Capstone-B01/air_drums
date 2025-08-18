using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ARDrumInput : MonoBehaviour
{
    public StickController leftStick;      // Left stick controller
    public StickController rightStick;     // Right stick controller
    public PedalController pedal;          // Bass drum pedal
    public float defaultVelocity = 1f;     // Tap strength

    private Camera arCamera;

    private void Start()
    {
        // Automatically find the AR Camera in the scene
        arCamera = Camera.main;
    }


    void Update()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began)
            {
                Ray ray = arCamera.ScreenPointToRay(touch.position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    Transform hitTransform = hit.collider.transform;
                    string drumName = hitTransform.name;

                    switch (drumName)
                    {
                        case "Snare":
                            leftStick.HandleDrumHit("left", "Snare", defaultVelocity);
                            break;

                        case "Tom":
                            rightStick.HandleDrumHit("right", "Tom", defaultVelocity);
                            break;

                        case "CrashCymbal":
                            rightStick.HandleDrumHit("right", "CrashCymbal", defaultVelocity);
                            break;

                        case "RideCymbal":
                            leftStick.HandleDrumHit("left", "RideCymbal", defaultVelocity);
                            break;

                        case "Bass":
                            pedal.HandlePedalHit(defaultVelocity);
                            break;
                    }
                }
            }
        }
    }
}

