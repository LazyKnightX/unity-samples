using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookToPlayerSmooth : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] bool isLookToMouse = false;
    [SerializeField] bool isFastMode = false;
    [SerializeField] float rotationSpeed = 1f;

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
            Vector3 mousePos = Input.mousePosition;

            // 范围检查
            if (mousePos.x < 0 || mousePos.x > Screen.width ||
                mousePos.y < 0 || mousePos.y > Screen.height)
            {
                // 鼠标在窗口外，不处理
                return;
            }

            // inf 检查
            if (float.IsInfinity(mousePos.x) || float.IsInfinity(mousePos.y) ||
                float.IsNaN(mousePos.x) || float.IsNaN(mousePos.y))
            {
                return;
            }

            target = Camera.main.ScreenToWorldPoint(mousePos);
        }
        else
        {
            target = player.transform.position;
        }

        Vector2 source = transform.position;
        Vector2 direction = target - source; // not normalized

        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        targetAngle -= 90f; // -90f: 修正以正上方为朝向指向。 | 不修正时， 0° = 正右方。

        if (isFastMode)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
        }
        else
        {
            float currentAngle = transform.eulerAngles.z;
            float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime); // LerpAngle 可以用于平滑调整角度，用于实现炮塔的缓慢转向等功能。
            transform.rotation = Quaternion.Euler(0f, 0f, newAngle);
        }
    }
}
