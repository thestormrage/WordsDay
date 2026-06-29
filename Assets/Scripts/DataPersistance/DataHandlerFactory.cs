using UnityEngine;

public static class DataHandlerFactory
{
    public static IDataHandler CreateDataHandler(string fileName, bool useEncryption)
    {
#if UNITY_ANDROID || UNITY_IOS
        // Твой обновленный FirebaseDatahandler уже адаптирован нами для обеих платформ:
        // На WebGL он сохраняет в PlayerPrefs, а на Android - в Firebase.
        Debug.Log("[Factory] Инициализирован кроссплатформенный FirebaseDatahandler");
        return new FirebaseDatahandler();
#else
        // Для ПК билдов или тестов в редакторе используем локальное сохранение в файлы
        Debug.Log("[Factory] Инициализирован FileDataHandler (локальные файлы)");
        return new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
#endif
    }
}