using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] fish;
    [SerializeField] private float minTime;
    [SerializeField] private float maxTime;
    [SerializeField] private float minRange;
    [SerializeField] private float maxRange;
    [SerializeField] private float offset = 10f;
    private float timer;
    public bool isRight;

    void Start()
    {
        timer = RandomizeTimer();
    }

    void Update()
    {
        Timer();
        if (timer <= 0)
        {
            Instantiate(Randomize(), SpawnPosition(),
                        Quaternion.identity, transform);
            timer = RandomizeTimer();
        }
    }

    Vector3 SpawnPosition()
    {
        isRight = CheckSide();
        float xOffset = isRight ? -offset : offset;
        return new Vector3(transform.position.x + xOffset, RandomYPos(), 0);
    }

    bool CheckSide() => Random.Range(0f, 1f) >= 0.5f;

    GameObject Randomize() => fish[Random.Range(0, fish.Length)];

    float RandomYPos() => Random.Range(minRange, maxRange);

    float RandomizeTimer() => Random.Range(minTime, maxTime);

    float Timer() => timer -= Time.deltaTime;
}
