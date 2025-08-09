using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace TodoList.Common.Extensions
{
    public static class ObjectExtension
    {
        public static string ToJSON(this object obj, bool isFormatIndented = false, bool isIgnoreSelfRefLoopDetected = false)
        {
            //return JsonConvert.SerializeObject(obj);

            return JsonConvert.SerializeObject(
                obj,
                isFormatIndented ? Formatting.Indented : Formatting.None,
                // Ignore Self referencing loop detected
                isIgnoreSelfRefLoopDetected ? new JsonSerializerSettings { PreserveReferencesHandling = PreserveReferencesHandling.Objects } : null);
        }
    }
}
