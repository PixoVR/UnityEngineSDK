using System.Collections.Generic;
using System.Linq;

namespace PixoVR.Core
{
    /// <summary>
    /// Unity components communication service
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly HashSet<object> _registeredObjects;

        static ServiceLocator()
        {
            _registeredObjects = new HashSet<object>();
        }

        /// <summary>
        /// Registering a component for further reference to it
        /// </summary>
        /// <param name="obj"></param>
        /// <typeparam name="T"></typeparam>
        public static void Register<T>(T obj) where T : class
        {
            _registeredObjects.Add(obj);
        }
        
        public static void Unregister<T>(T obj) where T : class
        {
            _registeredObjects.Remove(obj);
        }
        
        /// <summary>
        /// Get scene object by component type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T Resolve<T>() where T : class
        {
            var obj = _registeredObjects.SingleOrDefault(x => x is T);
            if (obj != null)
                return obj as T;

            return null;
        }

        public static void UnregisterAll()
        {
            _registeredObjects.Clear();
        }
    }
}