using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Apple : MonoBehaviour
{
    public static float bottomY = -20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < bottomY)
        {
            ApplePicker apScript = Camera.main.GetComponent<ApplePicker>();
            if (gameObject.CompareTag("Apple"))
            {
                apScript.AppleMissed();
            }
            Destroy(gameObject);
        }
    }
}
