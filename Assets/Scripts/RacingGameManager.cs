using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RacingGameManager : MonoBehaviour
{
    private CarController playerCar;
    private List<GameObject> stripes = new List<GameObject>();
    private List<GameObject> sceneryProps = new List<GameObject>();
    private List<ObstacleItem> obstacles = new List<ObstacleItem>();
    private List<GameObject> coins = new List<GameObject>();

    private float spawnTimer = 1.3f;
    private float coinTimer = 1.8f;
    private float graceTime = 2.0f;
    private float score = 0f;
    private int highScore = 0;
    private bool gameOver = false;
    private bool isPaused = false;

    private class ObstacleItem
    {
        public GameObject obj;
        public float speedRatio;
        public float halfWidth;
        public float halfLength;
    }

    void Start()
    {
        Time.timeScale = 1f;
        highScore = PlayerPrefs.GetInt("HighScore_Racing", 0);

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.53f, 0.76f, 0.95f);
            Camera.main.transform.position = new Vector3(0f, 3.6f, -7.5f);
            Camera.main.transform.rotation = Quaternion.Euler(14f, 0f, 0f);
        }

        CreateEnvironment();
        CreatePlayerCar();
    }

    void CreateEnvironment()
    {
        GameObject grass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        grass.name = "GrassField";
        grass.transform.position = new Vector3(0f, -0.62f, 45f);
        grass.transform.localScale = new Vector3(120f, 0.2f, 160f);
        grass.GetComponent<Renderer>().material.color = new Color(0.24f, 0.55f, 0.26f);
        Destroy(grass.GetComponent<Collider>());

        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Road";
        road.transform.position = new Vector3(0f, -0.5f, 45f);
        road.transform.localScale = new Vector3(15f, 0.2f, 160f);
        road.GetComponent<Renderer>().material.color = new Color(0.18f, 0.19f, 0.22f);

        for (int i = 0; i < 16; i++)
        {
            float zPos = i * 10f - 10f;
            Color curbColor = (i % 2 == 0) ? new Color(0.85f, 0.2f, 0.2f) : Color.white;

            CreateBoxPart(null, "LeftCurb", new Vector3(-7.8f, -0.35f, zPos), new Vector3(0.6f, 0.3f, 10f), curbColor, stripes);
            CreateBoxPart(null, "RightCurb", new Vector3(7.8f, -0.35f, zPos), new Vector3(0.6f, 0.3f, 10f), curbColor, stripes);
        }

        float[] laneDividers = { -2.5f, 2.5f };
        foreach (float xPos in laneDividers)
        {
            for (int i = 0; i < 13; i++)
            {
                CreateBoxPart(null, "LaneLine", new Vector3(xPos, -0.38f, i * 12f - 10f),
                    new Vector3(0.22f, 0.04f, 4.5f), Color.white, stripes);
            }
        }

        for (int i = 0; i < 10; i++)
        {
            float zPos = i * 15f - 10f;
            sceneryProps.Add(CreateTree(new Vector3(-11.5f, 0f, zPos)));
            sceneryProps.Add(CreateTree(new Vector3(11.5f, 0f, zPos + 7.5f)));
        }
    }

    GameObject CreateTree(Vector3 pos)
    {
        GameObject tree = new GameObject("Tree");
        tree.transform.position = pos;

        CreateBoxPart(tree.transform, "Trunk", new Vector3(0f, 0.8f, 0f), new Vector3(0.5f, 2.2f, 0.5f), new Color(0.45f, 0.28f, 0.14f));

        GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaves.transform.SetParent(tree.transform);
        leaves.transform.localPosition = new Vector3(0f, 2.5f, 0f);
        leaves.transform.localScale = new Vector3(2.4f, 2.4f, 2.4f);
        leaves.GetComponent<Renderer>().material.color = new Color(0.15f, 0.48f, 0.18f);
        Destroy(leaves.GetComponent<Collider>());

        return tree;
    }

    void CreatePlayerCar()
    {
        GameObject car = new GameObject("PlayerCar");
        car.transform.position = new Vector3(0f, 0.35f, 0f);
        playerCar = car.AddComponent<CarController>();

        Color bodyColor = new Color(0.12f, 0.55f, 0.95f);

        CreateBoxPart(car.transform, "Chassis", new Vector3(0f, 0.05f, 0f), new Vector3(1.85f, 0.55f, 3.7f), bodyColor);
        CreateBoxPart(car.transform, "Cabin", new Vector3(0f, 0.52f, -0.15f), new Vector3(1.45f, 0.48f, 1.85f), new Color(0.15f, 0.2f, 0.28f));

        CreateBoxPart(car.transform, "SpoilerWing", new Vector3(0f, 0.58f, -1.65f), new Vector3(1.8f, 0.08f, 0.35f), new Color(0.1f, 0.1f, 0.12f));
        CreateBoxPart(car.transform, "SpoilerLegL", new Vector3(-0.6f, 0.42f, -1.65f), new Vector3(0.1f, 0.3f, 0.2f), new Color(0.1f, 0.1f, 0.12f));
        CreateBoxPart(car.transform, "SpoilerLegR", new Vector3(0.6f, 0.42f, -1.65f), new Vector3(0.1f, 0.3f, 0.2f), new Color(0.1f, 0.1f, 0.12f));

        CreateBoxPart(car.transform, "HeadLightL", new Vector3(-0.62f, 0.08f, 1.86f), new Vector3(0.4f, 0.16f, 0.06f), new Color(1f, 0.95f, 0.65f));
        CreateBoxPart(car.transform, "HeadLightR", new Vector3(0.62f, 0.08f, 1.86f), new Vector3(0.4f, 0.16f, 0.06f), new Color(1f, 0.95f, 0.65f));
        CreateBoxPart(car.transform, "TailLightL", new Vector3(-0.62f, 0.08f, -1.86f), new Vector3(0.45f, 0.16f, 0.06f), new Color(1f, 0.12f, 0.12f));
        CreateBoxPart(car.transform, "TailLightR", new Vector3(0.62f, 0.08f, -1.86f), new Vector3(0.45f, 0.16f, 0.06f), new Color(1f, 0.12f, 0.12f));

        float[] exhaustX = { -0.45f, 0.45f };
        foreach (float ex in exhaustX)
        {
            CreateBoxPart(car.transform, "Exhaust", new Vector3(ex, -0.15f, -1.9f), new Vector3(0.16f, 0.16f, 0.2f), Color.gray);
            GameObject flame = CreateBoxPart(car.transform, "NitroFlame", new Vector3(ex, -0.15f, -2.3f),
                new Vector3(0.22f, 0.22f, 0.7f), new Color(0.2f, 0.85f, 1f));
            flame.SetActive(false);
            playerCar.nitroFlames.Add(flame);
        }

        Vector3[] wheelPositions = {
            new Vector3(-0.98f, -0.22f, 1.15f),
            new Vector3(0.98f, -0.22f, 1.15f),
            new Vector3(-0.98f, -0.22f, -1.15f),
            new Vector3(0.98f, -0.22f, -1.15f)
        };
        foreach (Vector3 wp in wheelPositions)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Wheel";
            wheel.transform.SetParent(car.transform);
            wheel.transform.localPosition = wp;
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.62f, 0.18f, 0.62f);
            wheel.GetComponent<Renderer>().material.color = new Color(0.12f, 0.12f, 0.14f);
            Destroy(wheel.GetComponent<Collider>());
            playerCar.wheels.Add(wheel.transform);
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.pKey.wasPressedThisFrame && !gameOver)
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
        }

        if (isPaused) return;

        if (gameOver)
        {
            if (kb.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        if (graceTime > 0f) graceTime -= Time.deltaTime;

        float speed = playerCar.currentSpeed;
        score += speed * Time.deltaTime * 0.5f;

        if (Camera.main != null)
        {
            float targetZ = playerCar.isBoosting ? -8.6f : -7.5f;
            Vector3 camPos = Camera.main.transform.position;
            camPos.z = Mathf.Lerp(camPos.z, targetZ, Time.deltaTime * 5f);
            camPos.x = Mathf.Lerp(camPos.x, playerCar.transform.position.x * 0.35f, Time.deltaTime * 4f);
            Camera.main.transform.position = camPos;
        }

        foreach (GameObject line in stripes)
        {
            line.transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);
            if (line.transform.position.z < -15f)
                line.transform.position += new Vector3(0f, 0f, 156f);
        }

        foreach (GameObject tree in sceneryProps)
        {
            tree.transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);
            if (tree.transform.position.z < -15f)
                tree.transform.position += new Vector3(0f, 0f, 150f);
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnObstacle();
            spawnTimer = Mathf.Clamp(1.35f - score * 0.0002f, 0.65f, 1.35f);
        }

        coinTimer -= Time.deltaTime;
        if (coinTimer <= 0f)
        {
            SpawnCoin();
            coinTimer = 1.8f;
        }

        for (int i = coins.Count - 1; i >= 0; i--)
        {
            GameObject coin = coins[i];
            coin.transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);
            coin.transform.Rotate(Vector3.up * 180f * Time.deltaTime, Space.World);

            float dxCoin = Mathf.Abs(coin.transform.position.x - playerCar.transform.position.x);
            float dzCoin = Mathf.Abs(coin.transform.position.z - playerCar.transform.position.z);

            if (dxCoin < 1.6f && dzCoin < 2.2f)
            {
                score += 25f;
                playerCar.AddNitro(20f);
                Destroy(coin);
                coins.RemoveAt(i);
                continue;
            }

            if (coin.transform.position.z < -15f)
            {
                Destroy(coin);
                coins.RemoveAt(i);
            }
        }

        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            ObstacleItem item = obstacles[i];
            item.obj.transform.Translate(Vector3.back * (speed * item.speedRatio) * Time.deltaTime, Space.World);

            if (graceTime <= 0f)
            {
                float dx = Mathf.Abs(item.obj.transform.position.x - playerCar.transform.position.x);
                float dz = Mathf.Abs(item.obj.transform.position.z - playerCar.transform.position.z);

                if (dx < (0.85f + item.halfWidth) && dz < (1.75f + item.halfLength))
                {
                    gameOver = true;
                    int finalScore = Mathf.FloorToInt(score);
                    if (finalScore > highScore)
                    {
                        highScore = finalScore;
                        PlayerPrefs.SetInt("HighScore_Racing", highScore);
                        PlayerPrefs.Save();
                    }
                    break;
                }
            }

            if (item.obj.transform.position.z < -15f)
            {
                Destroy(item.obj);
                obstacles.RemoveAt(i);
            }
        }
    }

    void SpawnCoin()
    {
        float[] lanes = { -4.8f, 0f, 4.8f };
        float x = lanes[Random.Range(0, lanes.Length)];

        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "NitroCoin";
        coin.transform.position = new Vector3(x, 0.65f, 110f);
        coin.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        coin.transform.localScale = new Vector3(0.9f, 0.15f, 0.9f);
        coin.GetComponent<Renderer>().material.color = new Color(1f, 0.82f, 0.1f);
        Destroy(coin.GetComponent<Collider>());
        coins.Add(coin);
    }

    void SpawnObstacle()
    {
        float[] lanes = { -4.8f, 0f, 4.8f };
        float x = lanes[Random.Range(0, lanes.Length)];
        int type = Random.Range(0, 3);

        ObstacleItem item = new ObstacleItem();

        if (type == 0)
        {
            Color[] carColors = {
                new Color(0.9f, 0.22f, 0.22f),
                new Color(0.95f, 0.72f, 0.15f),
                new Color(0.85f, 0.85f, 0.88f),
                new Color(0.2f, 0.75f, 0.55f)
            };
            Color chosenColor = carColors[Random.Range(0, carColors.Length)];

            GameObject enemy = new GameObject("TrafficSedan");
            enemy.transform.position = new Vector3(x, 0.35f, 115f);
            CreateBoxPart(enemy.transform, "Body", new Vector3(0f, 0.05f, 0f), new Vector3(1.85f, 0.6f, 3.6f), chosenColor);
            CreateBoxPart(enemy.transform, "Cabin", new Vector3(0f, 0.55f, 0f), new Vector3(1.45f, 0.48f, 1.8f), new Color(0.18f, 0.22f, 0.28f));
            CreateBoxPart(enemy.transform, "TailL", new Vector3(-0.6f, 0.1f, -1.81f), new Vector3(0.4f, 0.15f, 0.05f), Color.red);
            CreateBoxPart(enemy.transform, "TailR", new Vector3(0.6f, 0.1f, -1.81f), new Vector3(0.4f, 0.15f, 0.05f), Color.red);

            item.obj = enemy;
            item.speedRatio = 0.58f;
            item.halfWidth = 0.8f;
            item.halfLength = 1.65f;
        }
        else if (type == 1)
        {
            GameObject truck = new GameObject("TrafficTruck");
            truck.transform.position = new Vector3(x, 0.35f, 118f);
            CreateBoxPart(truck.transform, "Cab", new Vector3(0f, 0.55f, 1.9f), new Vector3(2.0f, 1.5f, 1.4f), new Color(0.2f, 0.35f, 0.65f));
            CreateBoxPart(truck.transform, "CargoBox", new Vector3(0f, 0.85f, -0.65f), new Vector3(2.15f, 2.1f, 3.8f), new Color(0.92f, 0.92f, 0.94f));

            item.obj = truck;
            item.speedRatio = 0.72f;
            item.halfWidth = 0.95f;
            item.halfLength = 2.4f;
        }
        else
        {
            GameObject barrier = new GameObject("RoadBarrier");
            barrier.transform.position = new Vector3(x, 0.1f, 112f);
            CreateBoxPart(barrier.transform, "Base", new Vector3(0f, 0.1f, 0f), new Vector3(2.4f, 0.25f, 0.6f), new Color(0.2f, 0.2f, 0.2f));
            CreateBoxPart(barrier.transform, "BoardOrange", new Vector3(0f, 0.55f, 0f), new Vector3(2.5f, 0.5f, 0.25f), new Color(1f, 0.45f, 0.05f));
            CreateBoxPart(barrier.transform, "StripeWhite", new Vector3(0f, 0.55f, 0f), new Vector3(1.1f, 0.52f, 0.27f), Color.white);

            item.obj = barrier;
            item.speedRatio = 1.0f;
            item.halfWidth = 1.05f;
            item.halfLength = 0.45f;
        }

        obstacles.Add(item);
    }

    GameObject CreateBoxPart(Transform parent, string partName, Vector3 localPos, Vector3 scale, Color color, List<GameObject> trackList = null)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        if (parent != null)
        {
            part.transform.SetParent(parent);
            part.transform.localPosition = localPos;
        }
        else
        {
            part.transform.position = localPos;
        }
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material.color = color;
        Destroy(part.GetComponent<Collider>());

        if (trackList != null) trackList.Add(part);
        return part;
    }

    void OnGUI()
    {
        GUIStyle hudStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold
        };
        hudStyle.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 280, 30), $"Score: {Mathf.FloorToInt(score)}", hudStyle);
        GUI.Label(new Rect(20, 48, 280, 30), $"Best: {highScore}", hudStyle);
        GUI.Label(new Rect(20, 76, 280, 30), $"Nitro (Space): {Mathf.RoundToInt(playerCar.nitro)}%", hudStyle);
        GUI.Label(new Rect(20, 104, 280, 30), "Pause: P", hudStyle);

        GUIStyle speedStyle = new GUIStyle(GUI.skin.box)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        GUI.Box(new Rect(Screen.width - 170, 20, 150, 85),
            $"Gear: {playerCar.GetGear()}\n{playerCar.GetSpeedKmh()} KM/H", speedStyle);

        if (isPaused && !gameOver)
        {
            GUIStyle pauseStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            GUI.Box(new Rect(Screen.width / 2f - 190, Screen.height / 2f - 45, 380, 90),
                "TAM DUNG\nNhan P de tiep tuc", pauseStyle);
        }

        if (gameOver)
        {
            GUIStyle endStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            GUI.Box(new Rect(Screen.width / 2f - 220, Screen.height / 2f - 65, 440, 130),
                $"VA CHAM - Score: {Mathf.FloorToInt(score)} | Best: {highScore}\nNhan R de choi lai", endStyle);
        }
    }
}