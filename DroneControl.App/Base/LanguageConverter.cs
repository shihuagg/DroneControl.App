using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneControl.App.Base
{
    public static class LanguageConverter
    {
        /// <summary>
        /// 英文转中文
        /// </summary>
        /// <param name="Eng"></param>
        /// <returns></returns>
        public static string English2Chinese(string Eng)
        {
            string chin;
            switch (Eng)
            {
                case "takeoff":
                    chin = "起飞";
                    break;
                case "land":
                    chin = "降落";
                    break;
                case "yaw_left":
                    chin = "向左偏航";
                    break;
                case "yaw_right":
                    chin = "向右偏航";
                    break;
                case "up":
                    chin = "上升";
                    break;
                case "down":
                    chin = "下降";
                    break;
                case "forward":
                    chin = "前进";
                    break;
                case "backward":
                    chin = "后退";
                    break;
                case "left":
                    chin = "左移";
                    break;
                case "right":
                    chin = "右移";
                    break;
                default:
                    chin = "未知指令";
                    break;
            }
            return chin;    
        }
    }
}
