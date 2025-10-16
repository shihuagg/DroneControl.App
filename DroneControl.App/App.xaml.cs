using DAL;
using DroneControl.App.Views;
using IDAL;
using IService;
using Prism.Ioc;
using Prism.Unity;
using Service;
using System.Configuration;
using System.Data;
using System.Windows;

namespace DroneControl.App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // 弹窗父窗口
            containerRegistry.RegisterDialogWindow<DialogWindowBase>("DialogWindowBase");

            // 弹窗
            containerRegistry.RegisterDialog<ScenarioConfigDialog>();

            // 注册IDbContext和EFCoreDbContext
            containerRegistry.RegisterSingleton<IDbContext,EFCoreDbContext>();

            // 无人机信息
            containerRegistry.Register<IDroneService, DroneService>();

            // 仿真场景信息
            containerRegistry.Register<ISceneService, SceneService>();
        }
    }

}
