
public abstract class Document
{
    public abstract void Open();
}

    
public class Report : Document
{
    public override void Open()
    {
        Console.WriteLine("Открытие документа: ОТЧЕТ (Report). Анализ данных...");
    }
}

public class Resume : Document
{
    public override void Open()
    {
        Console.WriteLine("Открытие документа: РЕЗЮМЕ (Resume). Просмотр навыков...");
    }
}

public class Letter : Document
{
    public override void Open()
    {
        Console.WriteLine("Открытие документа: ПИСЬМО (Letter). Чтение сообщения...");
    }
}

public class Invoice : Document
{
    public override void Open()
    {
        Console.WriteLine("Открытие документа: СЧЕТ (Invoice). Проверка суммы...");
    }
}

public abstract class DocumentCreator
{
    public abstract Document CreateDocument();

    public void OpenDocument()
    {
        Document doc = CreateDocument();
        doc.Open();
    }
}

public class ReportCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Report();
    }
}

public class ResumeCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Resume();
    }
}

public class LetterCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Letter();
    }
}

public class InvoiceCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Invoice();
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n--- Система управления документами ---");
            Console.WriteLine("Выберите тип документа для создания:");
            Console.WriteLine("1. Отчет (Report)");
            Console.WriteLine("2. Резюме (Resume)");
            Console.WriteLine("3. Письмо (Letter)");
            Console.WriteLine("4. Счет (Invoice)");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            if (choice == "0") break;

            DocumentCreator creator = null;

            switch (choice)
            {
                case "1":
                    creator = new ReportCreator();
                    break;
                case "2":
                    creator = new ResumeCreator();
                    break;
                case "3":
                    creator = new LetterCreator();
                    break;
                case "4":
                    creator = new InvoiceCreator();
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    continue;
            }

            if (creator != null)
            {
                Console.WriteLine("\n--- Обработка ---");

                Document doc = creator.CreateDocument();
                doc.Open();
            }
        }
    }
}