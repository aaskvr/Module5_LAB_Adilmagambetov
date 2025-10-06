
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DesignPatternsDemo
{
    // ================== SINGLETON ==================
    public enum LogLevel { INFO, WARNING, ERROR }

    public class Logger
    {
        private static Logger _instance;
        private static readonly object _lock = new object();
        private LogLevel _currentLevel = LogLevel.INFO;
        private string _logFilePath = "log.txt";

        private Logger() { }

        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new Logger();
                }
            }
            return _instance;
        }

        public void SetLogLevel(LogLevel level) => _currentLevel = level;
        public void SetLogFilePath(string path) => _logFilePath = path;

        public void Log(string message, LogLevel level)
        {
            if (level >= _currentLevel)
            {
                lock (_lock)
                {
                    string logEntry = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} [{level}] {message}";
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                    Console.WriteLine(logEntry);
                }
            }
        }
    }

    // ================== BUILDER ==================
    public class Computer
    {
        public string CPU { get; set; }
        public string RAM { get; set; }
        public string Storage { get; set; }
        public string GPU { get; set; }
        public string OS { get; set; }

        public override string ToString()
        {
            return $"Компьютер: CPU - {CPU}, RAM - {RAM}, Накопитель - {Storage}, GPU - {GPU}, ОС - {OS}";
        }
    }

    public interface IComputerBuilder
    {
        void SetCPU();
        void SetRAM();
        void SetStorage();
        void SetGPU();
        void SetOS();
        Computer GetComputer();
    }

    public class OfficeComputerBuilder : IComputerBuilder
    {
        private Computer _computer = new Computer();

        public void SetCPU() => _computer.CPU = "Intel i3";
        public void SetRAM() => _computer.RAM = "8GB";
        public void SetStorage() => _computer.Storage = "1TB HDD";
        public void SetGPU() => _computer.GPU = "Integrated";
        public void SetOS() => _computer.OS = "Windows 10";

        public Computer GetComputer() => _computer;
    }

    public class GamingComputerBuilder : IComputerBuilder
    {
        private Computer _computer = new Computer();

        public void SetCPU() => _computer.CPU = "Intel i9";
        public void SetRAM() => _computer.RAM = "32GB";
        public void SetStorage() => _computer.Storage = "1TB SSD";
        public void SetGPU() => _computer.GPU = "NVIDIA RTX 3080";
        public void SetOS() => _computer.OS = "Windows 11";

        public Computer GetComputer() => _computer;
    }

    public class ComputerDirector
    {
        private IComputerBuilder _builder;

        public ComputerDirector(IComputerBuilder builder) => _builder = builder;

        public void ConstructComputer()
        {
            _builder.SetCPU();
            _builder.SetRAM();
            _builder.SetStorage();
            _builder.SetGPU();
            _builder.SetOS();
        }

        public Computer GetComputer() => _builder.GetComputer();
    }

    // ================== PROTOTYPE ==================
    public interface IPrototype<T>
    {
        T Clone();
    }

    public class Section : IPrototype<Section>
    {
        public string Title { get; set; }
        public string Text { get; set; }

        public Section(string title, string text)
        {
            Title = title;
            Text = text;
        }

        public Section Clone() => new Section(Title, Text);
        public override string ToString() => $"Раздел: {Title}\n{Text}";
    }

    public class Image : IPrototype<Image>
    {
        public string Url { get; set; }
        public Image(string url) => Url = url;

        public Image Clone() => new Image(Url);
        public override string ToString() => $"Изображение: {Url}";
    }

    public class Document : IPrototype<Document>
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public List<Section> Sections { get; set; } = new List<Section>();
        public List<Image> Images { get; set; } = new List<Image>();

        public Document(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public void AddSection(Section section) => Sections.Add(section);
        public void AddImage(Image image) => Images.Add(image);

        public Document Clone()
        {
            var clone = new Document(Title, Content);
            foreach (var section in Sections)
                clone.AddSection(section.Clone());
            foreach (var image in Images)
                clone.AddImage(image.Clone());
            return clone;
        }

        public override string ToString()
        {
            string sections = string.Join("\n", Sections);
            string images = string.Join("\n", Images);
            return $"Документ: {Title}\n{Content}\n--- Секции ---\n{sections}\n--- Изображения ---\n{images}\n";
        }
    }

    public class DocumentManager
    {
        public Document CreateDocument(Document prototype) => prototype.Clone();
    }

    // ================== MAIN ==================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SINGLETON TEST ===");
            Logger logger = Logger.GetInstance();
            logger.SetLogLevel(LogLevel.INFO);

            Parallel.For(0, 5, i =>
            {
                Logger.GetInstance().Log($"Сообщение из потока {i}", LogLevel.INFO);
            });

            Console.WriteLine("\n=== BUILDER TEST ===");
            IComputerBuilder officeBuilder = new OfficeComputerBuilder();
            ComputerDirector director = new ComputerDirector(officeBuilder);
            director.ConstructComputer();
            Console.WriteLine(director.GetComputer());

            IComputerBuilder gamingBuilder = new GamingComputerBuilder();
            director = new ComputerDirector(gamingBuilder);
            director.ConstructComputer();
            Console.WriteLine(director.GetComputer());

            Console.WriteLine("\n=== PROTOTYPE TEST ===");
            Document doc1 = new Document("Отчет", "Это основной документ");
            doc1.AddSection(new Section("Введение", "Текст введения"));
            doc1.AddImage(new Image("http://example.com/image1.png"));

            DocumentManager manager = new DocumentManager();
            Document doc2 = manager.CreateDocument(doc1);
            doc2.Title = "Отчет (Копия)";
            doc2.Content = "Это измененная копия документа";

            Console.WriteLine(doc1);
            Console.WriteLine(doc2);
        }
    }
}

