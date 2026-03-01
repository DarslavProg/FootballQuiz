using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Метод для кнопки "Начать тест"
    public void StartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    // Метод для кнопки "Рекорды" - открывает сцену Result в режиме просмотра рекорда
    public void ShowRecords()
    {
        // Устанавливаем режим просмотра только рекорда
        ResultManager.ShowRecordMode();
        // Загружаем сцену результатов
        SceneManager.LoadScene("Result");
    }

    // Метод для кнопки "Выход"
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Приложение закрыто");
        
        // Для тестирования в редакторе Unity
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
