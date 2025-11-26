using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 2f;

    [Header("Componentes")]
    public BossHealth healthScript; // referencia al script BossHealth

    private Transform player;
    private bool inBattle = false;

    void Start()
    {
        // Referencia al BossHealth si no se asignó
        if (healthScript == null)
            healthScript = GetComponent<BossHealth>();

        // Referencia al jugador
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        // Asegurarse de que el boss esté activo
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (!inBattle || player == null)
            return;

        // Seguir al jugador
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;
    }

    // Llamado por EndingManager para iniciar la batalla
    public void BeginBattle()
    {
        inBattle = true;
    }

    // Llamado externamente para detener la batalla
    public void EndBattle()
    {
        inBattle = false;
    }

    // Detectar colisiones con balas
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            // Asume que la bala tiene script con daño
            Bullet bullet = other.GetComponent<Bullet>();
            if (bullet != null && healthScript != null)
            {
                healthScript.TakeDamage(bullet.damage);
                Destroy(other.gameObject); // destruye la bala
            }
        }
    }
}
