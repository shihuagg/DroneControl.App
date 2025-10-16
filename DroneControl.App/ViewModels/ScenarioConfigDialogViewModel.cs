using DroneControl.App.Models;
using IService;
using Models;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using DroneControl.App.Base;
using System.IO;
using Newtonsoft.Json.Linq;

namespace DroneControl.App.ViewModels
{
    public class ScenarioConfigDialogViewModel : BindableBase,IDialogAware
    {
        #region 弹窗的相关属性和方法
        public string Title => "无人机仿真验证平台";

        public event Action<IDialogResult> RequestClose;

        private List<FlightLogItemModel> _logList = new List<FlightLogItemModel>();

        public bool CanCloseDialog() => true;

        /// <summary>
        /// 窗口关闭时调用
        /// </summary>
        public void OnDialogClosed() { }

        /// <summary>
        /// 窗口打开时调用
        /// </summary>
        /// <param name="parameters"></param>
        public void OnDialogOpened(IDialogParameters parameters) { }
        #endregion

        // 无人机信息列表
        public List<DroneEntity> droneList {  get; set; } = new List<DroneEntity>(); 
        private DroneEntity _currentDrone;
        public DroneEntity CurrentDrone  // 当前选中的无人机
        {
            get => _currentDrone;
            set => SetProperty(ref _currentDrone, value);
        }

        // 场景信息列表
        public List<SceneEntity> sceneList { get; set; } = new List<SceneEntity>();
        private SceneEntity _currentScene;
        public SceneEntity CurrentScene  // 当前选中的仿真场景
        {
            get => _currentScene;
            set => SetProperty(ref _currentScene, value);
        }

        // 按钮命令
        public ICommand CancelCommand {  get; set; }
        public ICommand ConfirmCommand { get; set; }


        public IDroneService _droneService;
        public ISceneService _sceneService;
        private DispatcherTimer _timer;
        public ScenarioConfigDialogViewModel(IDroneService droneService,ISceneService sceneService)
        {
            _droneService = droneService;
            _sceneService = sceneService;

            CancelCommand = new DelegateCommand(() =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
            });

            ConfirmCommand = new DelegateCommand(() =>
            {
                var parameters = new DialogParameters
                {
                    { "SelectedDrone", CurrentDrone },
                    { "SelectedScene", CurrentScene }
                };

                if(CurrentDrone == null || CurrentScene == null)
                {
                    System.Windows.MessageBox.Show("请确保选择了有效的飞行器和仿真环境！", "提示",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    string modelPath = CurrentDrone.ModelAddress;
                    string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string settingsFilePath = Path.Combine(documentsPath, "AirSim", "settings.json");
                    Settings settingsInstance = Settings.Instance;
                    bool modifyJsonFile = settingsInstance.ModifyJsonFile(settings=>
                    {
                        JObject pawnPaths = new JObject();
                        JObject defaultQuadrotor = new JObject();
                        defaultQuadrotor["PawnBP"] = modelPath;
                        pawnPaths["DefaultQuadrotor"] = defaultQuadrotor;
                        settings["PawnPaths"] = pawnPaths;
                    }, settingsFilePath, _logList);
                    _logList.Add(new FlightLogItemModel()
                    {
                        Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Title = "log",
                        ControlMode = "修改Json文件" + (modifyJsonFile ? "成功" : "失败")
                    });
                    parameters.Add("logInfo", _logList);
                    
                    var result = new DialogResult(ButtonResult.OK, parameters);
                    RequestClose?.Invoke(result);
                }
            });

            this.Refresh();
        }

        /// <summary>
        /// 界面刷新
        /// </summary>
        private void Refresh()
        {
            Result<List<DroneEntity>> droneResult = _droneService.GetAllDrones();
            if (droneResult.State == true)
            {
                droneList = droneResult.Data;
            }

            Result<List<SceneEntity>> sceneResult = _sceneService.GetAllScenes();
            if (sceneResult.State == true)
            {
                sceneList = sceneResult.Data;
            }
        }
    }
}
