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

    [SerializeField] private float speedMovingBack = 3f;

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
            transform.position += (Vector3.right + Vector3.forward + Vector3.up * 0.3f) * (Time.deltaTime * speedMovingBack);
        }
    }
}
