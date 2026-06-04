using System;

namespace Mt45ApiNet.MtModel
{
    public class MtTimeConverter
    {
        public static DateTime ConvertToTime(int time)
        {
            var tmpTime = new DateTime(1970, 1, 1);
            return new DateTime(tmpTime.Ticks + time * 0x989680L);
        }

        public static DateTime ConvertToTime(long time)
        {
            var tmpTime = new DateTime(1970, 1, 1);
            return new DateTime(tmpTime.Ticks + time * 0x989680L);
        }

        public static int ConvertToMtTime(DateTime? time)
        {
            var result = 0;
            if (time == null || time == DateTime.MinValue)
                return result;
            var tmpTime = new DateTime(1970, 1, 1);
            result = (int)((time.Value.Ticks - tmpTime.Ticks) / 0x989680L);
            return result;
        }
    }
}
