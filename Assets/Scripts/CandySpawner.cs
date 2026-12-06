using UnityEngine;

public sealed class CandySpawner : MonoBehaviour
{
    [SerializeField] private GameObject donutPrefab;
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private float interval = 1.25f;
    [SerializeField, Range(0f, 1f)] private float bombChance = 0.22f;
    [SerializeField] private float gridSpacing = 2.5f;
    [SerializeField, Range(2, 7)] private int gridSize = 3;
    [SerializeField] private float spawnHeight = 6f;
    [SerializeField] private Vector2 fallSpeed = new(2f, 3.5f);
    [SerializeField] private Vector2 maxFallSpeed = new(4f, 6f);
    [SerializeField] private float accelerationDuration = 60f;

    private float nextSpawn;
    private float elapsed;

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (Time.time < nextSpawn) return;
        nextSpawn = Time.time + interval * Random.Range(0.8f, 1.2f);
        var isBomb = Random.value < bombChance;
        var prefab = isBomb ? bombPrefab : donutPrefab;
        if (prefab == null) return;

        var halfSpan = (gridSize - 1) * 0.5f;
        var column = Random.Range(0, gridSize);
        var row = Random.Range(0, gridSize);
        var position = new Vector3((column - halfSpan) * gridSpacing, spawnHeight,
                                   (row - halfSpan) * gridSpacing);
        var item = Instantiate(prefab, position, Quaternion.identity);
        var body = item.GetComponent<Rigidbody>();
        if (body == null) return;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.angularVelocity = Vector3.zero;
        var speedProgress = Mathf.Clamp01(elapsed / Mathf.Max(accelerationDuration, 0.01f));
        var minSpeed = Mathf.Lerp(fallSpeed.x, maxFallSpeed.x, speedProgress);
        var maxSpeed = Mathf.Lerp(fallSpeed.y, maxFallSpeed.y, speedProgress);
        body.linearVelocity = Vector3.down * Random.Range(minSpeed, maxSpeed);
    }
}
