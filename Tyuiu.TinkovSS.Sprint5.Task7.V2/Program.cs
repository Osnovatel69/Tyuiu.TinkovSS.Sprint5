using Tyuiu.TinkovSS.Sprint5.Task7.V2.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #5 | Выполнил: Тиньков С.С.";
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Чтение и запись данных в файл                                     *");
Console.WriteLine("* Задание #7                                                              *");
Console.WriteLine("* Вариант #2                                                              *");
Console.WriteLine("* Выполнил: Тиньков Сергей Сергеевич | ИИПБ-25-1                          *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask7V2.txt, в котором есть набор *");
Console.WriteLine("* символьных данных. Заменить все цифры на символ \"#\". Результат         *");
Console.WriteLine("* сохранить в файл OutPutDataFileTask7V2.txt.                             *");
Console.WriteLine("***************************************************************************");
Console.ResetColor();

string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask7V2.txt");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");
Console.ResetColor();
Console.WriteLine("Путь: " + path);
Console.WriteLine();
Console.WriteLine("Содержимое файла:");
Console.WriteLine(File.ReadAllText(path));

string pathSave = ds.LoadDataAndSave(path);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.ResetColor();
Console.WriteLine("Файл сохранён: " + pathSave);
Console.WriteLine();
Console.WriteLine("Содержимое файла:");
Console.WriteLine(File.ReadAllText(pathSave));

Console.ReadKey();