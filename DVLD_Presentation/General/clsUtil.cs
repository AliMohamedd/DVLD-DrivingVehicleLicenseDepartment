using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Presentation.General
{
    public class clsUtil
    {
        public static void SetLabelTextCentered(Label label, string text)
        {
            int center = label.Left + label.Width / 2;

            label.Text = text;

            label.Left = center - label.Width / 2;
        }

        public static void ApplyCircularDarkOverlay(PictureBox pictureBox,
            bool removePaint = false, int darkness = 120)
        {
            if (removePaint)
            {
                if (pictureBox.Tag is PaintEventHandler paintHandler)
                {
                    pictureBox.Paint -= paintHandler;
                    pictureBox.Tag = null;
                    pictureBox.Invalidate();
                }

                return;
            }

            if (pictureBox.Tag is PaintEventHandler)
                return;

            PaintEventHandler handler = (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                GraphicsPath circlePath = new GraphicsPath();

                circlePath.AddEllipse(
                    0,
                    0,
                    pictureBox.Width,
                    pictureBox.Height
                );

                Region outsideRegion =
                    new Region(pictureBox.ClientRectangle);

                outsideRegion.Exclude(circlePath);

                SolidBrush brush =
                    new SolidBrush(Color.FromArgb(darkness, Color.Black));

                e.Graphics.FillRegion(
                    brush,
                    outsideRegion
                );
            };

            pictureBox.Tag = handler;

            pictureBox.Paint += handler;

            pictureBox.Invalidate();
        }

        public static System.Drawing.Image CropImageToSquare(System.Drawing.Image originalImage, int size)
        {
            int cropSize = Math.Min(originalImage.Width, originalImage.Height);

            int x = (originalImage.Width - cropSize) / 2;
            int y = (originalImage.Height - cropSize) / 2;

            Bitmap croppedImage = new Bitmap(size, size);

            using (Graphics g = Graphics.FromImage(croppedImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                g.DrawImage(
                    originalImage,
                    new Rectangle(0, 0, size, size),
                    new Rectangle(x, y, cropSize, cropSize),
                    GraphicsUnit.Pixel
                );
            }

            return croppedImage;
        }

        public static string GenerateGUID()
        {

            // Generate a new GUID
            Guid newGuid = Guid.NewGuid();

            // convert the GUID to a string
            return newGuid.ToString();

        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {

            // Check if the folder exists
            if (!Directory.Exists(FolderPath))
            {
                try
                {
                    // If it doesn't exist, create the folder
                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating folder: " + ex.Message);
                    return false;
                }
            }

            return true;

        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            // Full file name. Change your file name   
            string fileName = sourceFile;
            FileInfo fi = new FileInfo(fileName);
            string extn = fi.Extension;
            return GenerateGUID() + extn;
        }

        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            // this funciton will copy the image to the
            // project images foldr after renaming it
            // with GUID with the same extention, then it will update the sourceFileName with the new name.

            string DestinationFolder = clsGlobal.ImagesSourcePath;
            DirectoryInfo directory = new DirectoryInfo(
                      AppDomain.CurrentDomain.BaseDirectory).Parent.Parent;
            string FullDestinationPath = Path.Combine(
               directory.FullName,
               DestinationFolder);

          // DirectoryInfo directory = new DirectoryInfo(
          //          AppDomain.CurrentDomain.BaseDirectory);
          // string imagesPath = Path.Combine(
          // directory.FullName,
          // "DVLD_Presentation",
          // "People_Images"
          // );

            if (!CreateFolderIfDoesNotExist(FullDestinationPath))
            {
                return false;
            }

            string FileName = ReplaceFileNameWithGUID(sourceFile);
            string destinationFile = FullDestinationPath + "\\" + FileName;
            try
            {
                File.Copy(sourceFile, destinationFile, true);

            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            //Return only name of image
            sourceFile = FileName;
            return true;
        }

        public static string LoadImagePath(string fileName)
        {
            string DestinationFolder = clsGlobal.ImagesSourcePath;
            DirectoryInfo directory = new DirectoryInfo(
                      AppDomain.CurrentDomain.BaseDirectory).Parent.Parent;
            string FullDestinationPath = Path.Combine(
               directory.FullName,
               DestinationFolder, fileName);
            return FullDestinationPath;
        }

        public static bool DeletePersonImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return true;

            string DestinationFolder = clsGlobal.ImagesSourcePath;
            DirectoryInfo directory = new DirectoryInfo(
                      AppDomain.CurrentDomain.BaseDirectory).Parent.Parent;
            string FullDestinationPath = Path.Combine(
               directory.FullName,
               DestinationFolder, imagePath);

            try
            {

                File.Delete(FullDestinationPath);
                return true;
            }
            catch (IOException)
            {
                // We could not delete the file.
                //log it later   
                return false;
            }
        }

        public static void DataGridView_Paint(object sender, PaintEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;

            if (dgv == null || dgv.Tag == null)
                return;

            //if (dgv.AllowUserToAddRows)
            //    recordsCount--;

            if (dgv.Rows.Count == 0)
            {

                using (SolidBrush brush = new SolidBrush(Color.LightGray))
                {
                    e.Graphics.FillRectangle(brush, dgv.ClientRectangle);
                }

                using (Pen pen = new Pen(Color.Gray, 2))
                {
                    e.Graphics.DrawRectangle(
                        pen,
                        0,
                        0,
                        dgv.ClientSize.Width,
                        dgv.ClientSize.Height 
                    );
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    dgv.Tag.ToString(),
                    new Font("Segoe UI", 14, FontStyle.Bold),
                    dgv.ClientRectangle,
                    Color.Gray,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter
                );
            }
        }

        private static void _DGVShowEmptyMessage(DataGridView dgv, string message)
        {
            dgv.Tag = message;
            dgv.Refresh();
        }

        private static void _DGVHideEmptyMessage(DataGridView dgv)
        {
            dgv.Tag = null;
            dgv.Refresh();
        }

        public static void IsDataGridViewEmpty(DataGridView dgv, string message)
        {
            if (dgv.Rows.Count > 0)
                _DGVHideEmptyMessage(dgv);
            else
                _DGVShowEmptyMessage(dgv, message);
        }

        private static char GetRandomCharacter(string characters)
        {
            byte[] randomNumber = new byte[1];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            return characters[randomNumber[0] % characters.Length];
        }

        private static void Shuffle(char[] array)
        {
            byte[] randomNumber = new byte[1];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                for (int i = array.Length - 1; i > 0; i--)
                {
                    int max = i + 1;

                    int limit = 256 - (256 % max);

                    do
                    {
                        rng.GetBytes(randomNumber);
                    }
                    while (randomNumber[0] >= limit);

                    int j = randomNumber[0] % max;

                    (array[i], array[j]) = (array[j], array[i]);
                }
            }
        }

        public static string GeneratePassword(int length = 12)
        {
            if (length < 8)
                throw new ArgumentException("Password length must be at least 8.");

            const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string Numbers = "0123456789";
            const string Special = "@$!%*?&";

            const string AllCharacters =
                Lowercase + Uppercase + Numbers + Special;

            char[] password = new char[length];

            // Guarantee at least one character from each category.
            password[0] = GetRandomCharacter(Lowercase);
            password[1] = GetRandomCharacter(Uppercase);
            password[2] = GetRandomCharacter(Numbers);
            password[3] = GetRandomCharacter(Special);

            // Fill the remaining positions.
            for (int i = 4; i < length; i++)
                password[i] = GetRandomCharacter(AllCharacters);

            // Shuffle the password.
            Shuffle(password);

            return new string(password);
        } 
    }
}
