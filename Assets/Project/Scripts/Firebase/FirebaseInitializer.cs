
using UnityEngine;
using Firebase;
using Firebase.Extensions;
using System;

public class FirebaseInitializer : MonoBehaviour
{
    public static FirebaseApp App { get; private set; }
    public static bool IsReady { get; private set; }

    private bool initializationStarted;

    private void Start()
    {
        InitializeFirebase();
    }

    public void InitializeFirebase()
    {
        if (initializationStarted)
            return;

        initializationStarted = true;

        Debug.Log("[Firebase] Initializing...");

        FirebaseApp.CheckAndFixDependenciesAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError(
                        "[Firebase] Initialization cancelled."
                    );
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError(
                        "[Firebase] Initialization failed: " +
                        task.Exception
                    );
                    return;
                }

                DependencyStatus status = task.Result;

                if (status == DependencyStatus.Available)
                {
                    App = FirebaseApp.DefaultInstance;
                    IsReady = true;

                    Debug.Log(
                        "[Firebase] Successfully initialized!"
                    );
                }
                else
                {
                    IsReady = false;

                    Debug.LogError(
                        "[Firebase] Dependencies unavailable: " +
                        status
                    );
                }
            });
    }
}
