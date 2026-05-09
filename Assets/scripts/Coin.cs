using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return; // ← منع التكرار

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameManager.Instance.CollectCoin();
            Destroy(gameObject);
        }
    }
}