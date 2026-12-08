using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatPointBase : MonoBehaviour
{
    public float destoryTime;

    public Transform cam;

    private void OnEnable()
    {
        cam = Camera.main.transform;
    }
    void Start()
    {
        Destroy(gameObject,destoryTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (cam != null)
        {
            transform.LookAt(transform.position + cam.forward);
        }
    }
}
