using System;
using System.Collections.Generic;
using System.Threading;

namespace Lab6_Patterns
{
    // ==========================================
    // ОБЩИЙ ИНТЕРФЕЙС ДЛЯ ОТРИСОВКИ
    // ==========================================
    public interface IDrawable
    {
        void Draw();
    }

    // ==========================================
    // ЭТАП 1. ПАТТЕРН «ПРИСПОСОБЛЕНЕЦ» (FLYWEIGHT)
    // ==========================================
    // Внутреннее состояние (общее, неизменяемое): символ, шрифт, размер шрифта.
    // Внешнее состояние (уникальное для контекста): координаты X и Y.
    public class Character
    {
        private char _symbol;
        private string _font;
        private int _fontSize;

        public Character(char symbol, string font, int fontSize)
        {
            _symbol = symbol;
            _font = font;
            _fontSize = fontSize;
        }

        public void Display(int positionX, int positionY)
        {
            Console.WriteLine($"Символ '{_symbol}' [Шрифт: {_font}, Размер: {_fontSize}] в координатах ({positionX}, {positionY})");
        }
    }

    public class CharacterFactory
    {
        private Dictionary<string, Character> _characters = new();

        public Character GetCharacter(char symbol, string font, int fontSize)
        {
            // Формируем уникальный ключ для поиска в пуле
            string key = $"{symbol}_{font}_{fontSize}";

            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(symbol, font, fontSize);
                Console.WriteLine($"Creating new character: {key}");
            }
            return _characters[key];
        }

        public int GetCount() => _characters.Count;
    }


    // ==========================================
    // ЭТАП 2. ПАТТЕРН «ЗАМЕСТИТЕЛЬ» (PROXY)
    // ==========================================
    public interface IImage : IDrawable
    {
        int GetWidth();
        int GetHeight();
    }

    // Реальный "тяжелый" объект
    public class HighResolutionImage : IImage
    {
        private string _filename;
        private int _width;
        private int _height;

        public HighResolutionImage(string filename)
        {
            _filename = filename;
            Console.Write($"Загрузка {_filename}... ");
            LoadFromDisk();
        }

        private void LoadFromDisk()
        {
            // Имитация долгой загрузки
            Thread.Sleep(1000);
            _width = 1920;
            _height = 1080;
            Console.WriteLine($"загружено ({_width}x{_height})");
        }

        public void Draw()
        {
            Console.Write($"Отрисовка изображения {_filename}");
        }

        public int GetWidth() => _width;
        public int GetHeight() => _height;
    }

    // Заместитель (Proxy) для отложенной загрузки
    public class ImageProxy : IImage
    {
        private string _filename;
        private HighResolutionImage _realImage;

        public ImageProxy(string filename)
        {
            _filename = filename;
            Console.WriteLine($"Создан proxy для {_filename}");
        }

        private void EnsureLoaded()
        {
            // Ленивая инициализация: загружаем картинку только при первом реальном обращении
            if (_realImage == null)
            {
                _realImage = new HighResolutionImage(_filename);
            }
        }

        public void Draw()
        {
            EnsureLoaded();
            _realImage.Draw();
        }

        public int GetWidth()
        {
            EnsureLoaded();
            return _realImage.GetWidth();
        }

        public int GetHeight()
        {
            EnsureLoaded();
            return _realImage.GetHeight();
        }
    }


    // ==========================================
    // ЭТАП 3. ПАТТЕРН «МОСТ» (BRIDGE)
    // ==========================================
    public interface IRenderingEngine
    {
        void BeginRender();
        void EndRender();
        void RenderRectangle(float x, float y, float width, float height);
        void RenderEllipse(float x, float y, float radiusX, float radiusY);
        void RenderLine(float x1, float y1, float x2, float y2);
    }

    // Реализация 1: Экранный рендеринг
    public class ScreenRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("[Screen] Начало рендеринга");
        public void EndRender() => Console.WriteLine("[Screen] Конец рендеринга");

        public void RenderRectangle(float x, float y, float width, float height) =>
            Console.Write($"[Screen] Прямоугольник ({x},{y}) размер {width}x{height}");

        public void RenderEllipse(float x, float y, float radiusX, float radiusY) =>
            Console.Write($"[Screen] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");

        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.Write($"[Screen] Линия от ({x1},{y1}) до ({x2},{y2})");
    }

    // Реализация 2: Печатный рендеринг
    public class PrintRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("[Print] Начало рендеринга на печать");
        public void EndRender() => Console.WriteLine("[Print] Конец рендеринга на печать");

        public void RenderRectangle(float x, float y, float width, float height) =>
            Console.Write($"[Print] Прямоугольник ({x},{y}) размер {width}x{height}");

        public void RenderEllipse(float x, float y, float radiusX, float radiusY) =>
            Console.Write($"[Print] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");

        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.Write($"[Print] Линия от ({x1},{y1}) до ({x2},{y2})");
    }

    // Абстракция геометрической фигуры
    public abstract class GraphicObject : IDrawable
    {
        protected IRenderingEngine _engine;

        public GraphicObject(IRenderingEngine engine)
        {
            _engine = engine;
        }

        public abstract void Draw();
        public abstract void Move(float dx, float dy);
    }

    // Уточненные абстракции
    public class Rectangle : GraphicObject
    {
        private float _x, _y, _width, _height;

        public Rectangle(IRenderingEngine engine, float x, float y, float width, float height) : base(engine)
        {
            _x = x; _y = y; _width = width; _height = height;
        }

        public override void Draw() => _engine.RenderRectangle(_x, _y, _width, _height);

        public override void Move(float dx, float dy) { _x += dx; _y += dy; }
    }

    public class Ellipse : GraphicObject
    {
        private float _x, _y, _radiusX, _radiusY;

        public Ellipse(IRenderingEngine engine, float x, float y, float radiusX, float radiusY) : base(engine)
        {
            _x = x; _y = y; _radiusX = radiusX; _radiusY = radiusY;
        }

        public override void Draw() => _engine.RenderEllipse(_x, _y, _radiusX, _radiusY);

        public override void Move(float dx, float dy) { _x += dx; _y += dy; }
    }

    public class Line : GraphicObject
    {
        private float _x1, _y1, _x2, _y2;

        public Line(IRenderingEngine engine, float x1, float y1, float x2, float y2) : base(engine)
        {
            _x1 = x1; _y1 = y1; _x2 = x2; _y2 = y2;
        }

        public override void Draw() => _engine.RenderLine(_x1, _y1, _x2, _y2);

        public override void Move(float dx, float dy) { _x1 += dx; _y1 += dy; _x2 += dx; _y2 += dy; }
    }


    // ==========================================
    // ЭТАП 4. ПАТТЕРН «ДЕКОРАТОР» (DECORATOR)
    // ==========================================
    public abstract class DrawableDecorator : IDrawable
    {
        protected IDrawable _wrappee;

        public DrawableDecorator(IDrawable wrappee)
        {
            _wrappee = wrappee;
        }

        public virtual void Draw()
        {
            _wrappee.Draw();
        }
    }

    // Декоратор рамки
    public class BorderDecorator : DrawableDecorator
    {
        private int _borderWidth;

        public BorderDecorator(IDrawable wrappee, int borderWidth) : base(wrappee)
        {
            _borderWidth = borderWidth;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Рамка толщиной {_borderWidth}]");
        }
    }

    // Декоратор тени
    public class ShadowDecorator : DrawableDecorator
    {
        private int _shiftX;
        private int _shiftY;

        public ShadowDecorator(IDrawable wrappee, int shiftX, int shiftY) : base(wrappee)
        {
            _shiftX = shiftX;
            _shiftY = shiftY;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Тень со смещением ({_shiftX},{_shiftY})]");
        }
    }

    // Декоратор прозрачности
    public class TransparencyDecorator : DrawableDecorator
    {
        private float _opacity; // Значение от 0.0 до 1.0

        public TransparencyDecorator(IDrawable wrappee, float opacity) : base(wrappee)
        {
            _opacity = opacity;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Прозрачность {(_opacity * 100):0}%]");
        }
    }


    // ==========================================
    // ВСПЕМОГАТЕЛЬНЫЕ КЛАССЫ: СТРАНИЦА И ДОКУМЕНТ
    // ==========================================
    public class Page
    {
        private List<IDrawable> _drawables = new List<IDrawable>();

        public void Add(IDrawable drawable)
        {
            _drawables.Add(drawable);
        }

        public void Render()
        {
            foreach (var d in _drawables)
            {
                d.Draw();
                Console.WriteLine(); // перенос строки после отрисовки объекта со всеми декораторами
            }
        }
    }

    public class Document
    {
        private List<Page> _pages = new List<Page>();
        private IRenderingEngine _engine;

        public Document(IRenderingEngine engine)
        {
            _engine = engine;
        }

        public Page CreatePage()
        {
            var page = new Page();
            _pages.Add(page);
            return page;
        }

        public void RenderAll()
        {
            _engine.BeginRender();
            for (int i = 0; i < _pages.Count; i++)
            {
                Console.WriteLine($"\n--- Страница {i + 1} ---");
                _pages[i].Render();
            }
            _engine.EndRender();
        }
    }


    // ==========================================
    // ТОЧКА ВХОДА (КЛИЕНТСКИЙ КОД)
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --- 1. ТЕСТИРОВАНИЕ FLYWEIGHT (ОТДЕЛЬНО) ---
            Console.WriteLine("=== 1. ДЕМОНСТРАЦИЯ FLYWEIGHT ===");
            CharacterFactory flyweightFactory = new CharacterFactory();

            // Пытаемся создать 5 символов 'A' с одинаковым шрифтом, но в разных координатах.
            // Физически в памяти создастся только 1 объект 'A', остальные будут использовать ссылку на него.
            string textToRender = "AAAAA";
            for (int i = 0; i < textToRender.Length; i++)
            {
                Character ch = flyweightFactory.GetCharacter(textToRender[i], "Times New Roman", 14);
                ch.Display(i * 15, 100);
            }
            Console.WriteLine($"Уникальных объектов в пуле фабрики: {flyweightFactory.GetCount()}\n");


            // --- 2. ТЕСТИРОВАНИЕ BRIDGE И PROXY В ДОКУМЕНТЕ ---
            Console.WriteLine("=== 2. СИСТЕМА ДОКУМЕНТОВ (BRIDGE И PROXY) ===");

            // Инициализируем экранный движок рендеринга (Мост)
            IRenderingEngine screenEngine = new ScreenRenderer();
            Document document = new Document(screenEngine);
            Page page = document.CreatePage();

            // Создаем графические объекты (Мост связывает их с движком)
            GraphicObject rect = new Rectangle(screenEngine, 10, 20, 200, 100);
            GraphicObject circle = new Ellipse(screenEngine, 50, 50, 40, 40);

            // Создаем прокси для тяжелых картинок. Загрузки с диска ПОКА нет!
            IImage imageProxy1 = new ImageProxy("large_photo_1.jpg");
            IImage imageProxy2 = new ImageProxy("large_photo_2.jpg");

            page.Add(rect);
            page.Add(circle);
            page.Add(imageProxy1);
            page.Add(imageProxy2);

            Console.WriteLine("\n--- Первый рендеринг документа (происходит ленивая загрузка картинок) ---");
            document.RenderAll();

            Console.WriteLine("\n--- Второй рендеринг документа (картинки уже в памяти, задержки нет) ---");
            document.RenderAll();


            // --- 3. ТЕСТИРОВАНИЕ DECORATOR ---
            Console.WriteLine("\n=== 3. ДЕМОНСТРАЦИЯ ДЕКОРАТОРА ===");

            // Оборачиваем прямоугольник в рамку и тень
            IDrawable decoratedRectangle = new BorderDecorator(
                new ShadowDecorator(rect, 10, 10),
                3
            );

            // Оборачиваем картинку в прозрачность и рамку
            IDrawable decoratedImage = new TransparencyDecorator(
                new BorderDecorator(imageProxy1, 5),
                0.8f
            );

            // Для разнообразия выведем декораторы через ПЕЧАТНЫЙ движок (Мост)
            IRenderingEngine printEngine = new PrintRenderer();
            Document printDoc = new Document(printEngine);
            Page printPage = printDoc.CreatePage();

            printPage.Add(decoratedRectangle);
            printPage.Add(decoratedImage);

            Console.WriteLine("\n--- Рендеринг печатной версии документа с декораторами ---");
            printDoc.RenderAll();

            Console.WriteLine("\nДля выхода нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}