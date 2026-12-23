using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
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
    }
}
