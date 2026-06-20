using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float speed = 20f;
    private Vector3 rotation = Vector3.zero;

    private void Update()
    {
        rotation.y = speed * Time.deltaTime;
        transform.Rotate(rotation);
    }
}
