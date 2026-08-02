namespace DependencyInjectionSample.IOC
{
    public class ClassA
    {
        /*Invertional Control
         * یا کنترل ساخت یک کلاس توسط یک متد دیگر
         * و استفاده از متدهای فکتوری
         */

        public void Print()
        {
            Printer printer = PrintFactory.Create();
            printer.PrintName(nameof(ClassA));
        }
    }
    public class Printer
    {
        public void PrintName(string text)
        {
            Console.WriteLine(text);
        }
    }
    public class PrintFactory//دیزاین پترن
    {
        public static Printer Create()=>new Printer();
    }
}
