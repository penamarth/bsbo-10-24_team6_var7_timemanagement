
<img width="643" height="338" alt="4be6e528-e20f-4a1c-9e0f-8e4f4c2e3c9a" src="https://github.com/user-attachments/assets/3dbcdb08-f05e-4a98-bcb4-35b37b4b3363" />
<img width="1917" height="897" alt="1437bef8-4497-4366-a3c7-e49f153195f8" src="https://github.com/user-attachments/assets/45b1315c-d726-42a8-9ec3-69771e011b50" />

```
@startuml usecase-workload-monitoring
left to right direction
skinparam packageStyle rectangle
skinparam usecase {
  BackgroundColor LightBlue
  BorderColor DarkBlue
}

actor "Руководитель" as Manager

rectangle "Taskly — Мониторинг загруженности сотрудников" {
  usecase "Мониторинг загруженности сотрудников" as UC2

  usecase "Выбор сотрудника и недели" as UC2_1
  usecase "Просмотр таблицы задач и часов\n(WorkloadRow)" as UC2_2
  usecase "Просмотр графика загруженности" as UC2_3
  usecase "Анализ переработок\n(часы > нормы / 8 ч в день)" as UC2_4
  usecase "Проверка прав доступа\n(RequireRole(MANAGER))" as UC2_5

  UC2 ..> UC2_5 : <<include>>
  UC2 ..> UC2_1 : <<include>>
  UC2 ..> UC2_2 : <<include>>
  UC2 ..> UC2_3 : <<include>>
  UC2 ..> UC2_4 : <<extend>> : [часы > нормы]
}

Manager --> UC2
@enduml
```

### Диаграмма последовательности

```
@startuml sequence-workload-monitoring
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
participant "TaskItem\n(ITaskState)" as Task
participant "WorkloadRow" as DTO

== Проверка прав при нажатии ==
Manager -> MainVM : нажимает «Мониторинг загруженности»
activate MainVM
MainVM -> Session : RequireRole(MANAGER)
activate Session

alt роль не MANAGER
  Session --> MainVM : UnauthorizedAccessException
  deactivate Session
  MainVM --> Manager : warning-окно «Недостаточно прав»\n(вкладка не открывается)
else роль MANAGER
  Session --> MainVM : User (Role.MANAGER)
  deactivate Session

  MainVM -> VM : new WorkloadViewModel()
  activate VM

  == Инициализация [роль MANAGER] ==
  VM -> Users : GetEmployees()
  activate Users
  Users --> VM : IReadOnlyList<User> (Role.EMPLOYEE)
  deactivate Users
  VM -> VM : LoadWorkload()

  == Загрузка данных ==
  VM -> Service : GetWorkload(employeeId, weekStart)
  activate Service
  Service -> Session : RequireRole(MANAGER)
  activate Session
  Session --> Service : User (Role.MANAGER)
  deactivate Session

  Service -> Tasks : GetByAssignee(employeeId)
  activate Tasks

  alt ошибка чтения хранилища
    Tasks --> Service : Exception
    deactivate Tasks
    Service --> VM : Exception
    deactivate Service
    VM --> Manager : ErrorMessage = текст ошибки
  else задачи получены
    Tasks --> Service : IReadOnlyList<TaskItem>
    deactivate Tasks

    Service -> Entries : GetByAuthorAndPeriod(employeeId, weekStart, weekStart + 6)
    activate Entries

    alt ошибка чтения записей времени
      Entries --> Service : Exception
      deactivate Entries
      Service --> VM : Exception
      deactivate Service
      VM --> Manager : ErrorMessage = текст ошибки
    else записи получены
      Entries --> Service : IReadOnlyList<TimeEntry>
      deactivate Entries

      loop для каждой задачи с записями за неделю
        Service -> Task : чтение Title и состояния (ITaskState.Name)
        Service -> Service : группировка Hours по DateOnly\nв Dictionary<DateOnly, double> и подсчет TotalHours
        note right
          Задачи без записей времени
          за выбранную неделю пропускаются
        end note
        Service -> DTO : new WorkloadRow(TaskTitle, Status, HoursByDay, TotalHours)
        activate DTO
        DTO --> Service : WorkloadRow
        deactivate DTO
      end

      Service --> VM : IReadOnlyList<WorkloadRow>
      deactivate Service
      VM -> VM : Rows = new ObservableCollection(rows)\n+ расчет данных графика и подсветка переработок
      VM --> Manager : отображает таблицу, график и анализ переработок
    end
  end

  deactivate VM
end

deactivate MainVM
@enduml
```
