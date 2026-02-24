using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody _rigibody;
    public ParticleSystem explosion;
    private float minForce = 12,
                  maxForce = 16,
                  maxTorque = 10,
                  xRange = 4,
                  ySpawnPos = -6;

    private GameManager gameManager;
    public AudioClip cutSound;
    public int pointValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
{
    gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    _rigibody = GetComponent<Rigidbody>();

    _rigibody.AddForce(RandomForce(), ForceMode.Impulse);
    _rigibody.AddTorque(
        RandomTorque(),
        RandomTorque(),
        RandomTorque(),
        ForceMode.Impulse
    );
}


    private Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minForce, maxForce);
    }
    private float RandomTorque()
    {
        return Random.Range(-maxTorque, maxTorque);
    }
    private Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }
    private void OnMouseOver()
    {
        if(gameManager.gameState == GameManager.GameState.inGame){
            Instantiate(explosion, transform.position, Quaternion.identity);

            AudioSource.PlayClipAtPoint(cutSound, transform.position, 1);

            gameManager.UpdateScore(pointValue);
            Destroy(gameObject);
        }
        

        if (CompareTag("Malo"))
        {
            gameManager.GameOver();
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KillZone"))
        {
            Destroy(gameObject);
            if(gameObject.CompareTag("Bueno")){
                gameManager.UpdateScore(-pointValue);
            }
        }
    }
}
