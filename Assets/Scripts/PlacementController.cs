using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;

public class PlacementController : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject gameWorldPrefab;

    private bool _gamePlaced = false;
    private static readonly List<ARRaycastHit> Hits = new();

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameState.SCANNING) return;
        if (_gamePlaced) return;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase != TouchPhase.Began) return;

            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                return;

            TryPlaceGame(touch.position);
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            TryPlaceGame(Input.mousePosition);
        }
    }

    private void TryPlaceGame(Vector2 screenPosition)
    {
        if (raycastManager == null) return;

        if (!raycastManager.Raycast(screenPosition, Hits,
            TrackableType.PlaneWithinBounds)) return;

        Pose hitPose = Hits[0].pose;

        GameObject anchorGO = new GameObject("GameAnchor");
        ARAnchor anchor = anchorGO.AddComponent<ARAnchor>();
        anchor.transform.SetPositionAndRotation(
            hitPose.position,
            hitPose.rotation
        );

        if (gameWorldPrefab != null)
        {
            GameObject world = Instantiate(
                gameWorldPrefab,
                hitPose.position,
                hitPose.rotation
            );
            world.transform.SetParent(anchor.transform, true);
        }

        if (planeManager != null)
        {
            planeManager.enabled = false;
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);
        }

        _gamePlaced = true;

        if (SpawnManager.Instance != null)
            SpawnManager.Instance.SetSpawnCenter(anchor.transform);

        GameManager.Instance.TransitionToPLAYING();
    }
}