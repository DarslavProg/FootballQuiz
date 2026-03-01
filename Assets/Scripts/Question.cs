using System;

[Serializable]
public class Question
{
    public string questionText;      // Текст вопроса
    public string[] answers;         // Массив из 4 вариантов ответов (будет перемешиваться)
    public int correctIndex;         // Индекс правильного ответа (обновляется после перемешивания)
    public string correctAnswer;     // Сам правильный ответ (для поиска после перемешивания)

    // Конструктор для создания вопроса
    public Question(string text, string[] answerOptions, string correct)
    {
        questionText = text;
        answers = answerOptions;
        correctAnswer = correct;
        
        // Находим индекс правильного ответа в массиве
        correctIndex = Array.IndexOf(answers, correct);
    }

    // Метод для перемешивания ответов и обновления индекса
    public void ShuffleAnswers()
    {
        // Перемешиваем массив ответов (алгоритм Фишера-Йетса)
        int n = answers.Length;
        for (int i = n - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            string temp = answers[i];
            answers[i] = answers[j];
            answers[j] = temp;
        }
        
        // После перемешивания находим новый индекс правильного ответа
        correctIndex = Array.IndexOf(answers, correctAnswer);
    }
}
