using UnityEngine;
using System.Collections;

/*

Be warned, my code is not to be understood, god only help you for trying

*/



public class pinEnemyPos : MonoBehaviour
{
    public GameObject EnemyFighter;
    public GameObject Asteroid;
    private int enemyNum;
    private int[] encounterTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        encounterTimer = Random.Range(600, 7200);
    }
    public updateEnemyList()
    {
        foreach (float value in values)
        {
            print(value);
        }

        // Since we can't resize builtin arrays
        // we have to recreate the array to resize it
        values = new float[10];

        // assign the second element
        values[1] = 5.0F;
    }
    
}