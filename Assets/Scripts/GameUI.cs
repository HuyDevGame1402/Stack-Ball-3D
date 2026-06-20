using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{

    public GameObject homeUI, inGameUI, finishUI, gameOverUI;
    public GameObject allButtons;
    private bool buttons;

    public Button soundButton;
    public Sprite soundOn, soundOff;

    [Header("InGame")]
    public Image levelSlider;

    [SerializeField] private Ball ball;

    public TextMeshProUGUI finishLevelText;
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI gameOverBestText;

    public TextMeshProUGUI currentLevelText;
    public TextMeshProUGUI nextLevelText;
    public LevelSpawner levelSpawner;

    private void Awake()
    {
        soundButton.onClick.AddListener(() => { SoundManager.Instance.SoundOnOff(); });
    }
    private void Start()
    {
        currentLevelText.text = levelSpawner.level.ToString();
        nextLevelText.text = levelSpawner.level + 1 + "";
    }
    private void Update()
    {

        if (ball.ballState == Ball.BallState.Prepare)
        {
            if (SoundManager.Instance.sound && soundButton.GetComponent<Image>().sprite != soundOn)
                soundButton.GetComponent<Image>().sprite = soundOn;

            else if (!SoundManager.Instance.sound && soundButton.GetComponent<Image>().sprite != soundOff)
                soundButton.GetComponent<Image>().sprite = soundOff;
        }
        if (Input.GetMouseButtonDown(0) && !IgnoreUI() && ball.ballState == Ball.BallState.Prepare)
        {
            ball.ballState = Ball.BallState.Playing;
            homeUI.SetActive(false);
            inGameUI.SetActive(true);
            finishUI.SetActive(false);
            gameOverUI.SetActive(false);
        }
        if (ball.ballState == Ball.BallState.Finish)
        {

            homeUI.SetActive(false);

            inGameUI.SetActive(false);

            finishUI.SetActive(true);

            gameOverUI.SetActive(false);

            finishLevelText.text = "Level" + FindAnyObjectByType<LevelSpawner>().level;
        }

        if (ball.ballState == Ball.BallState.Died)
        {

            homeUI.SetActive(false);

            inGameUI.SetActive(false);

            finishUI.SetActive(false);

            gameOverUI.SetActive(true);

            gameOverScoreText.text = ScoreManager.Instance.score.ToString();

            gameOverBestText.text = PlayerPrefs.GetInt("HighScore").ToString();

            if (Input.GetMouseButtonDown(0))
            {
                ScoreManager.Instance.ResetScore();
                SceneManager.LoadScene(0);
            }
        }
    }
    private bool IgnoreUI()
    {
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = Input.mousePosition;

        List<RaycastResult> raycastResultList = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerEventData, raycastResultList);
        for(int i = 0; i < raycastResultList.Count; i++)
        {
            if (raycastResultList[i].gameObject.GetComponent<Ignore>() != null)
            {
                raycastResultList.RemoveAt(i);
                i--;
            }
        }
        return raycastResultList.Count > 0;
    }

    public void LevelSliderFill(float fillAmount)
    {
        levelSlider.fillAmount = fillAmount;
    }
    public void Settings()
    {
        buttons = !buttons;
        allButtons.SetActive(buttons);
    }
}
