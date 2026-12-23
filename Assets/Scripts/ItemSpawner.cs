using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private FallingItem[] candyPrefabs;
    [SerializeField] private FallingItem bombPrefab;

    [Header("Difficulty (start - end of the round)")]
    [SerializeField] private Vector2 spawnInterval = new Vector2(1.05f, 0.6f);
    [SerializeField] private Vector2 fallSpeed = new Vector2(4f, 7.5f);
    [SerializeField] private Vector2 bombChance = new Vector2(0.2f, 0.38f);

    [Header("Sugar Rush")]
    [SerializeField] private float rushInterval = 0.22f;
    [SerializeField] private float rushFallSpeed = 8.5f;

    [Header("Area")]
    [SerializeField] private float edgePadding = 1.2f;
    [SerializeField] private float maxX = 7f;
    [SerializeField] private WorldBackground background;
    [SerializeField] private Camera gameCamera;

    private float timer;
    private float lastX;
    private int bombsInARow;

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float progress = GameManager.Instance.Progress;
        bool isRush = GameManager.Instance.IsRush;
        timer = isRush ? rushInterval : Mathf.Lerp(spawnInterval.x, spawnInterval.y, progress);
        Spawn(progress, isRush);
    }

    private void Spawn(float progress, bool isRush)
    {
        bool isBomb = !isRush && bombsInARow < 2 && Random.value < Mathf.Lerp(bombChance.x, bombChance.y, progress);
        bombsInARow = isBomb ? bombsInARow + 1 : 0;

        FallingItem prefab = isBomb ? bombPrefab : candyPrefabs[Random.Range(0, candyPrefabs.Length)];
        Vector3 position = new Vector3(PickX(), gameCamera.orthographicSize + 1f, 0f);
        FallingItem item = Instantiate(prefab, position, Quaternion.identity, transform);
        float speed = isRush ? rushFallSpeed : Mathf.Lerp(fallSpeed.x, fallSpeed.y, progress);
        item.Launch(speed * Random.Range(0.9f, 1.1f), background.GroundY);
    }

    // Avoids dropping two items in the same column.
    private float PickX()
    {
        float limit = Mathf.Min(maxX, gameCamera.orthographicSize * gameCamera.aspect - edgePadding);
        float x = Random.Range(-limit, limit);
        if (Mathf.Abs(x - lastX) < 1.5f) x = Mathf.Repeat(x + limit + 2.5f, limit * 2f) - limit;
        lastX = x;
        return x;
    }
}
