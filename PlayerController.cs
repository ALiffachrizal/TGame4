using UnityEngine;
using UnityEngine.EventSystems; 

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator anim;

    [Header("Pengaturan Serangan")]
    public Transform attackPoint; 
    public float attackRange = 0.5f; 
    public LayerMask enemyLayers; 

    [Header("Pengaturan Audio")]
    public AudioClip suaraAyunan; 
    private AudioSource audioSrc; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        audioSrc = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 1. Ambil input pergerakan
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // 2. Kirim parameter ke Animator (Blend Tree)
        anim.SetFloat("Horizontal", movement.x);
        anim.SetFloat("Vertical", movement.y);
        anim.SetFloat("Speed", movement.sqrMagnitude);

        // 3. Deteksi Input Pukulan
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))
        {
            // Cegah mukul kalau mouse sedang klik tombol UI/Pause
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return; 
            }
            
            Serang();
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    void Serang()
    {
        // Putar animasi mukul
        anim.SetTrigger("pukul");
        
        // Putar suara ayunan
        if (audioSrc != null && suaraAyunan != null)
        {
            audioSrc.PlayOneShot(suaraAyunan);
        }
        
        // Buat lingkaran sensor pukulan
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // Proses target yang kena pukul
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Kena pukul: " + enemy.name);
            
            // --- KONEKSI KE FSM MUSUH ---
            HamaFSM hama = enemy.GetComponent<HamaFSM>();
            
            if (hama != null)
            {
                hama.AyamMati(); 
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}