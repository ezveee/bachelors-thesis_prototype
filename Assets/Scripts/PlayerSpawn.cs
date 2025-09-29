using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    Vector3 spawnPoint;
    void Start() => spawnPoint = transform.position;
    public void SetCheckpoint(Vector3 p) => spawnPoint = p;
    public void Respawn() => transform.position = spawnPoint;
}
