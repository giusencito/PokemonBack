using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Application.Helper
{
    public class DateTimeHelper
    {
        public DateTime DateTimePst()
        {
            try
            {
                DateTime fServer = DateTime.UtcNow;
                TimeZoneInfo timeLima = TimeZoneInfo.FindSystemTimeZoneById(
                    "SA Pacific Standard Time"
                );
                return fServer = TimeZoneInfo.ConvertTimeFromUtc(fServer, timeLima);
            }
            catch
            {
                return DateTime.Now;
            }
        }
        public string FormatDate(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy HH:mm");
        }
    }
}
