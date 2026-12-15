namespace Blackout.Core
{
    public interface IServiceLocator
    {
        void Register<T>(T service) where T : class;
        void Register<T>(T service, string key) where T : class;
        T Resolve<T>() where T : class;
        T Resolve<T>(string key) where T : class;
        bool TryResolve<T>(out T service) where T : class;
        bool TryResolve<T>(string key, out T service) where T : class;
        void Unregister<T>() where T : class;
        void Unregister<T>(string key) where T : class;
        void Clear();
    }
}