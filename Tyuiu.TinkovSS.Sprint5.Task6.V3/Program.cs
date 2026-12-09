using Tyuiu.TinkovSS.Sprint5.Task6.V3.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #5 | Выполнил: Тиньков С.С.";
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Чтение данных из файла                                            *");
Console.WriteLine("* Задание #6                                                              *");
Console.WriteLine("* Вариант #3                                                              *");
Console.WriteLine("* Выполнил: Тиньков Сергей Сергеевич | ИИПБ-25-1                          *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask6V3.txt, в котором есть набор *");
Console.WriteLine("* символьных данных. Найти количество латинских букв в заданной строке.  *");
Console.WriteLine("***************************************************************************");
Console.ResetColor();

string path = @"C:\DataSprint5\InPutDataFileTask6V3.txt";

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ФАЙЛ С ИСХОДНЫМИ ДАННЫМИ:                                               *");
Console.WriteLine("***************************************************************************");
Console.ResetColor();
Console.WriteLine("Путь: " + path);
Console.WriteLine();
Console.WriteLine("Содержимое файла:");
Console.WriteLine(File.ReadAllText(path));

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.ResetColor();
Console.WriteLine("Количество латинских букв: " + ds.LoadFromDataFile(path));

Console.ReadKey();