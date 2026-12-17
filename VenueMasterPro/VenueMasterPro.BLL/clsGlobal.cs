using System;
using System.IO;
using VenueMasterPro.DAL;

namespace VenueMasterPro.BLL
{
    public static class clsGlobal
    {
        private static string _GetCredentialsFilePath()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            return Path.Combine(currentDirectory, "data.txt");
        }

        public static bool RememberUsernameAndPassword(string Username, string Password, bool rememberMe)
        {
            try
            {
                string filePath = _GetCredentialsFilePath();

                // إذا لم يختر المستخدم "تذكرني" -> احذف الملف إن وجد واخرج
                if (!rememberMe || string.IsNullOrWhiteSpace(Username))
                {
                    if (File.Exists(filePath))
                        File.Delete(filePath);

                    return true;
                }

                string dataToSave = $"{Username.Trim()}#//#{Password ?? string.Empty}";

                using (StreamWriter writer = new StreamWriter(filePath, false))
                {
                    writer.Write(dataToSave);
                }

                return true;
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(RememberUsernameAndPassword));
                return false;
            }
        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            try
            {
                string filePath = _GetCredentialsFilePath();

                if (File.Exists(filePath))
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);
                            if (result.Length >= 2)
                            {
                                Username = result[0];
                                Password = result[1];
                            }
                        }
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(GetStoredCredential));
                return false;
            }
        }
    }
}