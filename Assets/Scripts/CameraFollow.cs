using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Vector3 camFollow;

    private Transform ball, Win;
    [SerializeField] private float offsetCameraY = 1f;

    void Awake()
    {
        ball = FindAnyObjectByType<Ball>().transform;
    }

    void Update()
    {

        if (Win == null)
        {
            Win = GameObject.Find("Win(Clone)").GetComponent<Transform>();
        }
        if (transform.position.y > ball.transform.position.y && transform.position.y > Win.position.y + 4f)
        {
            camFollow = new Vector3(transform.position.x, ball.position.y, transform.position.z);
        }
        transform.position = new Vector3(transform.position.x, camFollow.y + offsetCameraY, -5);
    }
}
