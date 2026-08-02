namespace DependencyInjectionSample.DI
{
    public interface IFirstSingleTone
    {
        string GetGuid();
    }
    public class FirstSingleTone:IFirstSingleTone
    {
        private readonly Guid _guid;//برای بررسی طول عمرها ازش استفاده میکنیم
        private readonly ISecondSingleTone _secondSingleTone;//بررسی زنجیره وابستگی
        public FirstSingleTone(ISecondSingleTone secondSingleTone)
        {
            _guid = Guid.NewGuid();
            _secondSingleTone = secondSingleTone;
        }

        public string GetGuid()
        {
            return $"{_guid}.........{_secondSingleTone.GetGuid()}";
        }
    }
    public interface ISecondSingleTone//زنجیره وابستگی
    {
        string GetGuid();
    }
    public class SecondSingleTone:ISecondSingleTone
    {
        private readonly Guid _guid;
        public SecondSingleTone()
        {
            _guid= Guid.NewGuid();
        }
        public string GetGuid()
        {
            return _guid.ToString();
        }
    }
}
