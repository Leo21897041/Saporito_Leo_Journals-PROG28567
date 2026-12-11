using Unity.VisualScripting;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    private BoxCollider2D attackHitbox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackHitbox = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Skull"))
        {
            Skull skullScript = collision.GetComponent<Skull>();

            skullScript.LaunchUpdate();
        }
    }
}
