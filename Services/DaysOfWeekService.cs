using UsingDependencies.Interfaces;
using System.Collections.Generic;

namespace UsingDependencies.Services

{
    public class DaysOfWeekService : INameProviderService
    {
        public IEnumerable<string> GetNames()
        {
            return new List<string>
            {
                "Monday",
                "Tuesday",
                "Wednesday",
                "Thursday",
                "Friday",
                "Saturday",
                "Sunday"
            };
        }
    }
}
