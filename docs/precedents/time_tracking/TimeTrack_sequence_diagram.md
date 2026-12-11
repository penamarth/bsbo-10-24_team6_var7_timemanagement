<img width="1843" height="2231" alt="jLXFJnjN4B_lfnXn0jNGIEaXeY9AHAC8gQU6I3taik0NiB1tqNfDomr3cZyA3LALzjYgIcwv6CSEniP6uXEy_Ghv9FtDl7sxRnTC4ga9KLY_dPatVtxpct7kD6C_YbkDkXVNuhgYXylVBP1-appJ_MIVz8dk9Fl97lx5WHxZPwBVwmdnaJxM4pdc0zt5KL-VYTI0Fkwz9jtJ0qY" src="https://github.com/user-attachments/assets/843d9d9a-09ba-45da-95f8-4cc9723d5207" />


```plantuml
@startuml
title UC4. Учет затраченного рабочего времени — диаграмма последовательности
autonumber
hide footbox

actor Сотрудник as Emp
boundary "GUI\nвкладка «Учет времени»" as GUI
control SessionService as Session
control TimeTrackingService as Service
database TaskStorage as Tasks
database TimeEntryStorage as Entries
entity TaskItem as Task
participant "state : ITaskState" as State

== Открытие вкладки ==
Emp -> GUI : открывает вкладку «Учет времени»\nв карточке задания
activate GUI
GUI -> Service : GetTimeEntries(taskId)
activate Service
Service -> Entries : GetByTask(taskId)
activate Entries
Entries --> Service : записи времени (TimeEntry)
deactivate Entries
Service --> GUI : записи
deactivate Service
GUI --> Emp : таблица записей (№, тип,\nдата, часы, автор) + форма добавления
note right of GUI
  Форма добавления активна только
  при статусе «В работе»;
  таблица видна всегда.
  Если записей еще нет — таблица пуста.
end note

== Добавление записи ==
note over Emp, GUI
  При отмене добавления вызовов нет —
  данные формы отбрасываются.
  При нескольких записях блок
  повторяется для каждой.
end note
Emp -> GUI : вводит часы, выбирает тип\nактивности и дату, «Добавить запись»
GUI -> Service : LogTime(taskId, date, hours, activityType)
activate Service
Service -> Session : GetCurrentUser()
activate Session
Session --> Service : currentUser (author)
deactivate Session
Service -> Tasks : GetTask(taskId)
Tasks --> Service : task
Service -> Task : CanLogTime()
activate Task
Task -> State : CanLogTime()
State --> Task : true только у ActiveState
Task --> Service : bool
deactivate Task
Service -> Entries : GetByAuthorAndDate(author.Id, date)
Entries --> Service : записи автора за этот день
Service -> Service : проверки: поля заполнены, часы > 0,\nдата не старше 3 дней,\nсумма автора за дату + новые ≤ 8

alt не все поля заполнены / часы ≤ 0
    Service --> GUI : ошибка валидации
    GUI --> Emp : подсветка незаполненных полей
else задание не в статусе «В работе»
    Service --> GUI : отказ
    GUI --> Emp : «списывать можно только\nна задание в работе»
else дата старше 3 дней
    Service --> GUI : отказ
    GUI --> Emp : «не более чем за 3 последних дня»
else лимит 8 ч превышен
    Service --> GUI : отказ
    GUI --> Emp : «за эту дату можно\nсписать еще X ч»
else все проверки пройдены
    create entity TimeEntry as Entry
    Service -> Entry : new TimeEntry(taskId,\nauthorId, date, hours, activityType)
    Service -> Entries : AddEntry(entry)
    Entries --> Service : ok
    note over Service, Entries
      TimeEntry — корень собственного агрегата,
      сохраняется в TimeEntryStorage контекста
      учета времени и связан с задачей по TaskId.
    end note
    Service --> GUI : запись
    GUI --> Emp : запись появилась в таблице
end
deactivate Service

== Удаление записи ==
opt удаление ошибочной записи
    Emp -> GUI : выбирает запись, «Удалить»
    GUI -> Service : DeleteTimeEntry(taskId, entryId)
    activate Service
    Service -> Entries : RemoveEntry(entryId)
    Entries --> Service : ok
    Service --> GUI : обновленная таблица
    deactivate Service
    GUI --> Emp : запись убрана,\nсумма пересчитана
end
deactivate GUI

note over Task, State
  Правило «списывать можно только на активную
  задачу» выражено через State: CanLogTime()
  возвращает true только у ActiveState.
end note

@enduml

```
