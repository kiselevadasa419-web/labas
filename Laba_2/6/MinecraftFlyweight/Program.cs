using System;
using System.Collections.Generic;

namespace MinecraftFlyweight
{
    public class BlockType
    {
        public string Name { get; }
        public string TexturePath { get; }
        public bool IsTransparent { get; }
        public int Hardness { get; }
        public string Material { get; }

        public BlockType(string name, string texturePath, bool isTransparent, int hardness, string material)
        {
            Name = name;
            TexturePath = texturePath;
            IsTransparent = isTransparent;
            Hardness = hardness;
            Material = material;
        }

        public void Render(int x, int y, int z)
        {
            string transparency = IsTransparent ? "Прозрачный" : "Непрозрачный";
            Console.WriteLine($"Отрисовка блока '{Name}' в позиции ({x}, {y}, {z})");
            Console.WriteLine($"Текстура: {TexturePath}");
            Console.WriteLine($"Свойства: {transparency}, Прочность: {Hardness}, Материал: {Material}");
        }
    }

    public class BlockFactory
    {
        private static readonly Dictionary<string, BlockType> _blockCache = new Dictionary<string, BlockType>();

        static BlockFactory()
        {
            _blockCache.Add("камень", new BlockType("Камень", "textures/stone.png", false, 5, "камень"));
            _blockCache.Add("земля", new BlockType("Земля", "textures/dirt.png", false, 2, "земля"));
            _blockCache.Add("алмаз", new BlockType("Алмазный блок", "textures/diamond.png", false, 10, "минерал"));
        }

        public static BlockType GetBlockType(string type)
        {
            string key = type.ToLower();
            
            if (_blockCache.ContainsKey(key))
            {
                Console.WriteLine($"Использован кэшированный тип: {type}");
                return _blockCache[key];
            }
            else
            {
                Console.WriteLine($"Создан новый тип блока: {type}");
                var newBlockType = new BlockType(type, $"textures/{type}.png", false, 3, "неизвестно");
                _blockCache.Add(key, newBlockType);
                return newBlockType;
            }
        }

        public static void PrintCacheInfo()
        {
            Console.WriteLine("ИНФОРМАЦИЯ О КЭШЕ:");
            Console.WriteLine($"Всего уникальных типов блоков: {_blockCache.Count}");
            Console.WriteLine("Зарегистрированные типы блоков:");
            foreach (var type in _blockCache.Keys)
            {
                Console.WriteLine($"  {type}");
            }
        }
    }

    public class Block
    {
        public int X { get; }
        public int Y { get; }
        public int Z { get; }
        public BlockType Type { get; }

        public Block(BlockType type, int x, int y, int z)
        {
            Type = type;
            X = x;
            Y = y;
            Z = z;
        }

        public void Render()
        {
            Type.Render(X, Y, Z);
        }
    }

    public class World
    {
        private List<Block> _blocks = new List<Block>();
        public string WorldName { get; }

        public World(string name)
        {
            WorldName = name;
        }

        public void PlaceBlock(string blockType, int x, int y, int z)
        {
            var type = BlockFactory.GetBlockType(blockType);
            _blocks.Add(new Block(type, x, y, z));
        }

        public void RenderWorld()
        {
            Console.WriteLine($"ОТРИСОВКА МИРА: {WorldName}");
            Console.WriteLine($"Всего блоков в мире: {_blocks.Count}");
            
            int counter = 0;
            foreach (var block in _blocks)
            {
                counter++;
                Console.WriteLine($"Блок #{counter}:");
                block.Render();
            }
        }

        public int GetTotalBlocks()
        {
            return _blocks.Count;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("ДЕМОНСТРАЦИЯ ПАТТЕРНА FLYWEIGHT В MINECRAFT");

            World minecraftWorld = new World("Мир Майнкрафт");

            Console.WriteLine("ЭТАП 1: РАЗМЕЩЕНИЕ БЛОКОВ В МИРЕ");

            minecraftWorld.PlaceBlock("камень", 0, 0, 0);
            minecraftWorld.PlaceBlock("камень", 1, 0, 0);
            minecraftWorld.PlaceBlock("камень", 2, 0, 0);
            minecraftWorld.PlaceBlock("земля", 0, 1, 0);
            minecraftWorld.PlaceBlock("земля", 1, 1, 0);
            minecraftWorld.PlaceBlock("алмаз", 4, 0, 0);

            Console.WriteLine("ЭТАП 2: СОЗДАНИЕ НОВОГО ТИПА БЛОКА");
            minecraftWorld.PlaceBlock("лава", 5, 0, 0);

            Console.WriteLine("ЭТАП 3: ПОВТОРНОЕ ИСПОЛЬЗОВАНИЕ ТИПОВ");
            minecraftWorld.PlaceBlock("камень", 6, 0, 0);
            minecraftWorld.PlaceBlock("лава", 7, 0, 0);

            minecraftWorld.RenderWorld();

            BlockFactory.PrintCacheInfo();

            Console.WriteLine("ФИНАЛЬНАЯ СТАТИСТИКА:");
            Console.WriteLine($"Всего блоков в мире: {minecraftWorld.GetTotalBlocks()}");
            Console.WriteLine($"Уникальных типов блоков в кэше: 4");
            Console.WriteLine($"Экономия памяти: вместо {minecraftWorld.GetTotalBlocks()} объектов BlockType используется всего 4 объектов");

            Console.WriteLine("ВЫВОД: Паттерн Flyweight эффективно кэширует общие данные, позволяя создавать тысячи блоков без дублирования в памяти");

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}