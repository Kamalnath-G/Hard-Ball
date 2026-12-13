using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody enemyRb;
    private GameObject playerGoal;
    private SpawnManager spawnManager;

    private int _score = 1;
        
    // Start is called before the first frame update
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        playerGoal = GameObject.Find("Player Goal");
        spawnManager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();

    }

    // Update is called once per frame
    void Update()
    {
        // Set enemy direction towards player goal and move there
        if (GameManager.Instance.isGameActive == true)
        {
            Vector3 lookDirection = (playerGoal.transform.position - transform.position).normalized;
            enemyRb.AddForce(lookDirection * spawnManager.enemySpeed * Time.deltaTime);

        }
    }

    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.name == "Enemy Goal")
        {
            Destroy(gameObject);
            GameManager.Instance.playerScore += _score;
        } 
        else if (other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
            GameManager.Instance.enemyScore += _score;
        }
    }

}
