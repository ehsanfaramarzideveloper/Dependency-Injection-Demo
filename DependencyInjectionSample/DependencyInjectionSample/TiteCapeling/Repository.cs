namespace DependencyInjectionSample.TiteCapeling
{
    public class Person
    {
        /*متدها و کلاسهایی که در پایین تعریف کردیم جوری در هم آمیخته شدند
         * که اگر خطایی رخ بده واقعا پیدا کردنش سخته برای این کار 
         * بهتره که از اینترفیس استفاده کنیم که در عین ساختارمند کردن
         * کدها از چسبندگی جلوگیری کنیم 
         */
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public interface IPersonRepository
    {
        void Add(Person person);
    }

    public class PersonRepository : IPersonRepository//از روی این کلاس یک اینترفیس استخراج کردیم 
    {
        public void Add(Person person)
        {
            //Code to add person to the database SQLServer
        }
    }
    public class CreatPersonHandler
    {
        public void Handler(string firstName,string lastName)
        {
            Person person = new Person()
            {
                FirstName = firstName,
                LastName = lastName
            };
            /*در متد آی پرسن ریپازیتوری هنوز به کانکریت تایپمون وابستگی دارد 
             * برای حل این موضوع میشه از الگوی فکتوری استفاده میکنیم 
             */
            IPersonRepository repository = PersonRepositoryFactory.Create();
            repository.Add(person);
        }
    }
    public class PersonRepositoryFactory
    {
        public static PersonRepository Create()
        {
            return new PersonRepository();
        }
    }
    /*روش بالا دارای پیچیدگی هایی هست و باید دنبال روش ساده تری 
     * باشیم در زمان توسعه و نگداری برای ما بهتر باشد
     */
}
