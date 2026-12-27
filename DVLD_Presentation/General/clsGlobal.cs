using DVLD_Business;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DVLD_Presentation.General
{
    public class clsGlobal
    {
        // Paths.
        public static readonly string ImagesSourcePath = "People_Images";
        public static readonly string InitialChooseImagePath = "D:\\0.Images";
        public static readonly string CredentialFilePath = "Credentials.txt";

        // Application.
        public static clsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {
            try
            {
                //gets the current project's directory
                DirectoryInfo directory = new DirectoryInfo(
                      AppDomain.CurrentDomain.BaseDirectory).Parent.Parent;

                // Path for the file that contains the credential.
                string filePath = Path.Combine(
                   directory.FullName,
                   CredentialFilePath);

                //incase the username is empty, delete the file
                if (Username == "" && File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                // concatonate username and passwrod with seperator.
                string dataToSave = Username + "#//#" + Password;

                // Create a StreamWriter to write to the file
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Write the data to the file
                    writer.WriteLine(dataToSave);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                //gets the current project's directory
                DirectoryInfo directory = new DirectoryInfo(
                      AppDomain.CurrentDomain.BaseDirectory).Parent.Parent;

                // Path for the file that contains the credential.
                string filePath = Path.Combine(
                   directory.FullName,
                   CredentialFilePath);

                // Check if the file exists before attempting to read it
                if (File.Exists(filePath))
                {
                    // Create a StreamReader to read from the file
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        // Read data line by line until the end of the file
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            Console.WriteLine(line); // Output each line of data to the console
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                            Username = result[0];
                            Password = result[1];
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
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }
    }
}
