using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour{
    [Header("Inscribed")]

    public GameObject applePrefab;
    public GameObject bombPrefab;
    public float bombChance = 0.2f;
    public float speed = 1f;

    public float leftAndRightEdge = 10f;

    public float chanceDirChance = 0.1f;

    public float appleDropDelay = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke( "DropApple", 2f);
    }

    void DropApple(){
        bool isBomb = Random.value < bombChance;
        GameObject prefab = isBomb ? bombPrefab : applePrefab;

        GameObject apple = Instantiate<GameObject>(prefab);
        apple.transform.position = transform.position;
        Invoke( "DropApple", appleDropDelay);
    }

    // Update is called once per frame
    void Update()
    {
      Vector3 pos = transform.position;

      pos.x += speed * Time.deltaTime;

      transform.position = pos;

        if (pos.x < -leftAndRightEdge)
        {
            speed = Mathf.Abs(speed);
        }
        else if (pos.x > leftAndRightEdge)
        {
            speed = -Mathf.Abs(speed);
        }
        speed += 0.5f * Mathf.Sign(speed) * Time.deltaTime;
    }
     void FixedUpdate(){
          if (Random.value < chanceDirChance){
                speed *= -1f;
          }
    }
    void OnDestroy()
    {
        CancelInvoke();
    }
}
