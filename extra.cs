using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;

class Picture
{
    public int Number;
    public byte[] Data;

    public Picture(int number, byte[] data)
    {
        Number = number;
        Data = data;
    }
}

class Student
{
    public string LastName;
    public string FirstName;
    public int BirthYear;
    public string Exam;
    public int Score;

    public Student(string lastName, string firstName, int birthYear, string exam, int score)
    {
        LastName = lastName;
        FirstName = firstName;
        BirthYear = birthYear;
        Exam = exam;
        Score = score;
    }
}

class Babushka
{
    public string Name;
    public int Age;
    public List<string> Illnesses;
    public string Medicine;

    public Babushka(string name, int age, List<string> illnesses, string medicine)
    {
        Name = name;
        Age = age;
        Illnesses = illnesses;
        Medicine = medicine;
    }
}

class Hospital
{
    public string Name;
    public List<string> Illnesses;
    public int Capacity;
    public List<Babushka> Patients;

    public Hospital(string name, List<string> illnesses, int capacity)
    {
        Name = name;
        Illnesses = illnesses;
        Capacity = capacity;
        Patients = new List<Babushka>();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите номер задачи (1-4):");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Task1();
                break;
            case "2":
                Task2();
                break;
            case "3":
                Task3();
                break;
            case "4":
                Task4();
                break;
            default:
                Console.WriteLine("Неверный номер задачи.");
                break;
        }

        Console.ReadLine();
    }

    static void Task1()
    {
        List<Picture> pictures = new List<Picture>();

        using (HttpClient client = new HttpClient())
        {
            for (int i = 1; i <= 32; i++)
            {
                string url = "https://dummyimage.com/100x100/000/fff&text=" + i;
                byte[] data = client.GetByteArrayAsync(url).GetAwaiter().GetResult();
                pictures.Add(new Picture(i, data));
                pictures.Add(new Picture(i, data));
            }
        }

        Console.Write("Изначальный список: ");
        foreach (Picture picture in pictures)
        {
            Console.Write(picture.Number + " ");
        }
        Console.WriteLine();

        Random random = new Random();
        for (int i = pictures.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            Picture temp = pictures[i];
            pictures[i] = pictures[j];
            pictures[j] = temp;
        }

        Console.Write("Перемешанный список: ");
        foreach (Picture picture in pictures)
        {
            Console.Write(picture.Number + " ");
        }
        Console.WriteLine();
    }

    static void Task2()
    {
        string fileName = "students.txt";

        if (!File.Exists(fileName))
        {
            string[] defaultData =
            {
                "Иванов;Иван;2005;Математика;78",
                "Петров;Пётр;2004;Физика;85",
                "Сидоров;Сидор;2005;Информатика;92",
                "Смирнова;Анна;2004;Математика;67",
                "Кузнецов;Алексей;2005;Физика;74",
                "Попова;Мария;2004;Информатика;88",
                "Васильев;Дмитрий;2005;Математика;59",
                "Соколова;Ольга;2004;Физика;95",
                "Морозов;Николай;2005;Информатика;81",
                "Новикова;Елена;2004;Математика;70"
            };
            File.WriteAllLines(fileName, defaultData);
        }

        List<Student> students = new List<Student>();
        string[] lines = File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            string[] parts = line.Split(';');
            Student student = new Student(parts[0], parts[1], int.Parse(parts[2]), parts[3], int.Parse(parts[4]));
            students.Add(student);
        }

        Dictionary<string, Student> dictionary = new Dictionary<string, Student>();
        foreach (Student student in students)
        {
            dictionary[student.LastName + " " + student.FirstName] = student;
        }

        while (true)
        {
            Console.WriteLine("Введите действие (Новый студент / Удалить / Сортировать / Выход):");
            string action = Console.ReadLine();

            if (action == "Новый студент")
            {
                Console.Write("Фамилия: ");
                string lastName = Console.ReadLine();
                Console.Write("Имя: ");
                string firstName = Console.ReadLine();
                Console.Write("Год рождения: ");
                int birthYear = int.Parse(Console.ReadLine());
                Console.Write("Экзамен: ");
                string exam = Console.ReadLine();
                Console.Write("Баллы: ");
                int score = int.Parse(Console.ReadLine());

                Student student = new Student(lastName, firstName, birthYear, exam, score);
                students.Add(student);
                dictionary[lastName + " " + firstName] = student;
                Console.WriteLine("Студент добавлен.");
            }
            else if (action == "Удалить")
            {
                Console.Write("Фамилия: ");
                string lastName = Console.ReadLine();
                Console.Write("Имя: ");
                string firstName = Console.ReadLine();

                string key = lastName + " " + firstName;
                if (dictionary.ContainsKey(key))
                {
                    Student student = dictionary[key];
                    students.Remove(student);
                    dictionary.Remove(key);
                    Console.WriteLine("Студент удалён.");
                }
                else
                {
                    Console.WriteLine("Студент не найден.");
                }
            }
            else if (action == "Сортировать")
            {
                students.Sort((a, b) => a.Score.CompareTo(b.Score));
                Console.WriteLine("Студенты по возрастанию баллов:");
                foreach (Student student in students)
                {
                    Console.WriteLine(student.LastName + " " + student.FirstName + " - " + student.Score);
                }
            }
            else if (action == "Выход")
            {
                break;
            }
        }
    }

    static void Task3()
    {
        Stack<Hospital> hospitals = new Stack<Hospital>();
        hospitals.Push(new Hospital("Городская больница", new List<string> { "Грипп", "Простуда", "Гастрит" }, 3));
        hospitals.Push(new Hospital("Поликлиника", new List<string> { "Давление", "Артрит", "Простуда" }, 2));
        hospitals.Push(new Hospital("Сельская больница", new List<string> { "Грипп", "Ангина" }, 1));

        Queue<Babushka> queue = new Queue<Babushka>();
        List<Babushka> allBabushkas = new List<Babushka>();

        while (true)
        {
            Console.Write("Имя бабули (пусто — завершить): ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                break;
            }

            Console.Write("Возраст: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Болезни (через запятую, пусто — нет болезней): ");
            string illnessLine = Console.ReadLine();
            List<string> illnesses = new List<string>();
            if (!string.IsNullOrWhiteSpace(illnessLine))
            {
                foreach (string item in illnessLine.Split(','))
                {
                    illnesses.Add(item.Trim());
                }
            }

            Console.Write("Лекарство: ");
            string medicine = Console.ReadLine();

            Babushka babushka = new Babushka(name, age, illnesses, medicine);
            queue.Enqueue(babushka);
            allBabushkas.Add(babushka);
        }

        while (queue.Count > 0)
        {
            Babushka babushka = queue.Dequeue();
            bool placed = false;

            if (babushka.Illnesses.Count == 0)
            {
                foreach (Hospital hospital in hospitals)
                {
                    if (hospital.Patients.Count < hospital.Capacity)
                    {
                        hospital.Patients.Add(babushka);
                        placed = true;
                        break;
                    }
                }
            }
            else
            {
                foreach (Hospital hospital in hospitals)
                {
                    if (hospital.Patients.Count >= hospital.Capacity)
                    {
                        continue;
                    }

                    int treated = 0;
                    foreach (string illness in babushka.Illnesses)
                    {
                        if (hospital.Illnesses.Contains(illness))
                        {
                            treated++;
                        }
                    }

                    if ((double)treated / babushka.Illnesses.Count > 0.5)
                    {
                        hospital.Patients.Add(babushka);
                        placed = true;
                        break;
                    }
                }
            }

            if (!placed)
            {
                Console.WriteLine(babushka.Name + " осталась на улице плакать.");
            }
        }

        Console.WriteLine("Все бабули:");
        foreach (Babushka babushka in allBabushkas)
        {
            string illnessText = babushka.Illnesses.Count == 0 ? "нет" : string.Join(", ", babushka.Illnesses);
            Console.WriteLine(babushka.Name + ", возраст " + babushka.Age + ", болезни: " + illnessText + ", лекарство: " + babushka.Medicine);
        }

        Console.WriteLine("Все больницы:");
        foreach (Hospital hospital in hospitals)
        {
            Console.WriteLine(hospital.Name + ", болезни: " + string.Join(", ", hospital.Illnesses));
            Console.WriteLine("  Пациентов: " + hospital.Patients.Count + " из " + hospital.Capacity);
            double percent = (double)hospital.Patients.Count / hospital.Capacity * 100;
            Console.WriteLine("  Заполненность: " + percent.ToString("F1") + "%");
        }
    }

    static void Task4()
    {
        Dictionary<int, List<int>> graph = new Dictionary<int, List<int>>();
        graph[1] = new List<int> { 2, 3 };
        graph[2] = new List<int> { 1, 4, 5 };
        graph[3] = new List<int> { 1, 6 };
        graph[4] = new List<int> { 2, 7 };
        graph[5] = new List<int> { 2, 7 };
        graph[6] = new List<int> { 3, 7 };
        graph[7] = new List<int> { 4, 5, 6 };

        Console.Write("Введите начальную вершину: ");
        int start = int.Parse(Console.ReadLine());
        Console.Write("Введите конечную вершину: ");
        int end = int.Parse(Console.ReadLine());

        List<int> path = FindShortestPath(graph, start, end);

        if (path.Count == 0)
        {
            Console.WriteLine("Путь не найден.");
        }
        else
        {
            Console.WriteLine("Кратчайший путь: " + string.Join(" -> ", path));
        }
    }

    static List<int> FindShortestPath(Dictionary<int, List<int>> graph, int start, int end)
    {
        if (!graph.ContainsKey(start) || !graph.ContainsKey(end))
        {
            return new List<int>();
        }

        Queue<int> queue = new Queue<int>();
        Dictionary<int, int> previous = new Dictionary<int, int>();
        HashSet<int> visited = new HashSet<int>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            if (current == end)
            {
                break;
            }

            foreach (int next in graph[current])
            {
                if (!visited.Contains(next))
                {
                    visited.Add(next);
                    previous[next] = current;
                    queue.Enqueue(next);
                }
            }
        }

        if (!visited.Contains(end))
        {
            return new List<int>();
        }

        List<int> path = new List<int>();
        int node = end;

        while (node != start)
        {
            path.Add(node);
            node = previous[node];
        }

        path.Add(start);
        path.Reverse();
        return path;
    }
}
