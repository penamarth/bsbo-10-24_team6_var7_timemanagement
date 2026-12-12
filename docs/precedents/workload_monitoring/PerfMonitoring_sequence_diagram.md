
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
title UC2. Мониторинг загруженности — диаграмма последовательности
autonumber
hide footbox

actor "Руководитель" as Manager
participant "MainViewModel" as MainVM
participant "WorkloadViewModel" as VM
participant "SessionService" as Session
participant "WorkloadService" as Service
participant "UserStorage" as Users
participant "TaskStorage" as Tasks
participant "TimeEntryStorage" as Entries
participant "WorkloadRow\n(DTO)" as DTO

== Проверка прав при нажатии ==
Manager -> MainVM : нажимает «Мониторинг загруженности»
activate MainVM
MainVM -> Session : RequireRole(MANAGER)
activate Session

alt текущая роль не MANAGER
    Session --> MainVM : исключение UnauthorizedAccessException
    deactivate Session
    MainVM --> Manager : warning-окно «Недостаточно прав»\n(вкладка не открывается)
else руководитель
    Session --> MainVM : currentUser (роль MANAGER)
    deactivate Session
    MainVM -> VM : new WorkloadViewModel()
    activate VM

    == Инициализация ==
    VM -> Users : GetEmployees()
    activate Users
    Users --> VM : список сотрудников
    deactivate Users
    VM -> VM : LoadWorkload()

    == Загрузка данных ==
    VM -> Service : GetWorkload(employeeId, weekStart)
    activate Service
    Service -> Session : RequireRole(MANAGER)
    activate Session
    Session --> Service : currentUser (роль MANAGER)
    deactivate Session

    Service -> Tasks : GetByAssignee(employeeId)
    activate Tasks
    Tasks --> Service : список задач сотрудника
    deactivate Tasks

    Service -> Entries : GetByAuthorAndPeriod(employeeId, weekStart, weekStart+6)
    activate Entries
    Entries --> Service : записи времени за неделю
    deactivate Entries

    loop для каждой задачи с записями за неделю
        Service -> Service : группировка часов по дням
        note right
          Dictionary<DateOnly, double>,
          задачи без записей пропускаются
        end note
    end

    alt данные успешно получены
        Service -> DTO : new WorkloadRow(...)
        activate DTO
        DTO --> Service : строки отчета
        deactivate DTO
        Service --> VM : IReadOnlyList<WorkloadRow>
        deactivate Service
        VM -> VM : Rows = new ObservableCollection(rows)\n+ расчет ChartData (подсветка > 8 ч)
        VM --> Manager : отображает таблицу и график
    else ошибка хранилища (Exception)
        Tasks --> Service : Exception
        Service --> VM : Exception
        deactivate Service
        VM --> Manager : ErrorMessage = текст ошибки
    end
    deactivate VM
end
deactivate MainVM

@enduml
```
