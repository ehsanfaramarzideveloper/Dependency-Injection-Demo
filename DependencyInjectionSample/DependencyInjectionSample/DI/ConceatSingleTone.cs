namespace DependencyInjectionSample.DI
{
    public class ConceatSingleTone//Concreat Injection
    {
        private readonly Guid _guid;
        public ConceatSingleTone()
        {
            _guid = Guid.NewGuid();
        }
        public string GetGuid()
        {
            return _guid.ToString();
        }
    }
}
