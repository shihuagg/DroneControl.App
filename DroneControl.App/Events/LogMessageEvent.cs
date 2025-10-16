using DroneControl.App.Models;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneControl.App.Events
{
    /// <summary>
    /// 日志传递事件（子界面向主界面发送日志）
    /// </summary>
    public class LogMessageEvent : PubSubEvent<FlightLogItemModel>
    {
        
    }
}
