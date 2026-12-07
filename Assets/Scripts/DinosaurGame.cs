using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Microgame: "Obstacle Jumping"
/// 
/// 4 obstacles are sent to the player in a slightly randomized order.
/// The player must jump over them with a button.
/// Colliding with any of the obstacles results in a failure.
/// 
/// [IMPORTANT]
/// Obstacle behavior script is located in Assets>MiniGameAssets>DinosaurGame
/// </summary>
public class DinosaurGame : MicrogameBase
{
    [Header("Obstacle Settings")]
    [SerializeField] private float spawnTimerMin;
    [SerializeField] private float spawnTimerMax;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private Transform obstacleParent;
    private int obstaclesCount;
    public int obstaclesDestroyed;
    private Coroutine spawnCoroutine;

    [Header("Player Settings")]
    [SerializeField] private bool playerDead;
    [SerializeField] private Button jumpButton;
    [SerializeField] private float jumpTime;
    [SerializeField] private float jumpHeight; //recommended to be at least 1.25x the size of the object being jumped over
    private bool playerGrounded;
    private RectTransform playerTransform;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform playerParent;

    private GameObject playerInstance; // the player currently in the scene, so we can always remove it
    private bool finished = true;      // true = not running (or result already reported), so Update does nothing

    public override void StartMicrogame()
    {
        // Safety: clear anything left over from a previous play (e.g. after a win).
        CleanUp();

        playerInstance = Instantiate(playerPrefab);
        playerInstance.transform.SetParent(playerParent, false);

        playerTransform = playerInstance.GetComponent<RectTransform>();
        playerDead = false;
        playerGrounded = true;
        finished = false;
        obstaclesCount = 0;
        obstaclesDestroyed = 0;
        jumpButton.onClick.RemoveAllListeners();
        jumpButton.onClick.AddListener(() => HandleJumpClick(jumpButton));
        spawnCoroutine = StartCoroutine(SpawnObstacles());
        base.StartMicrogame();
    }

    private void Update()
    {
        // After the result is reported the object may stay on screen for a moment,
        // so make sure we only report once.
        if (finished) return;

        if (playerDead)
        {
            finished = true;
            StopSpawning();
            ReportResult(false);
            ForceStop();
            return;
        }

        if (obstaclesCount == 4)
        {
            StopSpawning();
        }

        if (obstaclesDestroyed == 4)
        {
            finished = true;
            ReportResult(true);
        }
    }

    private IEnumerator SpawnObstacles()
    {
        while (playerDead == false)
        {
            GameObject obstacle = Instantiate(obstaclePrefab);
            obstacle.transform.SetParent(obstacleParent, false);
            obstaclesCount++;
            yield return new WaitForSeconds(Random.Range(spawnTimerMin, spawnTimerMax));
        }
    }

    private void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private void HandleJumpClick(Button button)
    {
        if (playerGrounded == true && playerTransform != null)
        {
            playerGrounded = false;
            Debug.Log("Jumping");
            Vector2 pos = playerTransform.anchoredPosition;
            pos.y += jumpHeight;
            playerTransform.anchoredPosition = pos;
            StartCoroutine(PlayerDown());
        }
    }

    private IEnumerator PlayerDown()
    {
        yield return new WaitForSeconds(jumpTime);

        // The player may have been destroyed while we were waiting.
        if (playerTransform == null) yield break;

        Vector2 pos = playerTransform.anchoredPosition;
        pos.y -= jumpHeight;
        playerTransform.anchoredPosition = pos;
        playerGrounded = true;
        Debug.Log("Landing");
    }

    private void DestroyObstacles(string tag)
    {
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag(tag);

        for (int i = 0; i < obstacles.Length; i++)
        {
            Destroy(obstacles[i]);
        }
        Debug.Log(tag + "Obstacles destroyed");
    }

    /// <summary>Removes the player and every obstacle.</summary>
    private void CleanUp()
    {
        StopSpawning();
        DestroyObstacles("DinosaurGameObstacle");

        if (playerInstance != null)
        {
            Destroy(playerInstance);
            playerInstance = null;
        }
        playerTransform = null;

        // Also catches any stray player that was tagged, just in case.
        DestroyObstacles("DinosaurGamePlayer");
    }

    public void FailState()
    {
        Debug.Log("player lost");
        playerDead = true;
    }

    public override void ForceStop()
    {
        finished = true;
        CleanUp();
        base.ForceStop();
    }

    // The manager hides the microgame after the result has played out.
    // Clean up here so a win doesn't leave a player behind for the next play.
    private void OnDisable()
    {
        finished = true;
        CleanUp();
    }
}