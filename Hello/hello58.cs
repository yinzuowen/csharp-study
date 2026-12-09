using System.Collections;

namespace HelloWorld
{
    interface IFile
    {
        void Print();
    }

    interface IData
    {
        void Print();

    }

    internal class Service : IFile, IData
    {
        void IFile.Print()
        {
            Console.WriteLine("Service Print From IFile");
        }

        void IData.Print()
        {
            Console.WriteLine("Service Print From IData");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Service service = new Service();
            // service.Print();

            IFile file = service;
            file.Print();

            IData data = service;
            data.Print();
        }
    }
}