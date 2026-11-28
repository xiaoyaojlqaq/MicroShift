using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRangeSet : MonoBehaviour
{
    CinemachineConfiner2D Cinemachine;
    // Start is called before the first frame update
    void Start()
    {
        Cinemachine = GetComponent<CinemachineConfiner2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Cinemachine.m_BoundingShape2D) Cinemachine.m_BoundingShape2D = GameObject.Find("cameraRange").GetComponent<PolygonCollider2D>();
    }
}
