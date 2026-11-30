using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(0, 1, 0) * Time.deltaTime * 8f);
        if (transform.position.y > 6.5f)
        {
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyOne"))
        {
            other.GetComponent<Enemy>().enemyOneHit();
        }
        if (other.CompareTag("EnemyTwo"))
        {
            other.GetComponent<EnemyTwo>().enemyTwoHit();
        }
        if (other.CompareTag("EnemyThree"))
        {
            other.GetComponent<EnemyThree>().enemyThreeHit();
        }


    }
}
