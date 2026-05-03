using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public struct AssessmentQuizQuestion
{
    [TextArea(2, 4)] public string question;
    public string[] answers;
    public int correctAnswerIndex;

    public AssessmentQuizQuestion(string question, string[] answers, int correctAnswerIndex)
    {
        this.question = question;
        this.answers = answers;
        this.correctAnswerIndex = correctAnswerIndex;
    }
}

[DisallowMultipleComponent]
public class AssessmentQuizManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AssessmentQuizPanel quizPanel;
    [SerializeField] private KeyboardMouseFirstPersonController playerController;
    [SerializeField] private MousePickupInteractor pickupInteractor;
    [SerializeField] private WorldEndGameButton endGameButton;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private bool showPreTestOnStart = true;

    private AssessmentQuizQuestion[] questions;
    private int preTestScore;
    private bool hasPreTestScore;
    private bool isQuizOpen;

    public bool IsQuizOpen => isQuizOpen;

    private void Awake()
    {
        questions = CreateQuestions();

        if (quizPanel == null)
        {
            quizPanel = FindObjectOfType<AssessmentQuizPanel>(true);
        }

        if (playerController == null)
        {
            playerController = FindObjectOfType<KeyboardMouseFirstPersonController>(true);
        }

        if (pickupInteractor == null)
        {
            pickupInteractor = FindObjectOfType<MousePickupInteractor>(true);
        }

        if (endGameButton == null)
        {
            endGameButton = FindObjectOfType<WorldEndGameButton>(true);
        }
    }

    private IEnumerator Start()
    {
        if (showPreTestOnStart)
        {
            yield return null;
            ShowPreTest();
        }
    }

    public void ShowPreTest()
    {
        if (quizPanel == null)
        {
            SetGameInputEnabled(true);
            return;
        }

        isQuizOpen = true;
        SetGameInputEnabled(false);
        quizPanel.ShowQuiz("Ön Test", questions, HandlePreTestCompleted);
    }

    public void ShowPostTest()
    {
        if (quizPanel == null)
        {
            ReturnToMainMenu();
            return;
        }

        isQuizOpen = true;
        SetGameInputEnabled(false);
        quizPanel.ShowQuiz("Son Test", questions, HandlePostTestCompleted);
    }

    public void ReturnToMainMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }

    private void HandlePreTestCompleted(int score)
    {
        preTestScore = score;
        hasPreTestScore = true;
        isQuizOpen = false;
        quizPanel.Hide();
        SetGameInputEnabled(true);
    }

    private void HandlePostTestCompleted(int score)
    {
        int firstScore = hasPreTestScore ? preTestScore : 0;
        quizPanel.ShowResults(firstScore, score, questions.Length, ReturnToMainMenu);
    }

    private void SetGameInputEnabled(bool enabled)
    {
        if (playerController != null)
        {
            playerController.enabled = enabled;
        }

        if (pickupInteractor != null)
        {
            pickupInteractor.enabled = enabled;
        }

        if (endGameButton != null)
        {
            endGameButton.enabled = enabled;
        }

        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private static AssessmentQuizQuestion[] CreateQuestions()
    {
        return new[]
        {
            new AssessmentQuizQuestion(
                "Celsus Kütüphanesi cephesindeki Sophia figürü hangi kavramı temsil eder?",
                new[] { "A) Bilgelik", "B) Erdem", "C) Taş işçiliği" },
                0),
            new AssessmentQuizQuestion(
                "Arete figürünün temsil ettiği temel değer hangisidir?",
                new[] { "A) Ticaret", "B) Erdem ve ahlaki mükemmellik", "C) Su mühendisliği" },
                1),
            new AssessmentQuizQuestion(
                "Bir arkeolojik kazıda bulunan cam bir kap veya cam boncuk nasıl korunmalıdır?",
                new[]
                {
                    "A) Ağır taş eser destek bölmesine yerleştirilmelidir",
                    "B) Bölmeli ve hassas cam koruma kutusuna yerleştirilmelidir",
                    "C) Seramik eser kutusuna rastgele bırakılmalıdır"
                },
                1),
            new AssessmentQuizQuestion(
                "Taş yazıt / mermer kitabe parçası için en uygun saklama yöntemi hangisidir?",
                new[]
                {
                    "A) Ağırlığını taşıyabilecek sabit ve destekli bir alanda korunması",
                    "B) İnce cam eserlerle aynı bölmeye konulması",
                    "C) Sadece kumaşla sarılıp yerde bırakılması"
                },
                0)
        };
    }
}
