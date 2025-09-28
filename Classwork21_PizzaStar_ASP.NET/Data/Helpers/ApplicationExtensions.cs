using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Classwork21_PizzaStar_ASP.NET.Data.Helpers
{
    public static class ApplicationExtensions
    {
        public static string GetDescription(this Enum myEnum)
        {
            return myEnum.GetType()
                        .GetMember(myEnum.ToString())
                        .First()
                        .GetCustomAttribute<DisplayAttribute>().Name;
        }
    }

}
