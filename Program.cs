using OOP_Fundamentals_Library;
using System;

namespace OOP_Fundamentals_Console
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создание объектов с использованием конструкторов
            var customer = new Customer("John", 30);
            var employee = new Employee("Alice", 25, 50000, "Developer");
            var manager = new Manager("Bob", 40, 80000, "IT");

            // Добавление сотрудника в команду менеджера
            manager.AddTeamMember(employee);

            // Изменение зарплаты через метод с валидацией
            employee.IncreaseSalary(5000);

            // Полиморфизм: вызов переопределенных методов
            Console.WriteLine("Информация()");
            customer.PrintInfo();
            employee.PrintInfo();
            manager.PrintInfo();
            Console.WriteLine();

            // Работа с системой зарплат
            var payroll = new PayrollSystem();

            Console.WriteLine("Обработка заработной платы");
            payroll.ProcessSalary(employee);
            payroll.ProcessSalary(manager);
            Console.WriteLine();

            // Расчет бонусов
            Console.WriteLine("Расчет бонусов");
            Console.WriteLine($"Employee bonus: {payroll.CalculateBonus(employee, 3, true):C}");
            Console.WriteLine($"Manager bonus: {payroll.CalculateBonus(manager, 7, true):C}");
            Console.WriteLine();

            // Генерация отчетов
            Console.WriteLine("Создание отчетов");
            ReportService.GenerateReport(customer);
            Console.WriteLine();
            ReportService.GenerateReport(employee);
            Console.WriteLine();
            ReportService.GenerateReport(manager);
            Console.WriteLine();

            // Демонстрация работы с коллекциями через интерфейсы
            Console.WriteLine("Обработка коллекций");
            List<Pay> payables = new() { employee, manager };
            payroll.ProcessSalaries(payables);

            List<Role> reportables = new() { customer, employee, manager };
            ReportService.GenerateReports(reportables);

            // Демонстрация валидации
            try
            {
                employee.IncreaseSalary(-1000); // Вызовет исключение
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nОшибка проверки: {ex.Message}");
            }

            // Демонстрация работы с командой менеджера
            try
            {
                manager.AssignTaskToEmployee(employee, "Внедрить новую функцию");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}