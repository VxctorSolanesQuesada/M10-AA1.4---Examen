using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyFinder : MonoBehaviour
{
    public Transform player;
    private GameObject closestEnemy;
    private GameObject[] allEnemies;

    public float speedRotation = 5f;
    private float closestDistance = 5f;

    private void Start()
    {
        allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        closestEnemy = allEnemies[0];
    }
    private void Update()
    {
        for (int i = 0; i < allEnemies.Length; i++) {
            float distance = Vector3.Distance(player.transform.position, allEnemies[i].transform.position);
            if (distance < closestDistance)
            {
                closestEnemy = allEnemies[i];
                closestDistance = distance;
            }
            closestDistance = Vector3.Distance(player.transform.position, closestEnemy.transform.position);
        }
        transform.position = closestEnemy.transform.position;

        player.transform.rotation = Quaternion.Lerp(player.transform.rotation, Quaternion.LookRotation(closestEnemy.transform.position - player.transform.position), speedRotation * Time.deltaTime);
        

    }
}
