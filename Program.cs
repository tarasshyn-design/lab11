using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Node menu = new("Головне меню",
[
    new("Файл",
    [
        new("Новий", []),
        new("Зберегти", [])
    ]),
    new("Правка",
    [
        new("Копіювати", [])
    ]),
    new("Вигляд",
    [
        new("Масштаб",
        [
            new("Збільшити", []),
            new("Зменшити", [])
        ])
    ]),
    new("Довідка", [])
]);

int callCount = 0;

PrintMenu(menu, 0);
Console.WriteLine();

int totalCount = CountItems(menu);
Console.WriteLine($"countItems(menu) = {totalCount}");
Console.WriteLine($"find(menu, \"Зберегти\") = {Find(menu, \"Зберегти\")}");
Console.WriteLine($"find(menu, \"Масштаб\") = {Find(menu, \"Масштаб\")}");
Console.WriteLine($"find(menu, \"Довідка\") = {Find(menu, \"Довідка\")}");
Console.WriteLine($"find(menu, \"Експорт\") = {Find(menu, \"Експорт\")}");
Console.WriteLine($"callCount = {callCount}");

void PrintMenu(Node node, int level)
{
    Console.WriteLine($"{new string(' ', level * 2)}{node.Title}");
    foreach (Node child in node.Children)
    {
        PrintMenu(child, level + 1);
    }
}

int CountItems(Node node)
{
    callCount++;
    int total = 1;
    foreach (Node child in node.Children)
    {
        total += CountItems(child);
    }
    return total;
}

bool Find(Node node, string name)
{
    if (node.Title == name)
        return true;

    foreach (Node child in node.Children)
    {
        if (Find(child, name))
            return true;
    }

    return false;
}

record Node(string Title, List<Node> Children);
