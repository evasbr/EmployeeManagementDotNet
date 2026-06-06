using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeDataManagement.Utils
{
    public static class NationListUtil
    {
        public static List<SelectListItem> GetNationList()
        {
            return CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Select(x => new RegionInfo(x.Name).DisplayName)
                .Distinct()
                .OrderBy(x => x)
                .Select(country => new SelectListItem
                {
                    Value = country,
                    Text = country
                })
                .ToList();

        }
    }
}