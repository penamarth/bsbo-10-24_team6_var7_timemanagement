
<img width="643" height="338" alt="4be6e528-e20f-4a1c-9e0f-8e4f4c2e3c9a" src="https://github.com/user-attachments/assets/3dbcdb08-f05e-4a98-bcb4-35b37b4b3363" />
<img width="1917" height="897" alt="1437bef8-4497-4366-a3c7-e49f153195f8" src="https://github.com/user-attachments/assets/45b1315c-d726-42a8-9ec3-69771e011b50" />

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle
skinparam usecase {
  BackgroundColor LightBlue
  BorderColor DarkBlue
}

actor "Руководитель" as Manager

rectangle "Система учета рабочего времени (Taskly)" {
    usecase "Мониторинг загруженности сотрудников" as UC2
    
    usecase "Выбор сотрудника и недели" as UC2_1
    usecase "Просмотр таблицы задач и часов" as UC2_2
    usecase "Просмотр графика загруженности" as UC2_3
    usecase "Анализ переработок" as UC2_4
    
    UC2 ..> UC2_1 : <<include>>
    UC2 ..> UC2_2 : <<include>>
    UC2 ..> UC2_3 : <<include>>
    UC2 ..> UC2_4 : <<extend>> : [если часы > нормы]
}

Manager --> UC2
@enduml
```

### Диаграмма последовательности

```plantuml
@startuml
skinparam style strictuml
autonumber

actor "Руководитель" as Manager
participant "WorkloadView\n(UI)" as View
participant "WorkloadViewModel\n(MVVM)" as VM
participant "SessionService" as Session
participant "WorkloadService\n(Сервис)" as Service
participant "UserStorage" as Users
participant "TaskStorage" as Tasks
participant "TimeEntryStorage" as Entries
participant "WorkloadRow\n(DTO)" as DTO

Manager -> View : Открывает вкладку "Мониторинг загруженности"
View -> VM : Initialize()
activate VM

VM -> Users : GetEmployees()
activate Users
Users --> VM : List<Employee>
deactivate Users
VM -> View : Отображает список сотрудников

Manager -> View : Выбирает сотрудника и неделю
View -> VM : SelectedEmployee (setter)
View -> VM : LoadWorkloadData(employeeId, weekStart)

VM -> Service : GetWorkload(employeeId, weekStart)
activate Service

Service -> Session : GetCurrentUser()
activate Session
Session --> Service : currentUser (проверка Manager)
deactivate Session

Service -> Tasks : GetByAssignee(employeeId)
activate Tasks
Tasks --> Service : List<TaskItem>
deactivate Tasks

Service -> Entries : GetByAuthorAndPeriod(employeeId, weekStart, weekStart+6)
activate Entries
Entries --> Service : List<TimeEntry>
deactivate Entries

loop Для каждой задачи (TaskItem)
    Service -> Service : Агрегация часов TimeEntry за неделю
    note right: Группировка часов по дням\n(Dictionary<DateOnly, double>)
end

alt Данные успешно получены
    Service -> DTO : Создать WorkloadRow(...)
    activate DTO
    DTO --> Service : WorkloadRow instance
    deactivate DTO

    Service --> VM : IReadOnlyList<WorkloadRow>
    deactivate Service

    VM -> VM : Tasks = new ObservableCollection(rows)
    VM -> VM : CalculateChartData()
    VM -> View : OnPropertyChanged("Tasks")
    View --> Manager : Отображает таблицу и график

else Ошибка хранилища (Exception)
    Tasks --> Service : Exception
    Service --> VM : Exception
    deactivate Service
    VM -> VM : ErrorMessage = "Ошибка загрузки данных"
    VM -> View : OnPropertyChanged("ErrorMessage")
    View --> Manager : Показывает сообщение об ошибке
end
deactivate VM

@enduml
```
