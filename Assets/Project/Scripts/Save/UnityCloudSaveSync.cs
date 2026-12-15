using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.Core;
using UnityEngine;

public static class UnityCloudSaveSync
{
    private const string SaveKey = "crown_of_ashes_save_v1";
    private static bool writesEnabled;

    public static void EnableWrites()
    {
        writesEnabled = true;
    }

    public static void DisableWrites()
    {
        writesEnabled = false;
    }

    public sealed class LoadResult
    {
        public bool Succeeded;
        public string Json;
    }

    public static async Task<LoadResult> LoadAsync()
    {
        if (!IsReady())
            return new LoadResult { Succeeded = false };

        try
        {
            var data = await CloudSaveService.Instance.Data.Player.LoadAsync(
                new HashSet<string> { SaveKey });

            if (data.TryGetValue(SaveKey, out var item))
                return new LoadResult
                {
                    Succeeded = true,
                    Json = item.Value.GetAs<string>()
                };

            return new LoadResult { Succeeded = true };
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Cloud save could not be loaded: " + exception.Message);
            return new LoadResult { Succeeded = false };
        }
    }

    public static async Task SaveAsync(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || !writesEnabled || !IsReady())
            return;

        try
        {
            var data = new Dictionary<string, object>
            {
                { SaveKey, json }
            };
            await CloudSaveService.Instance.Data.Player.SaveAsync(data);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Cloud save failed; local progress remains saved: " + exception.Message);
        }
    }

    public static async Task<bool> DeleteAsync()
    {
        if (!writesEnabled || !IsReady())
            return false;

        try
        {
            await CloudSaveService.Instance.Data.Player.DeleteAsync(
                SaveKey,
                new Unity.Services.CloudSave.Models.Data.Player.DeleteOptions());
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Cloud save could not be deleted: " + exception.Message);
            return false;
        }
    }

    private static bool IsReady()
    {
        return UnityServices.State == ServicesInitializationState.Initialized &&
               AuthenticationService.Instance.IsSignedIn;
    }
}
