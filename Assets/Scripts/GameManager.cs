using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Список вопросов")]
    public List<Question> questions = new List<Question>();

    [Header("UI Элементы")]
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI[] answerTexts;

    private int currentQuestionIndex = 0;
    private int score = 0;
    private int highScore = 0;
    private int totalQuestions = 10;

    void Start()
    {
        LoadQuestions();
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        ShowQuestion();
    }

    // Загрузка вопросов (все 10 вопросов с перемешиванием ответов)
    void LoadQuestions()
    {
        questions.Clear();

        // Вопрос 1 - Правильный ответ: "5 февраля"
        questions.Add(new Question(
            "Когда день рождения у Неймара и Криштиану Роналду?",
            new string[] { "27 марта", "5 февраля", "3 июля", "У них разные даты" },
            "5 февраля"
        ));

        // Вопрос 2 - Правильный ответ: "5 раз"
        questions.Add(new Question(
            "Сколько раз сборная Бразилии выигрывала Чемпионат мира?",
            new string[] { "Ни разу", "1 раз", "3 раза", "5 раз" },
            "5 раз"
        ));

        // Вопрос 3 - Правильный ответ: "672 гола"
        questions.Add(new Question(
            "Сколько голов забил Лионель Месси за «Барселону»?",
            new string[] { "30 голов", "Месси не забивал голы", "100 голов", "672 гола" },
            "672 гола"
        ));

        // Вопрос 4 - Правильный ответ: "6 марта 1902 года"
        questions.Add(new Question(
            "Когда был основан «Реал Мадрид»?",
            new string[] { "6 марта 1902 года", "6 марта 1899 года", "7 марта 1902 года", "10 июля 2003 года" },
            "6 марта 1902 года"
        ));

        // Вопрос 5 - Правильный ответ: "Испания"
        questions.Add(new Question(
            "Из какой страны футбольный клуб «Барселона»?",
            new string[] { "Франция", "Испания", "Бразилия", "Россия" },
            "Испания"
        ));

        // Вопрос 6 - Правильный ответ: "ПСЖ"
        questions.Add(new Question(
            "За какой клуб играл Килиан Мбаппе до перехода в «Реал Мадрид»?",
            new string[] { "Челси", "ЦСКА", "ПСЖ", "Ювентус" },
            "ПСЖ"
        ));

        // Вопрос 7 - Правильный ответ: "Испания"
        questions.Add(new Question(
            "За какую сборную играет Ламин Ямаль?",
            new string[] { "Испания", "Италия", "Германия", "Португалия" },
            "Испания"
        ));

        // Вопрос 8 - Правильный ответ: "Зинедин Зидан"
        questions.Add(new Question(
            "Какой футболист: Франция, центральный полузащитник, номер 10?",
            new string[] { "Зинедин Зидан", "Ферран Торрес", "Лионель Месси", "Неймар" },
            "Зинедин Зидан"
        ));

        // Вопрос 9 - Правильный ответ: "Удаление игрока с поля"
        questions.Add(new Question(
            "Что означает красная карточка в футболе?",
            new string[] { "Удаление игрока с поля", "Ничего не значит", "Награда игроку", "Даёт очки команде" },
            "Удаление игрока с поля"
        ));

        // Вопрос 10 - Правильный ответ: "Реал Мадрид"
        questions.Add(new Question(
            "У какого клуба 15 кубков Лиги Чемпионов УЕФА?",
            new string[] { "Милан", "ПСЖ", "Зенит", "Реал Мадрид" },
            "Реал Мадрид"
        ));

        // Перемешиваем вопросы и ответы в каждом вопросе
        ShuffleQuestions();
        ShuffleAnswersInQuestions();
    }

    // Перемешивание порядка вопросов
    void ShuffleQuestions()
    {
        int n = questions.Count;
        for (int i = n - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Question temp = questions[i];
            questions[i] = questions[j];
            questions[j] = temp;
        }
    }

    // Перемешивание ответов в каждом вопросе
    void ShuffleAnswersInQuestions()
    {
        foreach (Question q in questions)
        {
            q.ShuffleAnswers();
        }
    }

    // Отображение текущего вопроса
    void ShowQuestion()
    {
        if (currentQuestionIndex >= questions.Count)
        {
            FinishQuiz();
            return;
        }

        Question q = questions[currentQuestionIndex];
        progressText.text = "Вопрос " + (currentQuestionIndex + 1) + " из " + totalQuestions;
        questionText.text = q.questionText;

        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = q.answers[i];
        }
    }

    // Проверка ответа (вызывается кнопками)
    public void CheckAnswer(int index)
    {
        if (index == questions[currentQuestionIndex].correctIndex)
        {
            score++;
        }
        currentQuestionIndex++;
        ShowQuestion();
    }

    // Завершение теста
    void FinishQuiz()
    {
        // Сохранение рекорда
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        // Передача результатов в ResultManager
        ResultManager.SetResults(score, totalQuestions, highScore);
        
        // Загрузка сцены результатов
        SceneManager.LoadScene("Result");
    }
}
