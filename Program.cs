// // // string subject = "Программирование";

// // // foreach (char letter in subject) {
// // //     Console.WriteLine(letter);
// // // }

// // // Console.WriteLine($"Количество символов: {subject.Length}");

// // // /* Шаг 2 */
// // // Console.WriteLine();
// // // int[] grades = { 4, 5, 3, 5, 4 };
// // // int sum = 0;

// // // foreach (int grade in grades) {
// // //     Console.WriteLine(grade);
// // // }

// // // for (int i = 0; i < grades.Length; i++) {
// // //     sum += grades[i];
// // // }

// // // Console.WriteLine($"Средний балл: {sum / grades.Length}");

// // /* Шаг 3 */
// // string[] students = { "Аня", "Ярослав", "Вика" };
// // int count = 0;

// // foreach (string student in students) {
// //     Console.WriteLine(student);
// //     count++;
// // }

// // Console.WriteLine($"Количество учеников в группе: {count}");

// /* Шаг 4 */
// Console.WriteLine();
// int[] points = { 10, 20, 15 };

// for (int point = 0; point < points.Length; point++) {
//     points[point] = points[point] + 5;
//     Console.WriteLine(points[point]);
// }

// /* Шаг 5 */
// string[] students = { "Анна", "Ваня", "Вера" };
// int number = 1;

// foreach (string student in students){
//     Console.WriteLine($"{number}. {student}");
//     number++;
// }

// /* Задание В */
// Console.WriteLine();
// string word = "Привет";
// string letters = "аеуэоыяиюёЁУЕЫАОЭЯИЮ";
// int vowelCount = 0;

// foreach (char letter in word) {
//     for (int i = 0; i < letters.Length; i++) {
//         if (letter == letters[i]) {
//             vowelCount++;
//             break;
//         }
//     }
// }

// Console.WriteLine($"Количество гласных букв в слове: {vowelCount}");

// /* Задание Г */
// Console.WriteLine();
// int[] grades = { 3, 4, 5, 2 };
// int max = 0;

// foreach (int grade in grades) {
//     if (max < grade) {
//         max = grade;
//     }
// }

// Console.WriteLine($"Наивысший балл: {max}");

// /*
// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();

// if (string.IsNullOrEmpty(surname)) {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }

// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();

// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}"); */

// /* Вариант 2 */
// Console.WriteLine();
// string[] competitors = { "Валерия", "Даниил", "Иван", "Лариса", "Максим" };
// int index = 1;

// foreach (string competitor in competitors) {
//     Console.WriteLine($"{index}. {competitor}");
//     index++;
// }

// /* Вариант 4 */
// Console.WriteLine();
// int[] prices = { 1000, 505, 145, 78, 100 };
// int sum = 0;
// int count = 0;

// foreach (int price in prices) {
//     sum += price;
//     if (price >= 500){
//         count++;
//     }
// }

// Console.WriteLine($"Сумма цен товаров: {sum}");
// Console.WriteLine($"Количество товаров дороже 500: {count}");

/* Дополнительное задание */
string[] names = { "Женя", "Коля", "Маша", "Петя", "Алиса" };
int[] grades = { 4, 5, 3, 3, 4 };
int sum = 0;
int max = grades[0];

for (int i = 0; i < names.Length; i++) {
    Console.WriteLine($"{names[i]} - {grades[i]}");
    

    if (max < grades[i]) {
        max = grades[i];
    }
}

for (int i = 0; i < grades.Length; i++) {
    sum += grades[i];
    if (grades[i] == max){
        Console.WriteLine($"Имя ученика с наивысшей оценкой: {names[i]}");
    }
}   
Console.WriteLine($"Средний балл по классу: {(double)sum / names.Length}");

