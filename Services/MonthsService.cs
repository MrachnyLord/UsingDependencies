using UsingDependencies.Interfaces;
using System.Collections.Generic;

namespace UsingDependencies.Services
{
    public class MonthsService : INameProviderService
    {
        public IEnumerable<string> GetNames()
        {
            return new List<string>
            {
                "January",
                "February",
                "March",
                "April",
                "May",
                "June",
                "July",
                "August",
                "September",
                "October",
                "November",
                "December"
            };
        }
    }
}
