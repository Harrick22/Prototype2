using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parralax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parralaxSpeed = 0.05f;
    
    private float imageWidth;
    private Transform[] backgrounds;
    private Vector3 lastCameraPos;

    void Start()
    {
        backgrounds = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            backgrounds[i] = transform.GetChild(i);
        }

        imageWidth = backgrounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
       // Debug.Log(name + " width: " + imageWidth, this);

        // place them side by side: left, middle, right
        Vector3 middle = backgrounds[1].position;
        for (int i = 0; i < 3; i++)
        {
            backgrounds[i].position = middle + Vector3.right * ((i - 1) * imageWidth);
        }

        lastCameraPos = cameraTransform.position;

        foreach (Transform bg in backgrounds)
        {
            SpriteRenderer sr = bg.GetComponent<SpriteRenderer>();
           // Debug.Log(name + " > " + bg.name +
                    //  " | width " + sr.bounds.size.x +
                    //  " | x " + bg.position.x, bg);
        }


        // backgrounds = new Transform[3];
        // backgrounds[0] = transform.GetChild(0);
        //backgrounds[1] = transform.GetChild(1);
        // backgrounds[2] = transform.GetChild(2);

        // imageWidth = backgrounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
        // Debug.Log("Background width: " + imageWidth);

        // lastCameraPos = cameraTransform.position;
    }

    private void LateUpdate()
    {
        float camX = cameraTransform.position.x;
        transform.position += Vector3.right * ((camX - lastCameraPos.x) * parralaxSpeed);
        lastCameraPos = cameraTransform.position;

        float loopWidth = imageWidth * 3f;
        foreach (Transform bg in backgrounds)
        {
            float loops = Mathf.Round((camX - bg.position.x) / loopWidth);
            bg.position += Vector3.right * (loops * loopWidth);
        }
    }
}
