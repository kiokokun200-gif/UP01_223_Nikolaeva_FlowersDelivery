using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace UP01_223_Nikolaeva.Model
{
    public partial class Good
    {
        public BitmapImage ImagePathh
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "res");
                string fileName = string.IsNullOrEmpty(ImagePath) || !File.Exists(Path.Combine(folder, ImagePath))
                    ? "noImage.png"
                    : ImagePath;
                string fullPath = Path.Combine(folder, fileName);

                var bitmap = new BitmapImage();
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                bitmap.Freeze();
                return bitmap;
            }
        }
        public int ReviewCount
        {
            get
            {
                return Review.Count; 
            }
            set { }
        }

        public Visibility VisIsAdmin => UserData.CurrentUser.RoleID == 2 ? Visibility.Visible : Visibility.Collapsed;



    }
}
