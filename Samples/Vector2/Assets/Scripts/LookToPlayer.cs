using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookToPlayer : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] bool isLookToMouse = false;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 target;

        if (isLookToMouse)
        {
            target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        else
        {
            target = player.transform.position;
        }

        Vector2 source = transform.position;
        Vector2 between = target - source;
        float distance = between.magnitude;
        Vector2 direction = between.normalized;
        transform.up = direction;
    }
}
