using System;
using Newtonsoft.Json;
using Scripts.Services.Interfaces;
using UnityEngine;

namespace Scripts.Services
{
    public class PersistentService : IPersistentService
    {
        private string SavedData<T>() => 
            "saved_data_" + typeof(T).FullName;

        public T Load<T>() where T : class
        {
            try
            {
                if (PlayerPrefs.HasKey(SavedData<T>()))
                    return JsonConvert.DeserializeObject<T>(PlayerPrefs.GetString(SavedData<T>()));
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load data for type {typeof(T)}: {ex.Message}");
            }
            return null;
        }

        public bool Save<T>(T data) where T : class
        {
            try
            {
                string model = JsonConvert.SerializeObject(data);
                PlayerPrefs.SetString(SavedData<T>(), model);
                PlayerPrefs.Save(); 
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save data for type {typeof(T)}: {ex.Message}");
                return false;
            }
        }

        public void Clear<T>() where T : class
        {
            if (PlayerPrefs.HasKey(SavedData<T>()))
            {
                PlayerPrefs.DeleteKey(SavedData<T>());
                PlayerPrefs.Save();
            }
        }
    }
}