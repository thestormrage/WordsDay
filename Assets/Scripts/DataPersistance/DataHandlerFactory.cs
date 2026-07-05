using UnityEngine;

public static class DataHandlerFactory
{
    public static IDataHandler CreateDataHandler(string fileName, bool useEncryption)
    {
#if UNITY_ANDROID || UNITY_IOS
        return new FirebaseDatahandler();
#elif UNITY_EDITOR
        return new FileDataHandler(Application.persistentDataPath, fileName, useEncryption);
#else
        return new YandexDataHandler();
#endif
    }
}