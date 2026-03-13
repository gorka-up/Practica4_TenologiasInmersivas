using UnityEngine;

public class TargetHandler : MonoBehaviour
{
    [SerializeField] AudioClip sound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            AudioSource.PlayClipAtPoint(sound, transform.position);
            ScoreManager.Instance.AddScore();
            Destroy(gameObject);
        }
    }
}
