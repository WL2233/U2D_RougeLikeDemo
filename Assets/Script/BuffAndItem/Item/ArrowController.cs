using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    public float speed = 3;
    private Rigidbody2D rb;
    private Vector2 direction;

    public void SetUpArrow(Vector2 _direcion)
    {
        direction = _direcion;
        if (direction.x < 0)
            transform.Rotate(0, 180, 0);
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Update()
    {
        rb.velocity = direction * speed;
        Destroy(gameObject, 2);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            collision.GetComponent<Character>().TakeDamage(GameManager.instance.player.arrowDamage);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Barrier") || collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
