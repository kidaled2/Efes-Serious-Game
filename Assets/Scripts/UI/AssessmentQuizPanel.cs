using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class AssessmentQuizPanel : MonoBehaviour
{
    [Header("Root")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private GameObject questionRoot;
    [SerializeField] private GameObject resultsRoot;

    [Header("Question UI")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private Button[] optionButtons;
    [SerializeField] private TMP_Text[] optionTexts;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;

    [Header("Result UI")]
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text resultBodyText;
    [SerializeField] private Button returnToMenuButton;

    [Header("Colors")]
    [SerializeField] private Color normalOptionColor = new Color(0.13f, 0.16f, 0.2f, 0.95f);
    [SerializeField] private Color selectedOptionColor = new Color(0.34f, 0.45f, 0.62f, 0.98f);
    [SerializeField] private Color disabledOptionColor = new Color(0.08f, 0.09f, 0.11f, 0.75f);

    private AssessmentQuizQuestion[] questions;
    private Action<int> quizCompleted;
    private int[] selectedAnswers;
    private int currentQuestionIndex;
    private int selectedAnswerIndex = -1;

    private void Awake()
    {
        if (panelRoot == null)
        {
            panelRoot = gameObject;
        }

        Hide();
    }

    public void ShowQuiz(string title, AssessmentQuizQuestion[] quizQuestions, Action<int> onCompleted)
    {
        questions = quizQuestions ?? Array.Empty<AssessmentQuizQuestion>();
        quizCompleted = onCompleted;
        selectedAnswers = new int[questions.Length];
        for (int i = 0; i < selectedAnswers.Length; i++)
        {
            selectedAnswers[i] = -1;
        }

        currentQuestionIndex = 0;
        selectedAnswerIndex = -1;

        if (titleText != null)
        {
            titleText.text = title;
        }

        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }

        SetQuestionMode(true);
        ShowQuestion();
    }

    public void ShowResults(int preTestScore, int postTestScore, int totalQuestions, Action onReturnToMenu)
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }

        SetQuestionMode(false);

        int difference = postTestScore - preTestScore;
        string differenceText = difference > 0 ? $"+{difference}" : difference.ToString();

        if (resultTitleText != null)
        {
            resultTitleText.text = "Değerlendirme Sonucu";
        }

        if (resultBodyText != null)
        {
            resultBodyText.text =
                $"İlk Skor: {preTestScore}/{totalQuestions}\n" +
                $"Son Skor: {postTestScore}/{totalQuestions}\n" +
                $"Gelişim: {differenceText}";
        }

        if (returnToMenuButton != null)
        {
            returnToMenuButton.onClick.RemoveAllListeners();
            returnToMenuButton.onClick.AddListener(() => onReturnToMenu?.Invoke());
        }
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private void ShowQuestion()
    {
        if (questions.Length == 0)
        {
            quizCompleted?.Invoke(0);
            return;
        }

        AssessmentQuizQuestion question = questions[currentQuestionIndex];
        selectedAnswerIndex = selectedAnswers[currentQuestionIndex];

        if (progressText != null)
        {
            progressText.text = $"{currentQuestionIndex + 1}/{questions.Length}";
        }

        if (questionText != null)
        {
            questionText.text = question.question;
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int optionIndex = i;
            bool hasOption = question.answers != null && i < question.answers.Length;

            if (optionButtons[i] != null)
            {
                optionButtons[i].gameObject.SetActive(hasOption);
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => SelectAnswer(optionIndex));
            }

            if (optionTexts != null && i < optionTexts.Length && optionTexts[i] != null)
            {
                optionTexts[i].text = hasOption ? question.answers[i] : string.Empty;
            }
        }

        if (nextButtonText != null)
        {
            nextButtonText.text = currentQuestionIndex == questions.Length - 1 ? "Testi Bitir" : "Sonraki";
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(Advance);
        }

        RefreshButtons();
    }

    private void SelectAnswer(int answerIndex)
    {
        selectedAnswerIndex = answerIndex;
        selectedAnswers[currentQuestionIndex] = answerIndex;
        RefreshButtons();
    }

    private void Advance()
    {
        if (selectedAnswerIndex < 0)
        {
            return;
        }

        if (currentQuestionIndex < questions.Length - 1)
        {
            currentQuestionIndex++;
            ShowQuestion();
            return;
        }

        quizCompleted?.Invoke(CalculateScore());
    }

    private int CalculateScore()
    {
        int score = 0;
        for (int i = 0; i < questions.Length; i++)
        {
            if (selectedAnswers[i] == questions[i].correctAnswerIndex)
            {
                score++;
            }
        }

        return score;
    }

    private void RefreshButtons()
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (optionButtons[i] == null || !optionButtons[i].gameObject.activeSelf)
            {
                continue;
            }

            Image image = optionButtons[i].GetComponent<Image>();
            if (image != null)
            {
                image.color = i == selectedAnswerIndex ? selectedOptionColor : normalOptionColor;
            }
        }

        if (nextButton != null)
        {
            bool canAdvance = selectedAnswerIndex >= 0;
            nextButton.interactable = canAdvance;

            Image image = nextButton.GetComponent<Image>();
            if (image != null)
            {
                image.color = canAdvance ? selectedOptionColor : disabledOptionColor;
            }
        }
    }

    private void SetQuestionMode(bool showQuestion)
    {
        if (questionRoot != null)
        {
            questionRoot.SetActive(showQuestion);
        }

        if (resultsRoot != null)
        {
            resultsRoot.SetActive(!showQuestion);
        }
    }
}
