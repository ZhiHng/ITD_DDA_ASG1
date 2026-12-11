/*
* Author: Zhi hng
* Date: 11 December 2026
* Description: UI Manager to manage UI between scenes
*/

using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using System.Collections;
using Unity.XR.CoreUtils;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject gameUIParent;
    [SerializeField] GameObject infoUIParent;
    [SerializeField] GameObject homeUIParent;
    [SerializeField] GameObject accountUIParent;
    [SerializeField] GameObject gameEndScreen;
    [SerializeField] GameObject levelSelection;
    [SerializeField] GameObject gameUI;
    TextMeshProUGUI money;
    TextMeshProUGUI spawnLimit;
    Canvas canvas;
    [SerializeField] GameObject messagePrefab;
    [SerializeField] GameObject messagesParent;
    [SerializeField] AudioClip[] audioClips;
    

    public static UIManager instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        money = gameUI.GetComponentsInChildren<TextMeshProUGUI>()[0];
        spawnLimit = gameUI.GetComponentsInChildren<TextMeshProUGUI>()[1];
        canvas = GetComponent<Canvas>();
    }

    public enum MenuType
    {
        ACCOUNT,
        HOME,
        INFO,
        GAME
    }

    public void SwitchMenu(int menu)
    {
        MenuType menuType = (MenuType)menu;
        accountUIParent.SetActive(false);
        homeUIParent.SetActive(false);
        infoUIParent.SetActive(false);
        gameUIParent.SetActive(false);
        ShowGameEndScreen(false);
        if (GameManager.instance.levelCountdownCoroutine != null)
            StopCoroutine(GameManager.instance.levelCountdownCoroutine);
        GameManager.instance.levelCountdownCoroutine = null;

        foreach (Transform child in messagesParent.transform)
        {
            Destroy(child.gameObject);
        }

        switch (menuType)
        {
            case MenuType.ACCOUNT:
                accountUIParent.SetActive(true);
                SceneManager.LoadScene("Account");
                break;

            case MenuType.HOME:
                ARSession session = FindFirstObjectByType<ARSession>();

                if (session != null)
                {
                    session.enabled = false;
                }

                homeUIParent.SetActive(true);
                UpdateHomeScreen();
                UpdatePlayableLevels();
                SceneManager.LoadScene("Home");
                break;

            case MenuType.INFO:
                infoUIParent.SetActive(true);
                SceneManager.LoadScene("Info");
                break;

            case MenuType.GAME:
                gameUIParent.SetActive(true);
                gameUI.SetActive(false);
                gameUIParent.GetNamedChild("Back").gameObject.SetActive(true);
                gameUIParent.GetNamedChild("Help").gameObject.SetActive(true);
                SceneManager.LoadScene("Game");
                break;
        }
    }

    public void ChangeSignUpNLogin()
    {
        if (accountUIParent.activeSelf == true)
        {
            foreach (Transform child in accountUIParent.transform)
            {
                if (child.CompareTag("SignInUpChange"))
                {
                    child.gameObject.SetActive(!child.gameObject.activeSelf);
                }
            }
        }
    }

    public void ShowGameEndScreen(bool isShown, bool isWin = false, int level = 0, string stats = "")
    {
        gameEndScreen.SetActive(isShown);
        if (isShown)
        {
            TextMeshProUGUI[] textComponents = gameEndScreen.GetComponentsInChildren<TextMeshProUGUI>();
            if (isWin)
                textComponents[0].text = "Victory";
            else
                textComponents[0].text = "Defeat";

            textComponents[1].text = "Level " + (level + 1);
            textComponents[2].text = stats;

            gameUI.SetActive(false);
            gameUIParent.GetNamedChild("Back").gameObject.SetActive(false);
            gameUIParent.GetNamedChild("Help").gameObject.SetActive(false);
        }
    }

    public void SignIn()
    {
        GameManager.instance.gameObject.GetComponent<FirebaseAuthentication>().SignIn();
    }

    public void SignUp()
    {
        GameManager.instance.gameObject.GetComponent<FirebaseAuthentication>().SignUp();
    }

    public void UpdateHomeScreen()
    {
        TextMeshProUGUI[] textComponents = homeUIParent.GetComponentsInChildren<TextMeshProUGUI>();
        print(GameManager.instance.username);
        textComponents[0].text = "UID: " + GameManager.instance.userId;
        textComponents[1].text = GameManager.instance.username;
        textComponents[2].text = "Level " + GameManager.instance.level;
        textComponents[3].text = GameManager.instance.experience + " / " + GameManager.instance.GetRequiredXP(GameManager.instance.level);
    }

    public void HomeMenuChange()
    {
        if (homeUIParent.activeSelf == true)
        {
            foreach (Transform child in homeUIParent.transform)
            {
                if (child.CompareTag("HomeMenuChange"))
                {
                    child.gameObject.SetActive(!child.gameObject.activeSelf);
                }
            }
        }
    }

    public void UpdatePlayableLevels()
    {
        int highestLevel = GameManager.instance.gameLevel;
        Button[] buttonComponents = levelSelection.GetComponentsInChildren<Button>();
        for (int i = 0; i < buttonComponents.Length; i++)
        {
            if (i <= highestLevel)
            {
                buttonComponents[i].interactable = true;
            }
            else
            {
                buttonComponents[i].interactable = false;
            }
        }
    }

    public void UpdateGameUI(bool isMoney = false, bool isSpawnLimit = false)
    {
        gameUI.SetActive(true);
        if (isMoney)
            money.text = GameManager.instance.money.ToString();
        if (isSpawnLimit)
            spawnLimit.text = GameManager.instance.currentSpawnedUnits.ToString() + " / " + GameManager.instance.maxSpawnedUnits.ToString();
    }

    public enum MessageType
    {
        Error,
        Warning,
        Success
    }

    public void ShowMessage(int colorType, string text, Vector2 position, float displayTime = 1f, float fadeTime = 1f, int fontSize = 24)
    {
        Color color = Color.white;

        switch ((MessageType)colorType)
        {
            case MessageType.Error:
                color = Color.red;
                break;

            case MessageType.Warning:
                color = Color.yellow;
                break;

            case MessageType.Success:
                color = Color.green;
                break;
        }

        SpawnMessage(text, color, position, displayTime, fadeTime, fontSize);
    }

    public void SpawnMessage(string text, Color color, Vector2 position, float displayTime = 1f, float fadeTime = 1f, int fontSize = 24)
    {
        GameObject msg = Instantiate(messagePrefab, messagesParent.transform);

        TextMeshProUGUI tmp = msg.GetComponent<TextMeshProUGUI>();

        tmp.text = text;
        tmp.color = color;
        tmp.fontSize = fontSize;
        tmp.rectTransform.position = position;

        StartCoroutine(FadeMessage(tmp, displayTime, fadeTime));
    }

    IEnumerator FadeMessage(TextMeshProUGUI text, float displayTime, float fadeDuration)
    {
        Color color = text.color;

        yield return new WaitForSeconds(displayTime);

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            color.a = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            text.color = color;

            yield return null;
        }

        Destroy(text.gameObject);
    }

    public void QuickPlayAudioClip(int clipIndex)
    {
        PlayAudioClip(clipIndex, 0.3f);
    }

    public void PlayAudioClip(int clipIndex, float volume = 1f)
    {
        AudioSource.PlayClipAtPoint(audioClips[clipIndex], Camera.main.transform.position, volume);
    }
}
