using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Timers;
using System.Diagnostics;
using DroneControl.App.ViewModels;
using System.Threading.Tasks;
using DroneControl.App.Base;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace DroneControl.App.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private System.Timers.Timer timer;
        private System.Timers.Timer folderCleanupTimer;
        private CurrentWindowState _currentWindowState = CurrentWindowState.Normal;

        public MainWindow()
        {
            InitializeComponent();

            // 获取摄像头实时画面
            timer = new System.Timers.Timer(100); // 每200ms刷新一次
            timer.Elapsed += Timer_Elapsed;
            timer.Start();

            // 启动python端程序
            //_ = GetCurrentImages();

            // 每隔15秒清空指定文件夹
            folderCleanupTimer = new System.Timers.Timer(10000); // 10秒
            folderCleanupTimer.Elapsed += FolderCleanupTimer_Elapsed;
            folderCleanupTimer.Start();

            // 获取UE4第三人称画面
            //GetThirdPersonView();
        }


        #region 获取摄像头实时画面

        CancellationTokenSource cts = new CancellationTokenSource();
        List<Task> tasks = new List<Task>();  // 存放所有线程

        ///// <summary>
        ///// 启动python端程序  将图像保存在本地文件夹
        ///// </summary>
        ///// <returns></returns>
        //private async Task GetCurrentImages()
        //{
        //    string scriptPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirSimPythonFiles", "GetCurrentImages.py");
        //    ProcessStartInfo startInfo = new ProcessStartInfo
        //    {
        //        FileName = "C:/Users/31603/anaconda3/envs/airsim/python.exe",
        //        Arguments = $"\"{scriptPath}\"",
        //        RedirectStandardOutput = true,
        //        RedirectStandardError = true,  // 捕获错误输出
        //        UseShellExecute = false,
        //        CreateNoWindow = true,
        //        WorkingDirectory = System.IO.Path.GetDirectoryName(scriptPath)
        //    };

        //    using (Process process = Process.Start(startInfo))
        //    {
        //        await Task.Run(() =>process.WaitForExit());
        //    }
        //}

        /// <summary>
        /// 每200ms从文件夹中读取画面显示在界面中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (cts.IsCancellationRequested)
            {
                // 如果取消令牌被触发，停止定时器
                timer.Stop();
                return;
            }

            Dispatcher.Invoke(() =>
            {
                UpdateRGBImage();
                UpdateSegmentImage();
                UpdateThirdPersonImage();
            });
        }

        /// <summary>
        /// 每10s清空图片文件夹
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FolderCleanupTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            CleanupImageFolder();
        }

        /// <summary>
        /// 清空图像文件夹
        /// </summary>
        private void CleanupImageFolder()
        {
            // 清空RGB图像文件夹
            string imagesFolderPath = "./AirSimPythonFiles/images";
            if (Directory.Exists(imagesFolderPath))
            {
                foreach (var file in Directory.GetFiles(imagesFolderPath))
                {
                    //File.Delete(file);
                    try
                    {
                        File.Delete(file);
                    }
                    catch(IOException)
                    {
                        Debug.WriteLine($"文件 {file} 被占用，暂不删除");
                    }
                }
            }

            // 清空语义分割图像文件夹
            string segmentationFolderPath = "./AirSimPythonFiles/segmentationimages";
            if (Directory.Exists(segmentationFolderPath))
            {
                foreach (var file in Directory.GetFiles(segmentationFolderPath))
                {
                    //File.Delete(file);
                    try
                    {
                        File.Delete(file);
                    }
                    catch (IOException)
                    {
                        Debug.WriteLine($"文件 {file} 被占用，暂不删除");
                    }
                }
            }

            // 清空第三人称视角图像文件夹
            string thirdPersonFolderPath = "./AirSimPythonFiles/thirdpersonimages";
            if (Directory.Exists(thirdPersonFolderPath))
            {
                foreach (var file in Directory.GetFiles(thirdPersonFolderPath))
                {
                    //File.Delete(file);
                    try
                    {
                        File.Delete(file);
                    }
                    catch (IOException)
                    {
                        Debug.WriteLine($"文件 {file} 被占用，暂不删除");
                    }
                }
            }
        }

        /// <summary>
        /// 实时更新RGB图像和灰度图像
        /// </summary>
        private void UpdateRGBImage()
        {
            string folderPath = "./AirSimPythonFiles/images";

            // RGB图像和灰度图像
            string[] files = Directory.GetFiles(folderPath, "*.png");
            if (files.Length > 0)
            {
                string latestFile = files.OrderByDescending(f => File.GetLastWriteTimeUtc(f)).First();

                if (IsFileReady(latestFile))  // 检查文件是否可用
                {
                    var bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(latestFile, UriKind.RelativeOrAbsolute);
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad; // 禁用缓存
                    bitmapImage.EndInit();

                    // 强制刷新图像控件
                    CurrentImage.Source = null;

                    // RGB图像显示
                    CurrentImage.Source = bitmapImage;


                    // 灰度图显示
                    var grayscaleBitmap = ConvertToGrayscale(bitmapImage);
                    DepthImage.Source = grayscaleBitmap;
                }
            }
        }

        /// <summary>
        /// 灰度图生成
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        private WriteableBitmap ConvertToGrayscale(BitmapImage source)
        {
            var grayscaleBitmap = new WriteableBitmap(
                source.PixelWidth,
                source.PixelHeight,
                source.DpiX,
                source.DpiY,
                PixelFormats.Gray8,
                null);

            var sourcePixels = new byte[source.PixelWidth * source.PixelHeight * 4];
            source.CopyPixels(sourcePixels, source.PixelWidth * 4, 0);

            var grayscalePixels = new byte[source.PixelWidth * source.PixelHeight];
            for (int i = 0; i < sourcePixels.Length; i += 4)
            {
                byte r = sourcePixels[i];
                byte g = sourcePixels[i + 1];
                byte b = sourcePixels[i + 2];
                byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);
                grayscalePixels[i / 4] = gray;
            }

            grayscaleBitmap.WritePixels(
                new Int32Rect(0, 0, source.PixelWidth, source.PixelHeight),
                grayscalePixels,
                source.PixelWidth,
                0);

            return grayscaleBitmap;
        }

        /// <summary>
        /// 实时更新语义分割图像
        /// </summary>
        private void UpdateSegmentImage()
        {
            string folderPath = "./AirSimPythonFiles/segmentationimages";
            string[] segmentationFiles = Directory.GetFiles(folderPath, "*.png");
            if (segmentationFiles.Length > 0)
            {
                string latestSegmentationFile = segmentationFiles.OrderByDescending(f => File.GetLastWriteTimeUtc(f)).First();
                if (IsFileReady(latestSegmentationFile))  // 检查文件是否可用
                {
                    var segmentationBitmapImage = new BitmapImage();
                    segmentationBitmapImage.BeginInit();
                    segmentationBitmapImage.UriSource = new Uri(latestSegmentationFile, UriKind.RelativeOrAbsolute);
                    segmentationBitmapImage.CacheOption = BitmapCacheOption.OnLoad; // 禁用缓存
                    segmentationBitmapImage.EndInit();

                    // 强制刷新语义分割图像控件
                    SegmentImage.Source = null;
                    SegmentImage.Source = segmentationBitmapImage;
                }
            }
        }

        /// <summary>
        /// 实时第三人称视角图像
        /// </summary>
        private void UpdateThirdPersonImage()
        {
            string folderPath = "./AirSimPythonFiles/thirdpersonimages";
            string[] thirdPersonFiles = Directory.GetFiles(folderPath, "*.png");
            if(thirdPersonFiles.Length > 0)
            {
                string latestthirdPersonFile = thirdPersonFiles.OrderByDescending(f => File.GetLastWriteTimeUtc(f)).First();
                if (IsFileReady(latestthirdPersonFile))  // 检查文件是否可用
                {
                    var BitmapImage = new BitmapImage();
                    BitmapImage.BeginInit();
                    BitmapImage.UriSource = new Uri(latestthirdPersonFile, UriKind.RelativeOrAbsolute);
                    BitmapImage.CacheOption = BitmapCacheOption.OnLoad; // 禁用缓存
                    BitmapImage.EndInit();

                    // 强制刷新第三人称视角图像控件
                    ThirdPersonImage.Source = null;
                    ThirdPersonImage.Source = BitmapImage;
                }
            }
        }

        /// <summary>
        /// 检查文件是否可用
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private bool IsFileReady(string filePath)
        {
            try
            {
                using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
                return true;
            }
            catch (IOException)
            {
                return false;
            }
        }

        #endregion

        /// <summary>
        /// 关闭窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 最小化窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnMinSize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        /// <summary>
        /// 改变窗口状态（正常--->最大化  最大化--->正常）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnMaxSize_Click(object sender, RoutedEventArgs e)
        {
            if(_currentWindowState == CurrentWindowState.Normal)
            {
                this.WindowState = WindowState.Maximized;
                _currentWindowState = CurrentWindowState.MaxSize;

                BtnMaxSize.Content = "\ue53d";
                ScrollLeft.MaxHeight = 700;
                ScrollLeft.VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto;
                ScrollRight.MaxHeight = 730;

            }

            else if(_currentWindowState == CurrentWindowState.MaxSize)
            {
                this.WindowState = WindowState.Normal;
                _currentWindowState = CurrentWindowState.Normal;

                BtnMaxSize.Content = "\ue53b";
                ScrollLeft.MaxHeight = 500;
                ScrollRight.MaxHeight = 530; 
            }
        }
    
        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();
            folderCleanupTimer.Stop();
            cts.Cancel();

            // 清空图像文件夹
            CleanupImageFolder();
        }
    }
            
}
