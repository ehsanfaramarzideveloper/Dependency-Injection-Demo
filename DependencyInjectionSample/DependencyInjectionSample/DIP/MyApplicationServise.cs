using Microsoft.AspNetCore.DataProtection.Repositories;
using static DependencyInjectionSample.DIP.MyApplicationServise;

namespace DependencyInjectionSample.DIP
{
    public class MyApplicationServise
    {
        /*ما میدانیم که نباید به کانکریت تایپ ریپازیتوری
         * وابسته باشیم و میدانیم که کانکریت چیزی هست 
         * که بشه ازش نیوگرفت
         * یا بهتر بگیم کلاسهایی که بشه از روشون نیو کرد بهشون میگیم 
         * کانکریت 
         * نکته:ماژول سطح بالا و سطح پایین نباید به هم وابسته باشند 
         * و داشتن قرارداد برای من قابلیت تست رو فراهم میکند 
         * پیچیدگی رو کم میکند 
         * اگر ما به واسطه داشتن و قرار دادن Interface بگیم که تغییرات در کلاس
         * پایینی یا بالایی بر روی کلاس های دیگر تاثیر نمیگذارد یک دیدگاه اشتباهه
         * توجه داشته باشید که با تغییر در جزئیات استفاده کننده باید تغییرات اعمال کند
         * قرار دادن اینترفیس گرچه کار زمانبر و هزینه بری هست 
         * اما برای ما قابلیت تست رو فراهم میکنه که این با ارزشه
         * به این روند و جریان ما میگیم
         * DIP(Dependency Injection Principle)
         */
        public interface IRepository//قراردادی که ماژول ها به هم وابسته نباشند
        {
            void Save();
            void Get();
        }
        public void Handle()//ماژول سطح بالا
        {
            IRepository repo = RepoFactory.GetRepository();
            repo.Get();
        }
    }
    public class Repository : IRepository//ماژول سطح پایین 
    {
        public void Save()
        {

        }
        public string Get()
        {
            return nameof(Repository);
        }

        void IRepository.Get()
        {
            throw new NotImplementedException();
        }
    }
    public class RepoFactory
    {
        public static IRepository GetRepository()
        {
            return new Repository();
        }
}
}
