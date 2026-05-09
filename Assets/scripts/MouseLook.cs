using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 300f;
    private float xRot = 0f;
    private float yRot = 0f;

    public void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        yRot = transform.eulerAngles.y;
    }

    public void Update()
    {
        if (GameManager.Instance == null) return;

        if (!GameManager.Instance.gameActive ||
            GameManager.Instance.isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // الكرسر ظاهر دايماً بس محبوس جوا اللعبة
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

        float mouseX = Input.GetAxis("Mouse X")
                       * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y")
                       * sensitivity * Time.deltaTime;

        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -80f, 80f);
        yRot += mouseX;

        transform.localRotation =
            Quaternion.Euler(xRot, yRot, 0f);
    }
    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void FreeCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}