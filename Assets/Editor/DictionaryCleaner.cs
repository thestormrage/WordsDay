using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;

public class DictionaryCleaner : Editor
{
    // Эта строчка создает новую кнопку в верхнем меню Unity
    [MenuItem("Tools/Очистить словарь")]
    public static void CleanDictionary()
    {
        // Указываем пути к файлам в папке Assets
        string dictPath = Application.dataPath + "/Resources/summary.txt";
        string badWordsPath = Application.dataPath + "/Resources/bad_words.txt";
        string outputPath = Application.dataPath + "/Resources/clean_dictionary.txt";

        // Проверяем, лежат ли файлы на месте
        if (!File.Exists(dictPath) || !File.Exists(badWordsPath))
        {
            Debug.LogError("Файлы не найдены! Положите dictionary.txt и bad_words.txt в папку Assets.");
            return;
        }

        // Читаем оба файла, убираем пробелы по краям и переводим в нижний регистр
        var fullDict = File.ReadAllLines(dictPath).Select(w => w.Trim().ToLower()).ToList();
        var badWords = File.ReadAllLines(badWordsPath).Select(w => w.Trim().ToLower()).ToList();

        int originalCount = fullDict.Count;

        // Магия LINQ: оставляем только те слова, в которых не встречается ни одного корня из блэклиста
        var cleanDict = fullDict.Where(word => !badWords.Any(bad => word.Contains(bad))).ToList();

        // Сохраняем результат в новый файл
        File.WriteAllLines(outputPath, cleanDict);

        // Заставляем Unity обновить окно Project, чтобы новый файл сразу появился
        AssetDatabase.Refresh();

        // Выводим отчет в консоль
        Debug.Log($"Очистка завершена! Было {originalCount} слов, стало {cleanDict.Count}. Удалено: {originalCount - cleanDict.Count}");
    }
}