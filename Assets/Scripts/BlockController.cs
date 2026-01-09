using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockController : MonoBehaviour
{
    [SerializeField]
    private Vector3 sizePlatform;

    private Vector3 startSizePlatform;

    [SerializeField]
    GameObject platformPrefab;

    private GameObject actualPlatform;

    [SerializeField]
    private Vector3 directionMove;

    [SerializeField] private float maxDistance = 2;

    [SerializeField] private float platformSpeed = 1f;
    [SerializeField] private float maxPlatformSpeed = 3f;
    [SerializeField] private float platformSpeedUpgrade = 0.1f;

    [SerializeField] private float perfectDistance = 0.5f;

    private int combo = 0;
    [SerializeField] private float growTime = 0.5f;
    [SerializeField] private float growSize = 1.1f;

    private int nbPlatformPlayed = 0;

    private float platformHue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        platformHue = Random.Range(0f, 1f);
        startSizePlatform = sizePlatform;
        GameObject basePlatform = Instantiate(platformPrefab, transform.position, Quaternion.identity);
        basePlatform.transform.localScale = new Vector3(sizePlatform.x, 15, sizePlatform.z);
        basePlatform.transform.position = transform.position - Vector3.up * basePlatform.transform.localScale.y / 2;
        transform.position -= Vector3.up * 0.1f;

        SetPlatformColor(basePlatform, Color.HSVToRGB(platformHue, 1, 1));
        SetBackgroundColor();
        CreateNewPlatform();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.IsPlaying())
        {
            return;
        }
        actualPlatform.transform.position += directionMove * (Time.deltaTime * platformSpeed);
        float distance = Vector3.Distance(transform.position, actualPlatform.transform.position);
        if (distance > maxDistance)
        {
            directionMove *= -1;
            actualPlatform.transform.position += directionMove * ((distance - maxDistance) * 2);
        }

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (CheckPositionPlatform())
            {
                return;
            }
            CreateNewPlatform();
        }
    }

    void CreateNewPlatform()
    {
        platformHue += 1f / 360f;
        platformHue %= 1f;

        SetBackgroundColor();

        directionMove = new Vector3(directionMove.z, 0, directionMove.x);
        transform.position += Vector3.up * 0.2f;
        actualPlatform = Instantiate(platformPrefab, transform.position - directionMove * maxDistance, Quaternion.identity);
        actualPlatform.transform.localScale = sizePlatform;

        SetPlatformColor(actualPlatform, Color.HSVToRGB(platformHue, 1, 1));
    }

    private void SetBackgroundColor()
    {
        Camera.main.backgroundColor = Color.HSVToRGB((platformHue + 0.5f) % 1, 0.8f, 0.65f);
    }

    bool CheckPositionPlatform()
    {
        float distance = Vector3.Distance(transform.position, actualPlatform.transform.position);
        if (distance < perfectDistance)
        {
            // perfect
            actualPlatform.transform.position = transform.position;

            GameManager.AddScore(2);

            combo++;
            if (combo >= 5)
            {
                sizePlatform = MultiplyVector(actualPlatform.transform.localScale, Absolute(directionMove) * growSize);
                sizePlatform.x = sizePlatform.x == 0 ? actualPlatform.transform.localScale.x : sizePlatform.x;
                sizePlatform.y = sizePlatform.y == 0 ? actualPlatform.transform.localScale.y : sizePlatform.y;
                sizePlatform.z = sizePlatform.z == 0 ? actualPlatform.transform.localScale.z : sizePlatform.z;
                CheckSizePlatform();
                StartCoroutine(GrowPlatform(actualPlatform, Absolute(directionMove), sizePlatform));
            }
        }
        else
        {
            combo = 0;

            Vector3 distanceVector = UnsignedDistance(transform.position, actualPlatform.transform.position);

            sizePlatform -= distanceVector;

            if (!IsPlatformAlive())
            {
                GameManager.EndGame();
                actualPlatform.AddComponent<Rigidbody>();
                StartCoroutine(ShrinkPlatform(actualPlatform));
                return true;
            }

            //Falling block
            GameObject fallingBlock =
                Instantiate(platformPrefab, actualPlatform.transform.position, Quaternion.identity);
            fallingBlock.transform.localScale = GetSizeFallingBlock();
            fallingBlock.transform.position += MultiplyVector((actualPlatform.transform.localScale - distanceVector),
                (actualPlatform.transform.position - transform.position).normalized) / 2;
            fallingBlock.AddComponent<Rigidbody>();

            SetPlatformColor(fallingBlock, Color.HSVToRGB(platformHue, 1, 1));

            StartCoroutine(ShrinkPlatform(fallingBlock));

            actualPlatform.transform.localScale = sizePlatform;
            actualPlatform.transform.position += (transform.position - actualPlatform.transform.position) / 2;
            transform.position = actualPlatform.transform.position;

            GameManager.AddScore(1);


            nbPlatformPlayed++;
            if (nbPlatformPlayed % 15 == 0)
            {
                platformSpeed += platformSpeedUpgrade;
                if (platformSpeed > maxPlatformSpeed)
                {
                    platformSpeed = maxPlatformSpeed;
                }
            }
        }

        return false;
    }

    IEnumerator GrowPlatform(GameObject platform, Vector3 growDirection, Vector3 endSize)
    {
        Vector3 startSize = platform.transform.localScale;

        float time = 0;
        while (time < 1)
        {
            yield return null;
            time += Time.deltaTime / growTime;
            platform.transform.localScale = Vector3.Lerp(startSize, endSize, time);
        }
        platform.transform.localScale = endSize;
    }

    void CheckSizePlatform()
    {
        sizePlatform.x = sizePlatform.x > startSizePlatform.x ? startSizePlatform.x : sizePlatform.x;
        sizePlatform.y = sizePlatform.y > startSizePlatform.y ? startSizePlatform.y : sizePlatform.y;
        sizePlatform.z = sizePlatform.z > startSizePlatform.z ? startSizePlatform.z : sizePlatform.z;
    }


    Vector3 GetSizeFallingBlock()
    {
        Vector3 sizeFallingBlock = actualPlatform.transform.localScale - sizePlatform;
        sizeFallingBlock.x = (sizeFallingBlock.x == 0 ? actualPlatform.transform.localScale.x : sizeFallingBlock.x);
        sizeFallingBlock.y = (sizeFallingBlock.y == 0 ? actualPlatform.transform.localScale.y : sizeFallingBlock.y);
        sizeFallingBlock.z = (sizeFallingBlock.z == 0 ? actualPlatform.transform.localScale.z : sizeFallingBlock.z);

        return sizeFallingBlock;
    }

    bool IsPlatformAlive()
    {
        return sizePlatform.x > 0 && sizePlatform.z > 0;
    }

    Vector3 UnsignedDistance(Vector3 first, Vector3 second)
    {
        Vector3 distanceVector = first - second;

        distanceVector.x = Mathf.Abs(distanceVector.x);
        distanceVector.y = Mathf.Abs(distanceVector.y);
        distanceVector.z = Mathf.Abs(distanceVector.z);

        return distanceVector;
    }

    Vector3 MultiplyVector(Vector3 first, Vector3 second)
    {
        Vector3 multiplied = Vector3.zero;
        multiplied.x = first.x * second.x;
        multiplied.y = first.y * second.y;
        multiplied.z = first.z * second.z;
        return multiplied;
    }

    Vector3 Absolute(Vector3 vector)
    {
        vector.x = Mathf.Abs(vector.x);
        vector.y = Mathf.Abs(vector.y);
        vector.z = Mathf.Abs(vector.z);

        return vector;
    }

    void SetPlatformColor(GameObject platform, Color color)
    {
        Material material = platform.GetComponent<MeshRenderer>().material;

        material.color = color;
    }

    IEnumerator ShrinkPlatform(GameObject platform)
    {
        Vector3 baseSize = platform.transform.localScale;

        yield return new WaitForSeconds(0.5f);

        float time = 1;
        while (time > 0)
        {
            yield return null;
            time -= Time.deltaTime;

            platform.transform.localScale = Vector3.Lerp(Vector3.zero, baseSize, time);
        }

        Destroy(platform.gameObject);
    }
}


