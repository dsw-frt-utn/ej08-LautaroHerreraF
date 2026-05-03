using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal static class Extencion
    {
        public static string ToProductCode(this string code)
        {
            if(string.IsNullOrWhiteSpace(code)) {
                return $"SIN-CODIGO";
            }
            string s= code.Trim();
            s = s.ToUpper();
            return s;
        }
    }
}
