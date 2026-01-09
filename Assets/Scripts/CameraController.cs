using System;
using System.Collections;
using System.Numerics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform followingTarget;

    [SerializeField] private Vector3 gapTarget;
    private Vector3 lowerPos;
    private Vector3 higherPos = -Vector3.one;

    [SerializeField] private float speedMovingBack = 3f;
    [SerializeField] private float speedChangingSize = 0.3f;

    public float sceneWidth = 10;

    private void Start()
    {
        lowerPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.IsPlaying())
        {
            transform.position += (followingTarget.position - (transform.position - gapTarget)) * Time.deltaTime;
        }
        else if (Camera.main.WorldToScreenPoint(lowerPos).y <Screen.height * 0.1f)
        {
            if (higherPos.y < lowerPos.y)
            {
                higherPos = transform.position;
            }
            transform.position += (Vector3.right + Vector3.forward + Vector3.up * 0.3f) * (Time.deltaTime * speedMovingBack);

            if (Camera.main.WorldToScreenPoint(higherPos).y > Screen.height * 0.75f)
            {
                sceneWidth += speedChangingSize * Time.deltaTime;
            }
        }

        float unitsPerPixel = sceneWidth / Screen.width;

        float desiredHalfHeight = 0.5f * unitsPerPixel * Screen.height;

        Camera.main.orthographicSize = desiredHalfHeight;
    }
}
