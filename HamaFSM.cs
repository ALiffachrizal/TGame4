using UnityEngine;

public class HamaFSM : MonoBehaviour
{

    private enum State { JalanRandom, KejarBibit }
    private State currentState;

    public float speed = 2f;          
    public Transform player;          


    private Transform targetBibit;
    private Vector2 titikRandom;
    private float timerRandom = 0f;
    public float waktuGantiArah = 3f; 
    public AudioClip suaraMati;

    void Start()
    {
        // Cari Petani Otomatis
        if (player == null)
        {
            player = FindFirstObjectByType<TanamBibit>().transform; 
        }

        // TINGKAT KESULITAN & TAMBAH KECEPATAN 
        int tingkatKesulitan = PlayerPrefs.GetInt("LevelKesulitan", 1); 

        if (tingkatKesulitan == 2) // MEDIUM
        {
            speed += 1f; 
        }
        else if (tingkatKesulitan == 3) // HARD
        {
            speed += 2f; 
        }


        currentState = State.JalanRandom;
        PilihTitikRandomBaru(); 
    }

    void Update()
    {
        if (player == null) return;

        // JALANKAN AKSI BERDASARKAN MODE
        switch (currentState)
        {
            case State.JalanRandom:
                transform.position = Vector2.MoveTowards(transform.position, titikRandom, speed * Time.deltaTime);
                timerRandom -= Time.deltaTime;

                if (timerRandom <= 0f || Vector2.Distance(transform.position, titikRandom) < 0.1f)
                {
                    PilihTitikRandomBaru();
                }

                CariBibitTerdekat();
                if (targetBibit != null) currentState = State.KejarBibit;
                break;

            case State.KejarBibit:
                if (targetBibit == null) 
                {
                    currentState = State.JalanRandom;
                    return;
                }
                transform.position = Vector2.MoveTowards(transform.position, targetBibit.position, speed * Time.deltaTime);
                break;
        }
    }

    void PilihTitikRandomBaru()
    {
        float randomX = Random.Range(-3f, 3f);
        float randomY = Random.Range(-3f, 3f);
        titikRandom = new Vector2(transform.position.x + randomX, transform.position.y + randomY);
        timerRandom = waktuGantiArah; 
    }

    void CariBibitTerdekat()
    {
        GameObject[] semuaBibit = GameObject.FindGameObjectsWithTag("Bibit");
        float jarakTerdekat = Mathf.Infinity;
        Transform bibitPalingDekat = null;

        foreach (GameObject bibit in semuaBibit)
        {
            float jarak = Vector2.Distance(transform.position, bibit.transform.position);
            if (jarak < jarakTerdekat)
            {
                jarakTerdekat = jarak;
                bibitPalingDekat = bibit.transform;
            }
        }
        targetBibit = bibitPalingDekat;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bibit"))
        {
            Destroy(collision.gameObject); 

            SistemNyawa playerNyawa = FindFirstObjectByType<SistemNyawa>();
            if (playerNyawa != null)
            {
                playerNyawa.KurangiNyawa(); 
            }
        }
    }

    public void AyamMati()
    {
        if (suaraMati != null)
        {
            AudioSource.PlayClipAtPoint(suaraMati, transform.position);
        }

        Destroy(gameObject); 
    }
}