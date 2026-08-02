namespace DependencyInjectionSample.DI
{
    /*
     * برای تعیین طول عمر اشیا 3 متد وجود دارد
     * 1-Transiant
     * 2-Scope
     * 3-SingleTone
     */
    public interface IThreeTransient
    {
        string GetGuid();
    }
    public class ThreeTransient : IThreeTransient
    {
        private readonly Guid _guid;
        public ThreeTransient()
        {
            _guid = Guid.NewGuid();
        }
        public string GetGuid()
        {
            return $"Transieent sample:{_guid}";
        }
    }
}
