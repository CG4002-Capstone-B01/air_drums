using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTapToPlaceObject : MonoBehaviour
{
    [Header("Objects")]
    public GameObject placementIndicator;
    public GameObject objectToPlace;

    [Header("Settings")]
    public float smoothSpeed = 0.3f; // Adjust for smoothing (0 = instant, 1 = very slow)

    private ARRaycastManager raycastManager;
    private Pose placementPose;
    private bool placementPoseIsValid = false;
    private bool objectPlaced = false;


    private void Start()
    {
        raycastManager = FindObjectOfType<ARRaycastManager>();
        if (placementIndicator != null)
            placementIndicator.SetActive(false); // Start hidden
    }

    private void Update()
    {
        UpdatePlacementPose();
        UpdatePlacementIndicator();

        if (!objectPlaced && placementPoseIsValid && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            PlaceObject();
        }
    }

    private void PlaceObject()
    {
        if (objectToPlace != null)
        {
            GameObject drumInstance = Instantiate(objectToPlace, placementPose.position, placementPose.rotation);
            objectPlaced = true; // prevent future placements

            // Enable drum input
            ARDrumInput drumInput = drumInstance.GetComponent<ARDrumInput>();
            if (drumInput != null)
                drumInput.enabled = true;  // Only active after placement
        }
    }

    private void UpdatePlacementIndicator()
    {
        if (placementIndicator == null) return;

        // Only show the indicator if placement pose is valid AND the object hasn't been placed yet
        placementIndicator.SetActive(placementPoseIsValid && !objectPlaced);

        if (placementPoseIsValid && !objectPlaced)
        {
            // Smoothly move the indicator to reduce jitter
            placementIndicator.transform.position = Vector3.Lerp(
                placementIndicator.transform.position, placementPose.position, smoothSpeed);

            placementIndicator.transform.rotation = Quaternion.Slerp(
                placementIndicator.transform.rotation, placementPose.rotation, smoothSpeed);
        }
    }


    private void UpdatePlacementPose()
    {
        if (raycastManager == null) return;

        Vector3 screenCenter = Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
        List<ARRaycastHit> hits = new List<ARRaycastHit>();

        // Prioritize planes, fallback to feature points
        raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon | TrackableType.FeaturePoint);

        placementPoseIsValid = hits.Count > 0;

        if (placementPoseIsValid)
        {
            placementPose = hits[0].pose;

            // Keep object facing the camera horizontally
            Vector3 cameraForward = Camera.main.transform.forward;
            Vector3 cameraBearing = new Vector3(cameraForward.x, 0, cameraForward.z).normalized;
            placementPose.rotation = Quaternion.LookRotation(cameraBearing);
        }
        else
        {
            // Optional: show indicator 1m in front of camera if no hits
            placementPose = new Pose(
                Camera.main.transform.position + Camera.main.transform.forward * 1.0f,
                Quaternion.LookRotation(Camera.main.transform.forward));
            placementPoseIsValid = true;
        }
    }
}
