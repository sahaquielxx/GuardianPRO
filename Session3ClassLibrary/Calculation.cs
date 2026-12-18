using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3ClassLibrary
{
    public class Calculation
    {
        public string[] AvailablePeriods(
            TimeSpan[] startTimes,
            int[] durations,
            TimeSpan beginWorkingTime,
            TimeSpan endWorkingTime,
            int consultationTime)
        {
            List<string> result = new List<string>();
            TimeSpan step = TimeSpan.FromMinutes(consultationTime);
            TimeSpan current = beginWorkingTime;

            while (current + step <= endWorkingTime)
            {
                TimeSpan slotEnd = current + step;
                bool isBusy = false;

                for (int i = 0; i < startTimes.Length; i++)
                {
                    TimeSpan busyStart = startTimes[i];
                    TimeSpan busyEnd = busyStart + TimeSpan.FromMinutes(durations[i]);

                    if (current < busyEnd && slotEnd > busyStart)
                    {
                        isBusy = true;
                        current = busyEnd;
                        break;
                    }
                }

                if (!isBusy)
                {
                    result.Add($"{current:hh\\:mm}-{slotEnd:hh\\:mm}");
                    current = slotEnd;
                }
            }

            return result.ToArray();
        }
    }
}