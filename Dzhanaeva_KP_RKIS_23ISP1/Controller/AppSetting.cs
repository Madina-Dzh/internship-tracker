using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Dzhanaeva_KP_RKIS_23ISP1.Controller
{
    class AppSetting
    {
        // Соедниение с БД
        public static string ConnStr
        {
            get
            {
                return "Data Source=dbInternship.db; Version=3";
            }
        }
    }
}
