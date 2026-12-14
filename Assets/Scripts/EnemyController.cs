using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileVelocity;

    private PlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        StartCoroutine(FireLoop(3f));
    }

    IEnumerator FireLoop(float seconds)
    {
        while (true)
        {
            yield return new WaitForSeconds(seconds);
            Vector2 toPlayer = player.transform.position - transform.position;
            float side = Mathf.Sign(Vector2.SignedAngle(transform.up, toPlayer));
            Fire(side * 90f);
        }
    }

    void Fire(float angle)
    {
        Quaternion rotation = transform.rotation * Quaternion.Euler(0, 0, angle);
        Vector3 position = transform.position + rotation * transform.up * 0.5f;

        GameObject projectile = Instantiate(projectilePrefab, position, rotation);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = projectile.transform.up * projectileVelocity;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
        FindAnyObjectByType<GameState>().OnShipDestroyed(this.gameObject);
    }
}
