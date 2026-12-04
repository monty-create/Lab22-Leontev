using System.Collections.Generic;

Dictionary<string, int> ocenki1 = new Dictionary<string, int>
{
    { "Анна", 90 },
    { "Иван", 75 },
    { "Олег", 82 },
    { "Мария", 95 },
    { "Пётр", 68 }
};

Console.WriteLine("Оценка Анны: " + ocenki1["Анна"]);
Console.WriteLine("Оценка Ивана: " + ocenki1["Иван"]);
Console.WriteLine("Оценка Олега: " + ocenki1["Олег"]);
Console.WriteLine("Оценка Марии: " + ocenki1["Мария"]);
Console.WriteLine("Оценка Петра: " + ocenki1["Пётр"]);
Console.WriteLine("Количество записей: " + ocenki1.Count);


Console.WriteLine();
Dictionary<string, int> sklad = new Dictionary<string, int>
{
    { "Хлеб", 12 },
    { "Молоко", 8 },
    { "Сыр", 5 }
};

sklad.Add("Яблоки", 20);
sklad["Молоко"] = 15;

Console.WriteLine("Хлеб: " + sklad["Хлеб"]);
Console.WriteLine("Молоко: " + sklad["Молоко"]);
Console.WriteLine("Сыр: " + sklad["Сыр"]);
Console.WriteLine("Яблоки: " + sklad["Яблоки"]);
Console.WriteLine("Количество записей: " + sklad.Count);


Console.WriteLine();
Dictionary<string, int> ocenki3 = new Dictionary<string, int>
{
    { "Анна", 90 },
    { "Иван", 75 },
    { "Олег", 82 }
};

string imya = "Анна";

if (ocenki3.ContainsKey(imya))
{
    Console.WriteLine("Оценка: " + ocenki3[imya]);
}
else
{
    Console.WriteLine("Студент не найден");
}

imya = "Олег";

if (ocenki3.ContainsKey(imya))
{
    Console.WriteLine("Оценка: " + ocenki3[imya]);
}
else
{
    Console.WriteLine("Студент не найден");
}

imya = "Пётр";

if (ocenki3.ContainsKey(imya))
{
    Console.WriteLine("Оценка: " + ocenki3[imya]);
}
else
{
    Console.WriteLine("Студент не найден");
}


Console.WriteLine();
Dictionary<string, int> tovary4 = new Dictionary<string, int>
{
    { "Хлеб", 12 },
    { "Молоко", 8 },
    { "Сыр", 5 },
    { "Яблоки", 20 }
};

tovary4.Add("Сок", 7);

foreach (KeyValuePair<string, int> para in tovary4)
{
    Console.WriteLine(para.Key + ": " + para.Value);
}


Console.WriteLine();
HashSet<string> cveta = new HashSet<string>
{
    "Красный",
    "Синий",
    "Зелёный",
    "Синий",
    "Красный"
};

Console.WriteLine("Уникальных цветов: " + cveta.Count);

foreach (string cv in cveta)
{
    Console.WriteLine(cv);
}

cveta.Add("Жёлтый");

Console.WriteLine("Теперь цветов: " + cveta.Count);


Console.WriteLine();
HashSet<int> kabinety = new HashSet<int> { 101, 102, 103 };

bool povtor = kabinety.Add(102);
bool novyi = kabinety.Add(104);

Console.WriteLine("Повторное добавление 102: " + povtor);
Console.WriteLine("Добавление 104: " + novyi);
Console.WriteLine("Есть 101: " + kabinety.Contains(101));
Console.WriteLine("Есть 999: " + kabinety.Contains(999));
Console.WriteLine("Количество: " + kabinety.Count);


Console.WriteLine();
HashSet<int> chislaSet = new HashSet<int> { 5, 10, 15, 20, 25 };

chislaSet.Remove(15);
chislaSet.Remove(100);

Console.WriteLine("Количество элементов: " + chislaSet.Count);
Console.WriteLine("Есть 20: " + chislaSet.Contains(20));


Console.WriteLine();
List<string> imena = new List<string>
{
    "Анна", "Иван", "Анна", "Олег", "Иван", "Мария"
};

HashSet<string> unikImena = new HashSet<string>(imena);

Console.WriteLine("Элементов в списке: " + imena.Count);
Console.WriteLine("Уникальных имён: " + unikImena.Count);

foreach (string im in unikImena)
{
    Console.WriteLine(im);
}


Console.WriteLine();
// задание А
Dictionary<string, int> ocenkiA = new Dictionary<string, int>
{
    { "Анна", 90 },
    { "Иван", 75 },
    { "Олег", 82 }
};

ocenkiA.Add("Дарья", 88);

Console.WriteLine("Оценка Анны: " + ocenkiA["Анна"]);
Console.WriteLine("Количество записей: " + ocenkiA.Count);


Console.WriteLine();
// задание Б
Dictionary<string, int> skladB = new Dictionary<string, int>
{
    { "Хлеб", 12 },
    { "Молоко", 8 },
    { "Сыр", 5 }
};

if (skladB.ContainsKey("Молоко"))
{
    Console.WriteLine("Молоко найдено, количество: " + skladB["Молоко"]);
}
else
{
    Console.WriteLine("Молоко не найдено");
}


Console.WriteLine();
// вариант 1
Dictionary<string, int> ocenkiV1 = new Dictionary<string, int>
{
    { "Анна", 90 },
    { "Иван", 75 },
    { "Олег", 82 }
};

ocenkiV1.Add("Мария", 95);

Console.WriteLine("Оценка Ивана: " + ocenkiV1["Иван"]);
Console.WriteLine("Количество записей: " + ocenkiV1.Count);


Console.WriteLine();
// вариант 2
Dictionary<string, int> skladV2 = new Dictionary<string, int>
{
    { "Хлеб", 12 },
    { "Молоко", 8 },
    { "Сыр", 5 }
};

skladV2["Молоко"] = 15;
skladV2.Add("Яблоки", 20);

Console.WriteLine("Хлеб: " + skladV2["Хлеб"]);
Console.WriteLine("Молоко: " + skladV2["Молоко"]);
Console.WriteLine("Сыр: " + skladV2["Сыр"]);
Console.WriteLine("Яблоки: " + skladV2["Яблоки"]);
Console.WriteLine("Количество записей: " + skladV2.Count);