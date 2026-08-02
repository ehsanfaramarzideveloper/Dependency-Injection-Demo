namespace DependencyInjectionSample.DI
{
    public interface IFourScope
    {
        string GetGuid();
    }
    public class FourScope : IFourScope
    {
        private readonly string _guid;
        public FourScope() 
        {
            _guid = Guid.NewGuid().ToString();
        }
        public string GetGuid()
        {
            return $"{_guid}";
        }
    }
}
