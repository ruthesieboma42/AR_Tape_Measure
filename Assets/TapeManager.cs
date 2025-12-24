using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

public class TapeManager : MonoBehaviour
{
    ARRaycastManager aRRaycastManager;
    public GameObject[] tapePoints;
    public GameObject reticle;
    public float distanceBetweenPoints = 0f;
    int currentTapePoint = 0;
    bool placementEnabled = true;
    public TMP_Text displayText;
    public LineRenderer line;
     
    // Start is called before the first frame update
    void Start()
    {
        aRRaycastManager = GetComponent<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        aRRaycastManager.Raycast(new Vector2(Screen.width / 2, Screen.height / 2), hits, TrackableType.PlaneWithinPolygon);
        //distanceBetweenPoints = Vector3.Distance(tapePoints[0].transform.position, tapePoints[1].transform.position);

        if (hits.Count > 0)
        {
            reticle.transform.position = hits[0].pose.position;
            reticle.transform.rotation = hits[0].pose.rotation;

            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)

            {
                if (currentTapePoint < 2)
                {
                    //place a tape point
                    PlacePoint(hits[0].pose.position, currentTapePoint);
                }

                placementEnabled = false;

            }
            else if (currentTapePoint > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
            {

                placementEnabled = true;
            }

            if (currentTapePoint > 2)
            {
                line.enabled = true;
                line.SetPosition(0, tapePoints[0].transform.position);
                line.SetPosition(1, tapePoints[1].transform.position);

            }

            distanceBetweenPoints = Vector3.Distance(tapePoints[0].transform.position, tapePoints[1].transform.position);
            displayText.text = distanceBetweenPoints.ToString();
        }
    }

        public void PlacePoint(Vector3 pointPosition, int pointIndex)
    {
        tapePoints[pointIndex].SetActive(true);
        tapePoints[pointIndex].transform.position = pointPosition;

        currentTapePoint = currentTapePoint + 1;
    }
}


