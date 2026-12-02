using System.Collections.Generic;
using UnityEngine;

public class RoadController : MonoBehaviour
{
    public bool SpawnedMoreRoad;
    public GameObject MoreRoad;
    public GameObject MoreRoadInstance;

    public float RoadLength;
    public float RoadSpeed;
    public int ObstacleLengthSpacing;
    public float ObstacleWidthSpacing;
    public List<GameObject> ObjectList;
    public GameObject ObjectStorage;
    public static float TotalDistance = 0;
    public float TotalDistanceDisplayValue = 0;
    public bool gameover;
    public float EndDistance = 200f;
    public GameObject FinishLinePrefab;

    public static bool finishSpawned = false;
    [Header("Finish Line Settings")]
    public float FinishSpawnDistance = 30f;

    private static int lastMovementFrame = -1;
    private static float frameMovement;
    private GameObject finishLineInstance;

    public static void ResetRoadState()
    {
        TotalDistance = 0f;
        finishSpawned = false;
        lastMovementFrame = -1;
        frameMovement = 0f;
    }

    void Start()
    {
        if (TotalDistance >= EndDistance || ObjectList == null ||
            ObjectList.Count == 0 || ObstacleLengthSpacing <= 0 ||
            ObjectStorage == null)
            return;

        for (float z = ObstacleLengthSpacing / 2f; z < RoadLength;
             z += ObstacleLengthSpacing)
        {
            Instantiate(ObjectList[Random.Range(0, ObjectList.Count)],
                new Vector3(Random.Range(-1, 2) * ObstacleWidthSpacing,
                    0, transform.position.z + z),
                Quaternion.identity, ObjectStorage.transform);
        }
    }

    void Update()
    {
        if (GameManager.GameOver || Time.timeScale == 0f)
            return;

        if (lastMovementFrame != Time.frameCount)
        {
            frameMovement = RoadSpeed * Time.deltaTime *
                (TotalDistance / 100f + 1f);
            TotalDistance += frameMovement;
            lastMovementFrame = Time.frameCount;
        }

        transform.position -= new Vector3(0, 0, frameMovement);
        TotalDistanceDisplayValue = TotalDistance;

        if (TotalDistance >= EndDistance && !finishSpawned)
            SpawnFinishLine();

        if (transform.position.z < 30f && !SpawnedMoreRoad && MoreRoad != null)
        {
            MoreRoadInstance = Instantiate(MoreRoad,
                new Vector3(0, 0, transform.position.z + RoadLength),
                transform.rotation);
            MoreRoadInstance.GetComponent<RoadController>().MoreRoad = MoreRoad;
            SpawnedMoreRoad = true;
        }

        if (transform.position.z < -RoadLength &&
            (finishLineInstance == null || finishLineInstance.transform.position.z < -10f))
            Destroy(gameObject);
    }

    private void SpawnFinishLine()
    {
        if (FinishLinePrefab == null)
        {
            Debug.LogError("FinishLinePrefab is not assigned!");
            return;
        }
        finishLineInstance = Instantiate(FinishLinePrefab,
            new Vector3(0, 0, FinishSpawnDistance), Quaternion.identity, transform);
        finishSpawned = true;
        Debug.Log("Finish line spawned! Distance: " + TotalDistance);
    }
}
