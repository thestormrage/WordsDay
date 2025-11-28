using UnityEngine;
using Firebase;
using Firebase.Auth; // Если используете аутентификацию
using Firebase.Database; // Если используете Realtime Database
using System.Threading.Tasks;
using System; // Для Action

public class InitilizeManager : MonoBehaviour
{
    public static event Action OnFirebaseInitialized;
    private static bool _isFirebaseInitialized = false;
    public GameObject LoadingScreen;

    private static TaskCompletionSource<bool> _firebaseReady = new TaskCompletionSource<bool>();
    public static Task FirebaseReady => _firebaseReady.Task;

    async void Awake()
    {
        // Убедитесь, что этот объект не уничтожается при смене сцен,
        // если вам нужны менеджеры Firebase на протяжении всей игры.
        // Если инициализатор нужен только для первой сцены, то DontDestroyOnLoad не нужен.
        // DontDestroyOnLoad(gameObject);

        try
        {
            await InitializeFirebaseAsync();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Firebase initialization failed: {ex}");
            _firebaseReady.SetException(ex);
        }

        //if (_isFirebaseInitialized)
        //{
        //    Debug.Log("Firebase уже инициализирован.");
        //    // Если уже инициализирован, немедленно вызываем событие
        //    OnFirebaseInitialized?.Invoke();
        //    // Если этот объект создается повторно (например, при загрузке той же сцены),
        //    // а он не DontDestroyOnLoad, то он должен уничтожить себя, чтобы избежать дублирования.
        //    // Destroy(gameObject); 
        //    return;
        //}

        //Debug.Log("Начало инициализации Firebase...");
        //if (LoadingScreen != null)
        //{
        //    LoadingScreen.SetActive(true); // Показать экран загрузки
        //}

        //InitializeFirebase();
    }

    private async void InitializeFirebase()
    {
        try
        {
            // Проверка зависимостей Firebase
            DependencyStatus dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

            if (dependencyStatus == DependencyStatus.Available)
            {
                //FirebaseDatabase.DefaultInstance.SetPersistenceEnabled(false);
                // Инициализация Firebase App
                FirebaseApp app = FirebaseApp.DefaultInstance;
                Debug.Log($"Firebase App Name: {app.Name}");

                // Опционально: Инициализация конкретных сервисов Firebase здесь
                // Например, для аутентификации:
                // FirebaseAuth auth = FirebaseAuth.DefaultInstance;
                // Debug.Log($"Firebase Auth initialized: {auth != null}");

                // Например, для Realtime Database:
                // FirebaseDatabase db = FirebaseDatabase.DefaultInstance;
                // db.SetPersistenceEnabled(true); // Включение оффлайн-режима
                // Debug.Log($"Firebase Database initialized: {db != null}");

                // Например, для Cloud Firestore:
                // FirebaseFirestore firestore = FirebaseFirestore.DefaultInstance;
                // Debug.Log($"Firebase Firestore initialized: {firestore != null}");

                // Если у вас есть Firebase Auth, можно здесь попробовать анонимно залогиниться,
                // если это первый запуск или нет пользователя.
                // FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;
                // if (user == null)
                // {
                //     Debug.Log("Пользователь Firebase не найден, попытка анонимной авторизации...");
                //     var result = await FirebaseAuth.DefaultInstance.SignInAnonymouslyAsync();
                //     Debug.Log($"Анонимная авторизация успешна: {result.IsAnonymous}");
                // }


                _isFirebaseInitialized = true;
                Debug.Log("Firebase успешно инициализирован!");

                // Сообщить всем подписчикам, что Firebase готов
                if (OnFirebaseInitialized != null)
                {
                    OnFirebaseInitialized.Invoke();
                }

                if (LoadingScreen != null)
                {
                    LoadingScreen.SetActive(false); // Скрыть экран загрузки
                }

            }
            else
            {
                Debug.LogError($"Не удалось разрешить зависимости Firebase: {dependencyStatus}");
                // Отобразить сообщение об ошибке пользователю или выйти
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка при инициализации Firebase: {e.Message}");
            // Обработка исключений
        }
    }

    private async Task InitializeFirebaseAsync()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (dependencyStatus == DependencyStatus.Available)
        {
            // Firebase is ready to use
            Debug.Log("Firebase initialized successfully.");
            _firebaseReady.SetResult(true);
        }
        else
        {
            throw new Exception($"Firebase dependencies are not available: {dependencyStatus}");
        }
    }
}
