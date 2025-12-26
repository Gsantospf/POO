using Poo.ContentContext;
using POO.ContentContext;
using POO.ContentContext.Enums;
using POO.SubscriptionContext;

namespace Poo
{
    class Program
    {
        static void Main(string[] args)
        {
            var articles = new List<Article>();
            articles.Add(new Article("Artigo sobre OOP", "orientacao-objetos"));
            articles.Add(new Article("Artigo sobre C#", "csharp"));
            articles.Add(new Article("Artigo sobre .NET", "dotnet"));

            foreach (var article in articles)
            {
                Console.WriteLine(article.Id);
                Console.WriteLine(article.Title);
                Console.WriteLine(article.Url);
            }

            var courses = new List<Course>();
            var courseOOP = new Course("Fundamentos OOP","fundamentos de OOP");
            var courseCsharp = new Course("Fundamentos C#","fundamentos de Csharp");
            var courseAspNet = new Course("Fundamentos ASP.NET","fundamentos de ASP.NET");
            courses.Add(courseOOP);
            courses.Add(courseCsharp);
            courses.Add(courseAspNet);

            var careers = new List<Career>();
            var careerDotnet = new Career("Especialista .NET", "especialista-dotnet");
            var CareerItem1 = new CareerItem(1, "Comece por aqui", "", null);
            var CareerItem2 = new CareerItem(2, "Aprenda OOP", "", courseCsharp);
            var CareerItem3 = new CareerItem(3, "Aprenda .NET", "", courseAspNet);

            careerDotnet.Items.Add(CareerItem3);
            careerDotnet.Items.Add(CareerItem2);
            careerDotnet.Items.Add(CareerItem1);
            careers.Add(careerDotnet);

            foreach(var Career in careers)
            {
                Console.WriteLine(Career.Title);
                foreach(var item in Career.Items.OrderBy(x=> x.Order))
                {
                    Console.WriteLine($"{item.Order} - {item.Title}");
                    Console.WriteLine(item.Course?.Title);
                    Console.WriteLine(item.Course?.Level);

                    foreach(var notification in item.Notifications)
                    {
                        Console.WriteLine($"{notification.Property} - {notification.Message}");
                    }
                }
            }

            var payPalSubscription = new PayPalSubscription();
            var student = new Student();
            student.CreateSubscription(payPalSubscription);
        }
    }
}
