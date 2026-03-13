using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] GameObject bullet;
    [SerializeField] GameObject turret;
    [SerializeField] Transform firePoint;

    [Header("Configuracion del Tanque")]
    [SerializeField][Range(10, 200)] float moveForce = 20f;
    [SerializeField][Range(10, 200)] float rotationSpeed = 80f;
    [SerializeField][Range(10, 200)] float turretRotationSpeed = 120f;
    [SerializeField][Range(10, 200)] float fireForce = 20f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(-Vector3.up * rotationSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.E))
        {
            turret.transform.Rotate(Vector3.up * turretRotationSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.Q))
        {
            turret.transform.Rotate(-Vector3.up * turretRotationSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(transform.forward * moveForce);
        }   
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(-transform.forward * moveForce);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootBullet();
        }
    }

    void ShootBullet()
    {
        GameObject cloneBullet = Instantiate(bullet, firePoint.transform.position, firePoint.transform.rotation);
        cloneBullet.GetComponent<Rigidbody>().linearVelocity = firePoint.forward * fireForce;
        StartCoroutine(DestroyMyBullet(cloneBullet));
        Debug.DrawRay(firePoint.position, firePoint.forward * 5, Color.red, 2);
    }

    IEnumerator DestroyMyBullet(GameObject bullet)
    {
        yield return new WaitForSeconds(3);
        Destroy(bullet);
    }
}
