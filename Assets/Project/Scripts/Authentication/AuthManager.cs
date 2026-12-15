
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;

public class AuthManager : MonoBehaviour
{
    public static AuthManager Instance { get; private set; }

    private FirebaseAuth auth;
    private FirebaseFirestore db;

    public FirebaseUser CurrentUser =>
        auth != null ? auth.CurrentUser : null;

    public bool IsLoggedIn =>
        CurrentUser != null;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

   private IEnumerator Start()
    {
        float timeout = 30f;

        while (!FirebaseInitializer.IsReady && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (!FirebaseInitializer.IsReady)
        {
            Debug.LogError(
                "[AuthManager] Firebase initialization timeout!"
            );
            yield break;
        }

        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;

        Debug.Log("[AuthManager] Initialized!");

        CheckCurrentSession();
    }

    // =========================
    // REGISTER
    // =========================

    public void Register(
        string email,
        string password,
        string displayName,
        Action<bool, string> callback)
    {
        if (auth == null || db == null)
        {
            callback?.Invoke(false, "Firebase belum siap.");
            return;
        }

        email = email.Trim();
        displayName = displayName.Trim();

        if (string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(displayName))
        {
            callback?.Invoke(false, "Semua kolom wajib diisi.");
            return;
        }

        if (password.Length < 6)
        {
            callback?.Invoke(false, "Password minimal 6 karakter.");
            return;
        }

        auth.CreateUserWithEmailAndPasswordAsync(
            email,
            password
        ).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                callback?.Invoke(false, "Registrasi dibatalkan.");
                return;
            }

            if (task.IsFaulted)
            {
                callback?.Invoke(
                    false,
                    task.Exception?.GetBaseException().Message
                );
                return;
            }

            FirebaseUser user = task.Result.User;

            SavePlayerProfile(
                user,
                displayName,
                (success, message) =>
                {
                    if (success)
                    {
                        callback?.Invoke(
                            true,
                            "Registrasi berhasil!"
                        );
                    }
                    else
                    {
                        callback?.Invoke(
                            false,
                            "Akun berhasil dibuat, tetapi profil gagal disimpan: "
                            + message
                        );
                    }
                }
            );
        });
    }

    // =========================
    // SAVE PLAYER PROFILE
    // =========================

    private void SavePlayerProfile(
        FirebaseUser user,
        string displayName,
        Action<bool, string> callback)
    {
        DocumentReference playerRef =
            db.Collection("users").Document(user.UserId);

        Dictionary<string, object> profile =
            new Dictionary<string, object>
            {
                { "uid", user.UserId },
                { "displayName", displayName },
                { "email", user.Email },
                { "createdAt", FieldValue.ServerTimestamp },
                { "updatedAt", FieldValue.ServerTimestamp }
            };

        playerRef.SetAsync(profile)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    callback?.Invoke(
                        false,
                        task.Exception?.GetBaseException().Message
                        ?? "Database operation cancelled."
                    );
                    return;
                }

                Debug.Log(
                    "[AuthManager] Player profile saved: "
                    + user.UserId
                );

                callback?.Invoke(true, "Profile saved.");
            });
    }

    // =========================
    // LOGIN
    // =========================

    public void Login(
        string email,
        string password,
        Action<bool, string> callback)
    {
        if (auth == null)
        {
            callback?.Invoke(false, "Firebase belum siap.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(password))
        {
            callback?.Invoke(false, "Email dan password wajib diisi.");
            return;
        }

        auth.SignInWithEmailAndPasswordAsync(
            email.Trim(),
            password
        ).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                callback?.Invoke(false, "Login dibatalkan.");
                return;
            }

            if (task.IsFaulted)
            {
                callback?.Invoke(
                    false,
                    task.Exception?.GetBaseException().Message
                );
                return;
            }

            FirebaseUser user = task.Result.User;

            Debug.Log(
                "[AuthManager] Login successful: "
                + user.UserId
            );

            callback?.Invoke(true, "Login berhasil!");
        });
    }

    // =========================
    // CHECK SESSION
    // =========================

    public void CheckCurrentSession()
    {
        if (CurrentUser != null)
        {
            Debug.Log(
                "[AuthManager] Existing session found: "
                + CurrentUser.Email
            );
        }
        else
        {
            Debug.Log("[AuthManager] No active session.");
        }
    }

    // =========================
    // LOGOUT
    // =========================

    public void Logout()
    {
        if (auth == null)
            return;

        auth.SignOut();

        Debug.Log("[AuthManager] Player logged out.");
    }
}
