using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    [Header("UI Элементы - Тексты")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI percentText;
    public TextMeshProUGUI highScoreText;

    [Header("UI Элементы - Кнопки")]
    public Button restartButton;      // Кнопка "Попробовать снова"
    public Button menuButton;         // Кнопка "В меню"

    [Header("Настройки")]
    public int totalQuestionsCount = 10;  // Общее количество вопросов

    // Статические переменные для передачи данных между сценами
    private static bool showOnlyRecord = false;
    private static int currentScore = 0;
    private static int totalQuestions = 0;
    private static int bestScore = 0;

    void Start()
    {
        if (showOnlyRecord)
        {
            ShowRecordOnly();
        }
        else
        {
            ShowResults();
        }
    }

    // Установка результатов после прохождения теста (вызывается из GameManager)
    public static void SetResults(int score, int total, int highScore)
    {
        currentScore = score;
        totalQuestions = total;
        bestScore = highScore;
        showOnlyRecord = false;  // Режим полного отображения результатов
    }

    // Установка режима просмотра только рекорда (вызывается из MainMenuManager)
    public static void ShowRecordMode()
    {
        bestScore = PlayerPrefs.GetInt("HighScore", 0);
        showOnlyRecord = true;  // Режим только рекорда
    }

    // Отображение только рекорда (из главного меню)
    void ShowRecordOnly()
    {
        // Тексты
        if (scoreText != null)
            scoreText.text = "Вы ещё не проходили тест";

        if (percentText != null)
            percentText.text = "-";  // Прочерк вместо процента

        if (highScoreText != null)
        {
            int record = PlayerPrefs.GetInt("HighScore", 0);
            if (record > 0)
                highScoreText.text = "Ваш рекорд: " + record + " из " + totalQuestionsCount;
            else
                highScoreText.text = "Рекорд: пока нет";
        }

        // Кнопки: скрываем "Попробовать снова", оставляем только "В меню"
        if (restartButton != null)
            restartButton.gameObject.SetActive(false);  // Скрыть кнопку

        if (menuButton != null)
            menuButton.gameObject.SetActive(true);  // Показать кнопку
    }

    // Отображение результатов после теста
    void ShowResults()
    {
        // Тексты
        if (scoreText != null)
            scoreText.text = "Вы ответили правильно на " + currentScore + " из " + totalQuestionsCount;

        if (percentText != null)
        {
            int percent = Mathf.RoundToInt((float)currentScore / totalQuestionsCount * 100);
            percentText.text = percent + "%";
        }

        if (highScoreText != null)
        {
            int record = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "Ваш рекорд: " + record + " из " + totalQuestionsCount;
        }

        // Кнопки: показываем обе кнопки
        if (restartButton != null)
            restartButton.gameObject.SetActive(true);  // Показать кнопку

        if (menuButton != null)
            menuButton.gameObject.SetActive(true);  // Показать кнопку
    }

    // Кнопка "Попробовать снова"
    public void RestartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    // Кнопка "В главное меню"
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}