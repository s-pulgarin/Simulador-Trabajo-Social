using System;
using System.Collections;
using System.Reflection;

namespace TrabajoSocial.Infrastructure
{
    internal static class ContentNormalizer
    {
        internal static void Normalize(object content)
        {
            if (content == null) return;
            foreach (var field in content.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                var value = field.GetValue(content);
                if (field.FieldType == typeof(string))
                {
                    if (value == null) field.SetValue(content, string.Empty);
                }
                else if (typeof(IList).IsAssignableFrom(field.FieldType))
                {
                    if (value == null)
                    {
                        value = Activator.CreateInstance(field.FieldType);
                        field.SetValue(content, value);
                    }
                    var list = (IList)value;
                    for (var i = 0; i < list.Count; i++)
                    {
                        if (field.FieldType.GetGenericArguments()[0] == typeof(string))
                        {
                            if (list[i] == null) list[i] = string.Empty;
                        }
                        else Normalize(list[i]);
                    }
                }
            }
        }
    }
}
