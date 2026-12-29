using UnityEngine;

public class PlatformScript : MonoBehaviour
{
    [SerializeField] 
    private Transform trunkSpawnPoint;
    
    [SerializeField] 
    private GameObject trunkPrefab;

    [SerializeField] 
    private float spawnDistanceOffset = 2.0f;

    private GameObject _trunk;
    
    void Start()
    {
        _trunk = Instantiate(trunkPrefab, trunkSpawnPoint.position, Quaternion.identity);
        _trunk.transform.SetParent(transform, true);
        //_trunk.transform.position = trunkSpawnPoint.transform.position;
        
        Vector3 dir = (_trunk.transform.position - transform.position).normalized;
        //dir *= spawnDistanceOffset;
        
        _trunk.transform.position = transform.position + (dir * spawnDistanceOffset);
    }

    void Update()
    {
    }
}
