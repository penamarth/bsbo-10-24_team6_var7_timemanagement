using Taskly.Domain.Tasks;
using Taskly.Domain.TimeTracking;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Storage;

namespace Taskly.Infrastructure;

public static class SeedData
{
    public static (UserStorage Users, TaskStorage Tasks, TimeEntryStorage Entries) Create()
    {
        var users = new UserStorage();
        var manager = users.AddUser("Иван Петров (руководитель)", Role.MANAGER);
        var employee1 = users.AddUser("Анна Сидорова", Role.EMPLOYEE);
        var employee2 = users.AddUser("Максим Козлов", Role.EMPLOYEE);

        var tasks = new TaskStorage();
        var entries = new TimeEntryStorage();

        var today = DateTime.Today;

        var task1 = new TaskItem(
            "Разработать прототип интерфейса",
            "Сверстать главное окно и карточку задания по макету.",
            today.AddDays(5),
            manager.Id,
            employee1.Id);
        task1.AddAttachment(new Attachment("docs/mockup_main_window.pdf"));
        task1.Activate();
        tasks.AddTask(task1);

        var task2 = new TaskItem(
            "Написать модульные тесты для отчетов",
            "Покрыть тестами агрегацию часов по дням недели.",
            today.AddDays(10),
            manager.Id,
            employee1.Id);
        tasks.AddTask(task2);

        var task3 = new TaskItem(
            "Провести код-ревью сервиса учета времени",
            "Проверить правила списания часов и обработку ошибок.",
            today.AddDays(3),
            manager.Id,
            employee2.Id);
        task3.Activate();
        tasks.AddTask(task3);

        var yesterday = DateOnly.FromDateTime(today.AddDays(-1));
        entries.AddEntry(new TimeEntry(task1.Id, employee1.Id, yesterday, 5.0, ActivityType.DEVELOPMENT));
        entries.AddEntry(new TimeEntry(task1.Id, employee1.Id, DateOnly.FromDateTime(today), 2.5, ActivityType.RESEARCH));
        entries.AddEntry(new TimeEntry(task3.Id, employee2.Id, yesterday, 8.0, ActivityType.DEVELOPMENT));

        return (users, tasks, entries);
    }
}
