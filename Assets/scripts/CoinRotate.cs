using UnityEngine;

public class CoinRotate : MonoBehaviour
{
    public float speed = 100f;

    public void Update()
    {
        transform.Rotate(0, 0, 90f * Time.deltaTime);
    }

}
