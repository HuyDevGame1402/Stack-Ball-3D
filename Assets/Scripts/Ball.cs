using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Ball : MonoBehaviour
{
    private Rigidbody rb;
    private float currentTime;
    private bool smash, invincible;
    private Vector3 vel = Vector3.zero;

    private int currentBrokenStacks, totalStacks;

    [SerializeField] private GameUI gameUI;

    public GameObject invicnbleObj;
    public Image invicibleFill;
    public GameObject fireEffect, winEffect, splashEffect;

    public enum BallState
    {
        Prepare,
        Playing,
        Died,
        Finish,
    }
    [HideInInspector]
    public BallState ballState = BallState.Prepare;

    public AudioClip bounceOffClip, deadClip, winClip, destroyClip, iDestroyClip;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentBrokenStacks = 0;
        
    }
    private void Start()
    {
        totalStacks = FindObjectsByType<StackController>(FindObjectsSortMode.None).Length;
        Debug.Log("Total Stacks = " + totalStacks);
    }
    private void Update()
    {
        if (ballState == BallState.Playing)
        {
            if (Input.GetMouseButtonDown(0))
            {
                smash = true;
            }
            if (Input.GetMouseButtonUp(0))
            {
                smash = false;
            }
            if (invincible)
            {
                currentTime -= Time.deltaTime * .35f;
                if (!fireEffect.activeInHierarchy)
                {
                    fireEffect.SetActive(true);
                }
            }
            else
            {
                if (fireEffect.activeInHierarchy)
                {
                    fireEffect.SetActive(false);
                }
                if (smash)
                    currentTime += Time.deltaTime * .8f;

                else
                    currentTime -= Time.deltaTime * .5f;
            }
            if (currentTime >= 0.3f || invicibleFill.color == Color.red)
            {
                invicnbleObj.SetActive(true);
            }
            else
            {
                invicnbleObj.SetActive(false);
            }
            if (currentTime >= 1)
            {
                currentTime = 1;
                invincible = true;
                invicibleFill.color = Color.red;
            }
            else if (currentTime <= 0)
            {
                currentTime = 0;
                invincible = false;
                invicibleFill.color = Color.white;
            }
            if (invicnbleObj.activeInHierarchy)
            {
                invicibleFill.fillAmount = currentTime / 1f;
            }
        }

        if (ballState == BallState.Finish)
        {
            if (Input.GetMouseButtonDown(0))
                FindAnyObjectByType<LevelSpawner>().NextLevel();
        }
    }
    private void FixedUpdate()
    {
        if(ballState == BallState.Playing)
        {
            if (Input.GetMouseButtonDown(0))
            {
                smash = true;
                vel.y = -100 * Time.fixedDeltaTime * 7;
                rb.linearVelocity = vel;
            }
        }
        if (rb.linearVelocity.y > 5f)
        {
            vel.y = 5f;
            rb.linearVelocity = vel;
        }
    }
    public void IncreaseBrokenStacks()
    {
        currentBrokenStacks++;
        if (!invincible)
        {
            ScoreManager.Instance.AddScore(1);
            SoundManager.Instance.PlaySoundFX(destroyClip, 0.5f);
        }
        else
        {
            ScoreManager.Instance.AddScore(2);
            SoundManager.Instance.PlaySoundFX(iDestroyClip, 0.5f);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (!smash)
        {
            vel.y = 50 * Time.deltaTime * 5;
            rb.linearVelocity = vel;

            if (collision.gameObject.tag != "Finish")
            {

                GameObject splash = Instantiate(splashEffect);

                splash.transform.SetParent(collision.transform);

                splash.transform.localEulerAngles = new Vector3(90, Random.Range(0, 359), 0);

                float randomScale = Random.Range(0.18f, 0.25f);

                splash.transform.localScale = new Vector3(randomScale, randomScale, 1);

                splash.transform.position = new Vector3(transform.position.x, transform.position.y - 0.22f, transform.position.z);

                splash.GetComponent<SpriteRenderer>().color = transform.GetChild(0).GetComponent<MeshRenderer>().material.color;

                SoundManager.Instance.PlaySoundFX(bounceOffClip, 0.5f);
            }
        }
        else
        {
            if (invincible)
            {
                // Khi bất tử, phá tất cả các loại stack (cả enemy lẫn plane) và tạo hiệu ứng vỡ
                if (collision.gameObject.CompareTag("enemy") || collision.gameObject.CompareTag("plane"))
                {
                    StackController stack = collision.transform.parent.GetComponent<StackController>();
                    if (stack != null)
                    {
                        stack.ShatterAllParts();
                    }
                }
            }
            else
            {
                if (collision.gameObject.CompareTag("enemy"))
                {
                    collision.transform.parent.GetComponent<StackController>().ShatterAllParts();
                }

                if (collision.gameObject.CompareTag("plane"))
                {
                    rb.isKinematic = true;
                    transform.GetChild(0).gameObject.SetActive(false);
                    ballState = BallState.Died;
                    SoundManager.Instance.PlaySoundFX(deadClip, 0.5f);
                    // Bạn nên chuyển trạng thái ballState = BallState.Died ở đây nếu có
                }
            }
        }

        // Cập nhật UI slider sau khi đã xử lý va chạm và cộng điểm xong
        gameUI.LevelSliderFill(currentBrokenStacks / (float)totalStacks);

        if (collision.gameObject.CompareTag("Finish") && ballState == BallState.Playing)
        {
            ballState = BallState.Finish;
            SoundManager.Instance.PlaySoundFX(winClip, 0.7f);
            GameObject win = Instantiate(winEffect);
            win.transform.SetParent(Camera.main.transform);
            win.transform.localPosition = Vector3.up * 1.5f;
            win.transform.eulerAngles = Vector3.zero;
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if(!smash || collision.gameObject.tag == "Finish")
        {
            rb.linearVelocity = new Vector3(0, 50 * Time.deltaTime * 5, 0);
        }
    }
}
