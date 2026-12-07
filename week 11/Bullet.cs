using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        transform.localScale = new Vector3(3f, 3f, 0.2f);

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
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyOne"))
        {
            other.GetComponent<Enemy>().enemyOneHit();
            Destroy(this.gameObject);
        }
        if (other.CompareTag("EnemyTwo"))
        {
            other.GetComponent<EnemyTwo>().enemyTwoHit();
            Destroy(this.gameObject);
        }
        if (other.CompareTag("EnemyThree"))
        {
            other.GetComponent<EnemyThree>().enemyThreeHit();
            Destroy(this.gameObject);
        }
       

    }
}
