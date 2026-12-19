using System;
using System.Collections.Generic;

namespace Blackout.Core
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class ServiceLocator : IServiceLocator
    {
        private static readonly Lazy<ServiceLocator> _instance = new(() => new ServiceLocator());
        private readonly Dictionary<Type, object> _services = new();
        private readonly Dictionary<string, object> _keyedServices = new();
        private readonly object _lock = new();

        public static ServiceLocator Instance => _instance.Value;

        private ServiceLocator() { }

        public void Register<T>(T service) where T : class
        {
            if (service == null)
                throw new ArgumentNullException(nameof(service));

            var type = typeof(T);
            lock (_lock)
            {
                if (_services.ContainsKey(type))
                    throw new InvalidOperationException($"Service of type {type.Name} already registered.");
                _services[type] = service;
            }
        }

        public void Register<T>(T service, string key) where T : class
        {
            if (service == null)
                throw new ArgumentNullException(nameof(service));
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            lock (_lock)
            {
                if (_keyedServices.ContainsKey(key))
                    throw new InvalidOperationException($"Service with key '{key}' already registered.");
                _keyedServices[key] = service;
            }
        }

        public T Resolve<T>() where T : class
        {
            var type = typeof(T);
            lock (_lock)
            {
                if (_services.TryGetValue(type, out var service))
                    return (T)service;
            }
            throw new InvalidOperationException($"Service of type {type.Name} not registered.");
        }

        public T Resolve<T>(string key) where T : class
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            lock (_lock)
            {
                if (_keyedServices.TryGetValue(key, out var service))
                    return (T)service;
            }
            throw new InvalidOperationException($"Service with key '{key}' not registered.");
        }

        public bool TryResolve<T>(out T service) where T : class
        {
            var type = typeof(T);
            lock (_lock)
            {
                if (_services.TryGetValue(type, out var s))
                {
                    service = (T)s;
                    return true;
                }
            }
            service = null;
            return false;
        }

        public bool TryResolve<T>(string key, out T service) where T : class
        {
            if (string.IsNullOrEmpty(key))
            {
                service = null;
                return false;
            }

            lock (_lock)
            {
                if (_keyedServices.TryGetValue(key, out var s))
                {
                    service = (T)s;
                    return true;
                }
            }
            service = null;
            return false;
        }

        public void Unregister<T>() where T : class
        {
            var type = typeof(T);
            lock (_lock)
            {
                _services.Remove(type);
            }
        }

        public void Unregister<T>(string key) where T : class
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            lock (_lock)
            {
                _keyedServices.Remove(key);
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _services.Clear();
                _keyedServices.Clear();
            }
        }
    }
}
