using System.Reflection;

namespace ingot.Core.Common.Internal;

/// <summary>
/// Resolves trait attributes through interfaces, public implementations and explicit implementations
/// </summary>
public static class ReflectionHelper
{
    /// <summary>
    /// Finds one attribute on a trait property implementation
    /// </summary>
    /// <typeparam name="T">Attribute type to find</typeparam>
    /// <param name="interfaceProperty">Property declared on the trait interface</param>
    /// <param name="iface">Trait interface</param>
    /// <param name="concreteType">Content type implementing the trait</param>
    public static T? GetAttribute<T>(PropertyInfo interfaceProperty, Type iface, Type concreteType) where T : Attribute
    {
        if (interfaceProperty.GetCustomAttribute<T>(inherit: true) is not null)
            return interfaceProperty.GetCustomAttribute<T>(inherit: true);

        // implicit public implementation with the same name
        PropertyInfo? publicImpl = concreteType.GetProperty(
            interfaceProperty.Name,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (publicImpl is null)
        {
            // walk base types for public implementations
            for (Type? t = concreteType; t is not null && t != typeof(object); t = t.BaseType)
            {
                publicImpl = t.GetProperty(
                    interfaceProperty.Name,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (publicImpl is not null)
                    break;
            }
        }

        if (publicImpl?.GetCustomAttribute<T>(inherit: true) is not null)
            return publicImpl?.GetCustomAttribute<T>(inherit: true);

        // explicit interface implementation: map interface getter -> target method, then its declaring property
        if (!iface.IsInterface || !iface.IsAssignableFrom(concreteType))
            return null;

        InterfaceMapping map = concreteType.GetInterfaceMap(iface);
        MethodInfo? interfaceGetter = interfaceProperty.GetGetMethod();
        if (interfaceGetter is null)
            return null;

        for (int i = 0; i < map.InterfaceMethods.Length; i++)
        {
            if (map.InterfaceMethods[i] != interfaceGetter)
                continue;

            MethodInfo target = map.TargetMethods[i];
            if (target.GetCustomAttribute<T>(inherit: true) is not null)
                return target.GetCustomAttribute<T>(inherit: true);

            // attributes on the explicit property itself (via accessor metadata token / declaring type scan)
            foreach (PropertyInfo prop in target.DeclaringType!.GetProperties(
                         BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (prop.GetGetMethod(nonPublic: true) == target
                    && prop.GetCustomAttribute<T>(inherit: true) is not null)
                    return prop.GetCustomAttribute<T>(inherit: true);
            }

            break;
        }

        return null;
    }
    
    /// <summary>
    /// Finds all attributes of a type on a trait property implementation
    /// </summary>
    /// <typeparam name="T">Attribute type to find</typeparam>
    /// <param name="interfaceProperty">Property declared on the trait interface</param>
    /// <param name="iface">Trait interface</param>
    /// <param name="concreteType">Content type implementing the trait</param>
    public static T[]? GetAttributes<T>(PropertyInfo interfaceProperty, Type iface, Type concreteType) where T : Attribute
    {
        if (interfaceProperty.GetCustomAttributes<T>(inherit: true).Any())
            return interfaceProperty.GetCustomAttributes<T>(inherit: true).ToArray();

        // implicit public implementation with the same name
        PropertyInfo? publicImpl = concreteType.GetProperty(
            interfaceProperty.Name,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (publicImpl is null)
        {
            // walk base types for public implementations
            for (Type? t = concreteType; t is not null && t != typeof(object); t = t.BaseType)
            {
                publicImpl = t.GetProperty(
                    interfaceProperty.Name,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (publicImpl is not null)
                    break;
            }
        }

        if (publicImpl?.GetCustomAttributes<T>(inherit: true) is not null && (publicImpl?.GetCustomAttributes<T>(inherit: true)!).Any())
            return publicImpl?.GetCustomAttributes<T>(inherit: true).ToArray();

        // explicit interface implementation: map interface getter -> target method, then its declaring property
        if (!iface.IsInterface || !iface.IsAssignableFrom(concreteType))
            return null;

        InterfaceMapping map = concreteType.GetInterfaceMap(iface);
        MethodInfo? interfaceGetter = interfaceProperty.GetGetMethod();
        if (interfaceGetter is null)
            return null;

        for (int i = 0; i < map.InterfaceMethods.Length; i++)
        {
            if (map.InterfaceMethods[i] != interfaceGetter)
                continue;

            MethodInfo target = map.TargetMethods[i];
            if (target.GetCustomAttributes<T>(inherit: true).Any())
                return target.GetCustomAttributes<T>(inherit: true).ToArray();

            // attributes on the explicit property itself (via accessor metadata token / declaring type scan)
            foreach (PropertyInfo prop in target.DeclaringType!.GetProperties(
                         BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (prop.GetGetMethod(nonPublic: true) == target
                    && prop.GetCustomAttributes<T>(inherit: true).Any())
                    return prop.GetCustomAttributes<T>(inherit: true).ToArray();
            }

            break;
        }

        return null;
    }
}