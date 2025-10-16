using DroneControl.App.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace DroneControl.App.Base
{
    
    public class Settings
    {
        private static readonly Lazy<Settings> _instance = new Lazy<Settings>(() => new Settings());
        private Settings() { }

        public static Settings Instance => _instance.Value;

        public JObject ReadSettings(string filePath, List<FlightLogItemModel> logInfo)
        {
            try
            {
                if(!File.Exists(filePath))
                {
                    throw new FileNotFoundException("settings.json 文件不存在");
                }
                var json = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
                return JObject.Parse(json);
            }
            catch (Exception ex)
            {
                logInfo.Add(new FlightLogItemModel()
                {
                    Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Title = "log",
                    ControlMode = ex.Message

                });
                return null;
            }
        }

        public bool ModifyJsonFile(Action<JObject> modifyAction, string filePath, List<FlightLogItemModel> logInfo)
        {
            JObject settings = ReadSettings(filePath, logInfo);
            if(settings == null)
            {
                logInfo.Add(new FlightLogItemModel()
                {
                    Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Title = "log",
                    ControlMode = "无法读取配置文件"
                });
                return false;
            }

            modifyAction(settings);
            string updatedJson = settings.ToString(Formatting.Indented);
            File.WriteAllText(filePath, updatedJson, System.Text.Encoding.UTF8);

            return true;
        }



    }
}
