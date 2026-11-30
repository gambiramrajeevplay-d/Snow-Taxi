
using Script;
using System.Collections;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class Level_Button : MonoBehaviour
{
    [Header("Level Details")]
    [SerializeField] private string sceneNameToLoad = "MainGame";
    [SerializeField] private int levelToLoad = 1;
    [SerializeField] private bool isPaidLevel = false;

    [Header("Level Status Images")]
    [SerializeField] private GameObject lockedImage;
    [SerializeField] private GameObject unlockedImage;
    [SerializeField] private GameObject completedImage;

    [Header("Menus")]
    [SerializeField] private LevelSelectionUI levelSelectionUI;

    [Header("Loading Screen")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject loadingScreentab;

    private Button levelButton;

    private void Awake()
    {
        EnsureInitialized();

        levelButton.interactable = false;

        // Hide all status images initially
        UpdateLevelImages(false);
    }

    private void Start()
    {
        EnsureInitialized();

        levelButton.onClick.RemoveAllListeners();
        levelButton.onClick.AddListener(LoadLevel);
    }

    private void EnsureInitialized()
    {
        if (levelButton == null)
            levelButton = GetComponent<Button>();
    }

    // Update Locked, Unlocked and Completed images
    private void UpdateLevelImages(bool unlocked)
    {
        int playerLevel = PlayerPrefs.GetInt(
            StringsData.playerLevel, 1);

        // Current playerLevel represents the next level to unlock.
        bool completed = playerLevel > levelToLoad;

        if (lockedImage)
            lockedImage.SetActive(!unlocked && !completed);

        if (unlockedImage)
            unlockedImage.SetActive(unlocked && !completed);

        if (completedImage)
            completedImage.SetActive(completed);
    }

    // Called from LevelSelectionUI
    public void SetUnlocked(bool unlocked)
    {
        EnsureInitialized();

        int unlockedAll = PlayerPrefs.GetInt(
            StringsData.unlockedAllLevels, 0);

        int playerLevel = PlayerPrefs.GetInt(
            StringsData.playerLevel, 1);

        levelButton.onClick.RemoveAllListeners();

        // Level 1 is always free
        if (levelToLoad == 1)
        {
            levelButton.interactable = true;

            UpdateLevelImages(true);

            levelButton.onClick.AddListener(LoadLevel);
            return;
        }

        // Special case: Level 5 after completing Level 4
        if (isPaidLevel && levelToLoad == 5)
        {
            if (playerLevel >= 5)
            {
                bool purchased = unlockedAll == 1;

                levelButton.interactable = true;

                UpdateLevelImages(purchased);

                levelButton.onClick.AddListener(() =>
                {
                    if (purchased)
                    {
                        LoadLevel();
                    }
                    else
                    {
                        if (levelSelectionUI != null)
                            levelSelectionUI.ShowUnlockAllPanel();
                    }
                });

                return;
            }
        }

        // Paid level that has not been purchased
        if (isPaidLevel && unlockedAll == 0)
        {
            levelButton.interactable = true;

            UpdateLevelImages(false);

            levelButton.onClick.AddListener(() =>
            {
                if (levelSelectionUI != null)
                    levelSelectionUI.ShowUnlockAllPanel();
            });

            return;
        }

        // Normal level
        levelButton.interactable = unlocked;

        UpdateLevelImages(unlocked);

        if (unlocked)
            levelButton.onClick.AddListener(LoadLevel);
    }

    // Compatibility method
    public void UnLockLevel()
    {
        int playerLevel = PlayerPrefs.GetInt(
            StringsData.playerLevel, 1);

        bool unlocked = playerLevel >= levelToLoad;

        SetUnlocked(unlocked);
    }

    private void LoadLevel()
    {
        int unlockedAll = PlayerPrefs.GetInt(
            StringsData.unlockedAllLevels, 0);

        // Check paid level access
        if (isPaidLevel && unlockedAll == 0)
        {
            if (levelSelectionUI != null)
                levelSelectionUI.ShowUnlockAllPanel();

            return;
        }

        // Save selected level
        PlayerPrefs.SetInt(
            StringsData.levelToLoad, levelToLoad);

        PlayerPrefs.Save();

        string targetScene = sceneNameToLoad;

        // Configure loading screen
        if (AndroidTV.IsAndroidOrFireTv())
        {
            if (loadingScreen)
                loadingScreen.SetActive(true);

            if (loadingScreentab)
                loadingScreentab.SetActive(false);
        }
        else
        {
            if (loadingScreen)
                loadingScreen.SetActive(false);

            if (loadingScreentab)
                loadingScreentab.SetActive(true);
        }

        StartCoroutine(LoadLevelWithDelay(targetScene));
    }

    private IEnumerator LoadLevelWithDelay(string sceneName)
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(sceneName);
    }

    // Call this when player successfully completes a level
    public void CompleteLevel()
    {
        int currentLevel = PlayerPrefs.GetInt(
            StringsData.levelToLoad, 1);

        int playerLevel = PlayerPrefs.GetInt(
            StringsData.playerLevel, 1);

        if (playerLevel <= currentLevel)
        {
            PlayerPrefs.SetInt(
                StringsData.playerLevel, currentLevel + 1);
        }

        PlayerPrefs.Save();
    }

    public int GetLevelNumberSafe()
    {
        return Mathf.Max(1, levelToLoad);
    }
}
