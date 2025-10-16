using DroneControl.App.Base;
using DroneControl.App.Events;
using DroneControl.App.Models;
using Models;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Threading;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Unity;

namespace DroneControl.App.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        #region 当前界面所有的绑定对象

        // 无人机状态信息
        public DroneStateModel DroneState { get; set; } = new DroneStateModel();

        // 日志信息
        public ObservableCollection<FlightLogItemModel> CmdLogList { get; set; } = new ObservableCollection<FlightLogItemModel>();

        // 当前无人机
        private DroneEntity _currentDrone;
        public DroneEntity CurrentDrone
        {
            get => _currentDrone;
            set
            {
                SetProperty(ref _currentDrone, value);
                StartCommand.RaiseCanExecuteChanged();
            }
        }

        // 当前场景
        private SceneEntity _currentScene;
        public SceneEntity CurrentScene
        {
            get => _currentScene;
            set
            {
                SetProperty(ref _currentScene, value);
                StartCommand.RaiseCanExecuteChanged();
            }
        }

        // 飞行时长
        private string _flyingTime = "00:00";
        public string FlyingTime
        {
            get => _flyingTime;
            set
            {
                SetProperty(ref _flyingTime, value);
            }
        } 
        #endregion

        #region 飞行指令
        public ICommand TakeoffCommand { get; }
        public ICommand LandCommand { get; }
        public ICommand MoveForwardCommand { get; }
        public ICommand MoveBackwardCommand { get; }
        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }
        public ICommand MoveUpCommand { get; }
        public ICommand MoveDownCommand { get; }
        public ICommand YawLeftCommand { get; }
        public ICommand YawRightCommand { get; }

        // 开始仿真  结束仿真  需要判断是否满足执行条件
        public DelegateCommand StartCommand { get; }
        public DelegateCommand StopCommand { get; }
        #endregion

        [Dependency]
        public IDialogService dialogService { get; set; }
        public ICommand SernarioConfigCommand
        {
            get => new DelegateCommand(() =>
            {
                dialogService.ShowDialog("ScenarioConfigDialog", null, result =>
                {
                    if (result.Result == ButtonResult.OK)
                    {
                        
                        CurrentDrone = result.Parameters.GetValue<DroneEntity>("SelectedDrone");
                        CurrentScene = result.Parameters.GetValue<SceneEntity>("SelectedScene");
                        List<FlightLogItemModel> logList = result.Parameters.GetValue<List<FlightLogItemModel>>("logInfo");
                        foreach(FlightLogItemModel logInfo in logList)
                        {
                            CmdLogList.Add(logInfo);
                        }
                    }
                }, "DialogWindowBase");
            });
        }


        private DispatcherTimer _timer;
        private DispatcherTimer _timer2;
        public MainWindowViewModel(IDialogService dialogService, IEventAggregator eventAggregator)
        {
            TakeoffCommand = new DelegateCommand<string>(RunPythonScript);
            LandCommand = new DelegateCommand<string>(RunPythonScript);
            MoveForwardCommand = new DelegateCommand<string>(RunPythonScript);
            MoveBackwardCommand = new DelegateCommand<string>(RunPythonScript);
            MoveLeftCommand = new DelegateCommand<string>(RunPythonScript);
            MoveRightCommand = new DelegateCommand<string>(RunPythonScript);
            MoveUpCommand = new DelegateCommand<string>(RunPythonScript);
            MoveDownCommand = new DelegateCommand<string>(RunPythonScript);
            YawLeftCommand = new DelegateCommand<string>(RunPythonScript);
            YawRightCommand = new DelegateCommand<string>(RunPythonScript);

            StartCommand = new DelegateCommand(StartSimulation,CheckStartExecute);
            StopCommand = new DelegateCommand(StopSimulation, CheckStopExecute);

            // 初始化定时器1
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) }; // 每秒刷新一次
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // 初始化定时器2
            _timer2 = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) }; // 每秒刷新一次
            _timer2.Tick += Timer2_Tick;
            _ = RefreshDroneState();
        }


        private async void Timer_Tick(object? sender, EventArgs e)
        {
            await RefreshDroneState();
        }

        private void Timer2_Tick(object? sender, EventArgs e)
        {
            FlyingTime = (DateTime.Now - StartTime).ToString(@"mm\:ss");
        }

        /// <summary>
        /// 无人机飞行控制
        /// </summary>
        /// <param name="str"></param>
        private void RunPythonScript(string str)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                string title;
                title = LanguageConverter.English2Chinese(str);
                if (str == "takeoff")
                {
                    title = "已解锁";
                }
                if (str == "land")
                {
                    title = "已锁定";
                }

                CmdLogList.Add(new FlightLogItemModel()
                {
                    Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Title = title,
                    ControlMode = "键盘/屏幕按钮"
                });
            });


            string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirSimPythonFiles", "simple_ctrl.py");
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "D:/无人机仿真/仿真平台/conda/airsim/python.exe",
                Arguments = $"\"{scriptPath}\" {str}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,  // 捕获错误输出
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(startInfo))
            {
                process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                if (!string.IsNullOrEmpty(error))
                {
                    Debug.WriteLine($"Error: {error}");
                }
                else
                {
                    Debug.WriteLine($"Python script output:\n{output}");
                }
            }
        }


        /// <summary>
        /// 无人机状态获取
        /// </summary>
        /// <returns></returns>
        private async Task RefreshDroneState()
        {
            string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirSimPythonFiles", "GetState.py");
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "D:/无人机仿真/仿真平台/conda/airsim/python.exe",
                Arguments = $"\"{scriptPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,  // 捕获错误输出
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(startInfo))
            {
                await Task.Run(() =>process.WaitForExit());
                string output = process.StandardOutput.ReadToEnd();   // 捕获输出
                string error = process.StandardError.ReadToEnd();
                if (!string.IsNullOrEmpty(error))
                {
                    Debug.WriteLine($"Error: {error}");
                    return;
                }
                else
                {
                    Debug.WriteLine($"Python script output:\n{output}");
                }

                // 在主线程上更新数据
                Application.Current.Dispatcher.Invoke(() =>
                {
                    UpdateDroneState(output);
                });
            }
        }



        /// <summary>
        /// 启动python端程序  将图像保存在本地文件夹
        /// </summary>
        /// <returns></returns>
        private async Task GetCurrentImages()
        {
            string scriptPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirSimPythonFiles", "GetCurrentImages.py");
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "D:/无人机仿真/仿真平台/conda/airsim/python.exe",
                Arguments = $"\"{scriptPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,  // 捕获错误输出
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = System.IO.Path.GetDirectoryName(scriptPath)
            };

            using (Process process = Process.Start(startInfo))
            {
                await Task.Run(() => process.WaitForExit());
            }
        }

        private void LoadLevel(string level)
        {
            string scriptPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirSimPythonFiles", "LoadLevel.py");
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "D:/无人机仿真/仿真平台/conda/airsim/python.exe",
                Arguments = $"\"{scriptPath}\" {level}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,  // 捕获错误输出
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = System.IO.Path.GetDirectoryName(scriptPath)
            };
            using (Process process = Process.Start(startInfo))
            {
                //process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                if (!string.IsNullOrEmpty(error))
                {
                    Debug.WriteLine($"Error: {error}");
                }
                else
                {
                    Debug.WriteLine($"Python script output:\n{output}");
                }
            }
        }


        /// <summary>
        /// 状态数据更新
        /// </summary>
        /// <param name="output"></param>
        private void UpdateDroneState(string output)
        {
            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string dataLine = lines.FirstOrDefault(line => line.StartsWith("Latitude:"));

            var data = dataLine.Split(';');
            foreach (var item in data)
            {
                var parts = item.Split(':');
                if (parts.Length != 2)
                    continue;

                string key = parts[0].Trim();   // 数据键
                string value = parts[1].Trim(); // 数据值

                // 根据键将数据赋值给对应的属性
                switch (key)
                {
                    case "Latitude":
                        DroneState.Latitude = value;
                        break;
                    case "Longitude":
                        DroneState.Longitude = value;
                        break;
                    case "Altitude":
                        double val = double.Parse(value) / 100;
                        val = Math.Round(val, 2);
                        value = val.ToString("F2");
                        DroneState.Altitude = value;
                        break;
                    case "Roll":
                        DroneState.Roll = value;
                        break;
                    case "Yaw":
                        DroneState.Yaw = value;
                        break;
                    case "Pitch":
                        DroneState.Pitch = value;
                        break;
                    case "Total_Speed":
                        DroneState.Speed = value;
                        break;
                }
            }
        }


        private static DateTime StartTime;
        private Process Ueprocess;
        /// <summary>
        /// 开始仿真
        /// </summary>
        private void StartSimulation()
        {
            string ueEditorPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UE/Blocks.exe");
            //string ueEditorPath = @"D:\Project\UEProject\PackageProject\AncientEasternCity\WindowsNoEditor\Test001.exe";
            try
            {
                Ueprocess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = ueEditorPath,
                        UseShellExecute = false,
                        RedirectStandardOutput = false,
                        RedirectStandardError = false,
                        CreateNoWindow = false
                    }
                };

                Ueprocess.Start();
                Thread.Sleep(5000);
                StartTime = DateTime.Now;
                LoadLevel(CurrentScene.MapAddress);
                _timer2.Start();
                _ = GetCurrentImages();
            }
            catch (Exception ex)
            {
                MessageBox.Show("仿真启动失败", ex.Message);
            }
        }

        /// <summary>
        /// 判断是否满足开始仿真的条件
        /// </summary>
        /// <returns></returns>
        private bool CheckStartExecute()
        {
            return CurrentDrone!=null && CurrentScene!=null;
        }

        /// <summary>
        /// 结束仿真
        /// </summary>
        private void StopSimulation()
        {
            if (Ueprocess != null)
            {
                try
                {
                    // 如果进程已经退出，直接返回
                    if (Ueprocess.HasExited)
                    {
                        return;
                    }

                    // 尝试优雅地关闭 UE4 进程
                    Ueprocess.CloseMainWindow();
                    Ueprocess.WaitForExit(5000); // 等待最多 5 秒

                    // 如果 UE4 进程没有响应，强制关闭
                    if (!Ueprocess.HasExited)
                    {
                        Ueprocess.Kill();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("UE4关闭失败", ex.Message);
                }
                finally
                {
                    // 确保释放进程对象
                    Ueprocess.Dispose();
                    Ueprocess = null;
                }
            }
            
        }

        /// <summary>
        /// 判断是否满足结束仿真的条件
        /// </summary>
        /// <returns></returns>
        private bool CheckStopExecute()
        {
            return false;
        }


        
    }
}
        

