// string subject = "Программирование";

// foreach (char letter in subject) {
//     Console.WriteLine(letter);
// }

// Console.WriteLine($"Количество символов: {subject.Length}");

// /* Шаг 2 */
// Console.WriteLine();
// int[] grades = { 4, 5, 3, 5, 4 };
// int sum = 0;

// foreach (int grade in grades) {
//     Console.WriteLine(grade);
// }

// for (int i = 0; i < grades.Length; i++) {
//     sum += grades[i];
// }

// Console.WriteLine($"Средний балл: {sum / grades.Length}");

/* Шаг 3 */
string[] students = { "Аня", "Ярослав", "Вика" };
int count = 0;

foreach (string student in students) {
    Console.WriteLine(student);
    count++;
}

Console.WriteLine($"Количество учеников в группе: {count}");

/* Шаг 4 */
Console.WriteLine();
int[] points = { 10, 20, 15 };

for (int point = 0; point < points.Length; point++) {
    points[point] = points[point] + 5;
    Console.WriteLine(points[point]);
}

