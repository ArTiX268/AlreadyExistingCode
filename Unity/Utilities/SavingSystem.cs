using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ArTiX.Utils.FileManagement
{
    public abstract class SavedData
    {
        /// <summary>
        /// Relative to the base save folder defined in the SavingSystem
        /// </summary>
        protected virtual string SubFolderPath
        {
            get => null;
        }

        /// <summary>
        /// Without file extension.
        /// </summary>
        protected virtual string FileName
        {
            get => SavingSystem.SAVING_FILE;
        }

        public void Save()
        {
            SavingSystem.Save(this, SubFolderPath, FileName);
        }

        public void DeleteSave()
        {
            SavingSystem.DeleteSaveFile(FileName, SubFolderPath);
        }
    }

    public static class SavingSystem
    {
        public const string SAVING_FILE = "PlayerData";
        private const string FILE_EXTENSION = ".json";
        private static readonly string SAVING_FOLDER = Application.persistentDataPath + "/Json/";

        static SavingSystem()
        {
            CheckForDirectory(SAVING_FOLDER);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataToSave"></param>
        /// <param name="subFolderPath">Relative to the base save folder defined in the SavingSystem</param>
        /// <param name="fileName">Without file extension</param>
        public static void Save<T>(in T dataToSave, in string subFolderPath = null, in string fileName = SAVING_FILE) where T : SavedData
        {
            if (dataToSave == null) return;

            CheckForDirectory(SAVING_FOLDER + subFolderPath);

            string completePath = GetCompletePath(subFolderPath + fileName);
            if (!File.Exists(completePath))
            {
                FileStream file = File.Create(completePath);
                file.Close();
            }

            StreamWriter writer = new StreamWriter(completePath, false);

            string jsonTxt = JsonUtility.ToJson(dataToSave, true);
            writer.Write(jsonTxt);
            writer.Close();
        }

        public static T LoadData<T>(in string subFolderPath = null, in string fileName = SAVING_FILE) where T : SavedData
        {
            string completePath = GetCompletePath(subFolderPath + fileName);
            if (!File.Exists(completePath)) return null;

            StreamReader reader = File.OpenText(completePath);
            T loadedDatas = JsonUtility.FromJson<T>(reader.ReadToEnd());
            reader.Close();
            return loadedDatas;
        }

        public static List<T> LoadDataList<T>(in string subFolderPath = null) where T : SavedData
        {
            if (!Directory.Exists(SAVING_FOLDER + subFolderPath)) return null;

            List<T> savedDataList = new List<T>();
            StreamReader reader;
            foreach (string filePath in Directory.GetFiles(SAVING_FOLDER + subFolderPath))
            {
                reader = File.OpenText(filePath);
                savedDataList.Add(JsonUtility.FromJson<T>(reader.ReadToEnd()));
                reader.Close();
            }

            return savedDataList;
        }

        public static bool DeleteSaveFile(in string fileName, string subFolderPath = null)
        {
            if (!Directory.Exists(SAVING_FOLDER + subFolderPath)) return false;
            File.Delete(GetCompletePath(subFolderPath + fileName));
            return true;
        }

        private static void CheckForDirectory(string absolutePath)
        {
            if (!Directory.Exists(absolutePath))
                Directory.CreateDirectory(absolutePath);
        }

        private static string GetCompletePath(in string subFolderPathWithName)
            => SAVING_FOLDER + subFolderPathWithName + FILE_EXTENSION;
    }
}