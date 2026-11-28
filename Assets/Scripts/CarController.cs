using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    public float minSpeed = 12f;
    public float normalSpeed = 24f;
    public float maxSpeed = 38f;
    public float steerSpeed = 13f;
    public float roadHalfWidth = 5.5f;
    public float nitro = 100f;

    public List<Transform> wheels = new List<Transform>();
    public List<GameObject> nitroFlames = new List<GameObject>();

    public float currentSpeed { get; private set; }
    public bool isBoosting { get; private set; }

    void Start()
    {
        currentSpeed = normalSpeed;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float turn = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) turn -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) turn += 1f;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + turn * steerSpeed * Time.deltaTime, -roadHalfWidth, roadHalfWidth);
        transform.position = pos;

        Quaternion targetRot = Quaternion.Euler(0f, turn * 11f, -turn * 10f);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * 8f);

        float targetSpeed = normalSpeed;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) targetSpeed = maxSpeed;
        else if (kb.sKey.isPressed || kb.downArrowKey.isPressed) targetSpeed = minSpeed;

        if (kb.spaceKey.isPressed && nitro > 5f)
        {
            isBoosting = true;
            targetSpeed = maxSpeed * 1.3f;
            nitro = Mathf.Max(0f, nitro - 30f * Time.deltaTime);
        }
        else
        {
            isBoosting = false;
            nitro = Mathf.Min(100f, nitro + 15f * Time.deltaTime);
        }

        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 5f);

        foreach (Transform w in wheels)
        {
            if (w != null)
                w.Rotate(Vector3.right * currentSpeed * 22f * Time.deltaTime, Space.Self);
        }

        foreach (GameObject flame in nitroFlames)
        {
            if (flame != null)
            {
                flame.SetActive(isBoosting);
                if (isBoosting)
                {
                    float flicker = Random.Range(0.8f, 1.35f);
                    flame.transform.localScale = new Vector3(0.22f, 0.22f, 0.7f * flicker);
                }
            }
        }
    }

    public void AddNitro(float amount)
    {
        nitro = Mathf.Clamp(nitro + amount, 0f, 100f);
    }

    public int GetSpeedKmh() => Mathf.RoundToInt(currentSpeed * 5.5f);

    public int GetGear()
    {
        int kmh = GetSpeedKmh();
        if (kmh < 60) return 1;
        if (kmh < 100) return 2;
        if (kmh < 140) return 3;
        if (kmh < 180) return 4;
        return 5;
    }
}