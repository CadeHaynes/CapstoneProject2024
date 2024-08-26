using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explode : MonoBehaviour
{
    [SerializeField] float explosionForce;
    [SerializeField] float lifeTime;

    // Start is called before the first frame update
    void Awake()
    {
        Explosion();
    }

    void Explosion()
    {
        //Note: This may need to be adjusted when switching to a sprite, but for now works with explosion collider size
        Collider2D[] cols = Physics2D.OverlapCircleAll(gameObject.transform.position, gameObject.transform.lossyScale.x / 2);

        foreach (Collider2D col in cols)
        {
            Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
            Debug.Log(rb);

            if (rb)
            {
                rb.AddForce((col.transform.position - transform.position).normalized * explosionForce);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (lifeTime <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            lifeTime -= Time.deltaTime;
        }
    }
}
