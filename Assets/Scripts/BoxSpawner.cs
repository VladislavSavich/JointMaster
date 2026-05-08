using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _box;
    [SerializeField] private Transform _spawnPoint;

    public void SpawnBox()
    {
        GameObject missle = Instantiate(_box);
        missle.transform.position = _spawnPoint.position;
    }
}
