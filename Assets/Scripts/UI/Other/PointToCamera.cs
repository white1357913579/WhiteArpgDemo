using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointToCamera : MonoBehaviour
{
    public Transform cam;

    private void OnEnable()
    {
        cam = Camera.main.transform;
    }

    void Update()
    {
        if (cam != null)
        {
            transform.LookAt(transform.position + cam.forward);
        }
    }
}
