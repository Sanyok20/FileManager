using System.Text;

namespace FileManager
{
    enum Direction
    {
        Up,
        Down
    }

    public class FileManager
    {
        private string currentDir;
        private string rootDir;
        private int pos = 0;
        private bool running = false;

        private Dictionary<ConsoleKey, Action> events;

        public FileManager()
        {
            rootDir = Directory.GetDirectoryRoot(Directory.GetCurrentDirectory());
            currentDir = rootDir;

            events = new Dictionary<ConsoleKey, Action>
            {
                { ConsoleKey.UpArrow, () => { Move(Direction.Up); } },
                { ConsoleKey.DownArrow, () => { Move(Direction.Down); } },
                { ConsoleKey.Escape, Stop },
                { ConsoleKey.Enter, Open },
                { ConsoleKey.Backspace, GoBack },
                { ConsoleKey.Delete, Delete },
                { ConsoleKey.R, Rename }
            };
        }

        public List<FileInfo> GetFiles()
        {
            var filesPath = Directory.GetFiles(currentDir);

            var files = filesPath.Select(fp => new FileInfo(fp));
            return files.ToList();
        }

        public List<DirectoryInfo> GetDirectories()
        {
            var dirsPath = Directory.GetDirectories(currentDir);

            var dirs = dirsPath.Select(fp => new DirectoryInfo(fp));
            return dirs.ToList();
        }

        public void Start()
        {
            running = true;
            while (running)
            {
                Console.Clear();
                PrintItems();
                ConsoleKey key = Console.ReadKey(true).Key;
                KeyHandler(key);
            }
        }

        public void Open()
        {
            var dirs = GetDirectories();
            var files = GetFiles();

            if (pos < dirs.Count)
            {
                var dir = dirs[pos];
                pos = 0;
                currentDir = dir.FullName;
            }
            else
            {
                int fileIndex = pos - dirs.Count;
                var file = files[fileIndex];
                using (FileStream fs = new FileStream(file.FullName, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[fs.Length];
                    int len = fs.Read(buffer);

                    string fileText = Encoding.UTF8.GetString(buffer);
                    Console.Clear();
                    Console.WriteLine(fileText);
                }
                Console.ReadKey();

            }
        }

        public void GoBack()
        {
            var parentDir = Directory.GetParent(currentDir);
            
            if (parentDir != null)
            {
                currentDir = parentDir.FullName;
                pos = 0;
            }
        }

        public void Delete()
        {
            var dirs = GetDirectories();

            var files = GetFiles();

            if (pos < dirs.Count)
            {
                var neededDir = dirs[pos];
                Directory.Delete(neededDir.FullName, true);
                pos = 0;
            }
            else
            {
                var neededFile = files[pos - dirs.Count];
                File.Delete(neededFile.FullName);
                pos = 0;
            }
        }

        public void Rename()
        {
            var dirs = GetDirectories();
            var files = GetFiles();

            if (pos < dirs.Count)
            {
                var neededDir = dirs[pos];
                Console.WriteLine($"Enter new directory name for folder which names {neededDir.FullName} : ");
                string newDirName = Console.ReadLine()!;
                var newDirPath = Path.Combine(currentDir, newDirName);
                Directory.Move(neededDir.FullName, newDirPath);
            }
            else
            {
                var neededFile = files[pos - dirs.Count];
                Console.WriteLine($"Enter new file name for file which names {neededFile.FullName} : ");
                string newFileName = Console.ReadLine()!;
                var newFilePath = Path.Combine(currentDir, newFileName);
                File.Move(neededFile.FullName, newFilePath);
            }
            pos = 0;
        }

        public void Stop()
        {
            running = false;
        }

        private void Move(Direction direction)
        {
            if (direction == Direction.Up)
            {
                if (pos > 0)
                {
                    pos--;
                }
            }
            else if (direction == Direction.Down)
            {
                if (pos < ItemsCount() - 1)
                {
                    pos++;
                }
            }
        }

        private void KeyHandler(ConsoleKey key)
        {
            bool res = events.TryGetValue(key, out Action? action);
            if (res)
            {
                action?.Invoke();
            }
        }

        public int ItemsCount()
        {
            return GetFiles().Count + GetDirectories().Count;
        }

        public void PrintItems()
        {
            var dirs = GetDirectories();
            var files = GetFiles();
            int index = 0;

            foreach (var dir in dirs)
            {
                if (index == pos)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("->" + dir.Name);
                    Console.ResetColor();

                }
                else
                {
                    Console.WriteLine("  " + dir.Name);
                }
                index++;
            }

            foreach (var file in files)
            {

                if (index == pos)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("->" + file.Name);
                    Console.ResetColor();

                }
                else
                {
                    Console.WriteLine("  " + file.Name);
                }
                index++;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            FileManager fm = new FileManager();
            fm.Start();
        }
    }
}


