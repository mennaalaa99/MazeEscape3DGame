using UnityEngine;

public class EnemyOrbit : MonoBehaviour
{
    public Transform targetCoin;
    public float orbitSpeed = 80f;
    public float orbitRadius = 2f;
    public float damage = 1f;

    private float angle = 0f;

    void Start()
    {
        // ابدأ من مكان عشوائي حوالين الكوين
        angle = Random.Range(0f, 360f);
    }

    void Update()
    {
        if (targetCoin == null) return;

        // يحوم حوالين الكوين
        angle += orbitSpeed * Time.deltaTime;

        float x = targetCoin.position.x +
                  Mathf.Cos(angle * Mathf.Deg2Rad)
                  * orbitRadius;
        float z = targetCoin.position.z +
                  Mathf.Sin(angle * Mathf.Deg2Rad)
                  * orbitRadius;

        transform.position = new Vector3(
            x,
            targetCoin.position.y + 1f,
            z);

        // يتجه ناحية الكوين دايماً
        transform.LookAt(targetCoin);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.Lose();
        }
    }
}