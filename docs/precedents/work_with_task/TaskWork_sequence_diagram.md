<img width="1819" height="2999" alt="pLZDRXit4BxlKn0-sO3Z7jfJ01T9dJJmeKM0rBTSrX8T2vLsXTNQZM-oLQDfayP04A2NjacHOo-oOaLhov80Fm7t5Vea_MP8xh_yqpP0OyHUBZd3uVny_6RlT48t27TQJITiX4qfDjO-NH7ghUghOpMD3rHVnFj2ZJ0-mV-9YjHGdOk_kgy5NaHu" src="https://github.com/user-attachments/assets/813e69b1-eee3-43b6-a807-99b05716132f" />

```plantuml
@startuml
title UC3. Работа с заданием — диаграмма последовательности
autonumber
hide footbox

actor Сотрудник as Emp
boundary "GUI\nсписок и карточка задания" as GUI
control SessionService as Session
control TaskService as Service
database TaskStorage as Storage
database UserStorage as Users
entity TaskItem as Task
participant "state : ITaskState" as State

== Открытие списка заданий ==
Emp -> GUI : открывает раздел «Мои задания»
activate GUI
GUI -> Service : GetMyTasks()
activate Service
Service -> Session : GetCurrentUser()
activate Session
Session --> Service : currentUser
deactivate Session
Service -> Storage : GetByAssignee(currentUser.Id)
Storage --> Service : список заданий
Service --> GUI : задания
deactivate Service

loop для каждой задачи в списке
    GUI -> Users : GetUser(AssigneeId)
    activate Users
    Users --> GUI : ФИО исполнителя
    deactivate Users
end

alt список пуст
    GUI --> Emp : сообщение «нет назначенных заданий»
else есть задания
    GUI --> Emp : список: название, статус,\nисполнитель, срок
end

== Открытие карточки ==
Emp -> GUI : выбирает задание из списка
GUI -> Service : GetTask(taskId)
activate Service
Service -> Storage : GetTask(taskId)
Storage --> Service : task
Service --> GUI : task
deactivate Service
GUI --> Emp : карточка: описание, срок,\nстатус, файлы

== Начало выполнения ==
Emp -> GUI : «Начать выполнение»
GUI -> Service : ActivateTask(taskId)
activate Service
Service -> Storage : GetTask(taskId)
Storage --> Service : task
Service -> Task : Activate()
activate Task
Task -> State : Activate(this)
note right of State
  Вызывается метод того состояния,
  в котором задача находится сейчас.
end note
alt состояние ProposedState
    State -> Task : SetState(new ActiveState())
    Task --> Service : статус «В работе»
else состояние ActiveState
    State --> Service : уже в работе — без изменений
else состояние DoneState
    State --> Service : отказ: завершенную\nнельзя вернуть в работу
end
deactivate Task
Service --> GUI : результат
deactivate Service
GUI --> Emp : обновленный статус

== Уточнение задания ==
opt редактирование описания
    Emp -> GUI : изменяет текст описания\nв карточке, «Сохранить описание»
    GUI -> Service : EditDescription(taskId, text)
    activate Service
    Service -> Storage : GetTask(taskId)
    Storage --> Service : task
    Service -> Task : EditDescription(text)
    note over Service, Storage
      In-memory: объект уже в хранилище
      и меняется по ссылке — отдельный
      вызов Save/Update не нужен.
    end note
    Service --> GUI : ok
    deactivate Service
    GUI --> Emp : обновленное описание в карточке
end

opt добавление файлов
    Emp -> GUI : «Добавить файл», выбирает файл
    GUI -> Service : AttachFile(taskId, filePath)
    activate Service
    Service -> Storage : GetTask(taskId)
    Storage --> Service : task
    create entity Attachment as Att
    Service -> Att : new Attachment(filePath)
    note right of Att
      FileName и Path заполняются
      из переданного пути.
    end note
    Service -> Task : AddAttachment(att)
    Service --> GUI : ok
    deactivate Service
    GUI --> Emp : обновленный список файлов
end

== Завершение ==
Emp -> GUI : «Завершить задание»
GUI -> Service : CompleteTask(taskId)
activate Service
Service -> Storage : GetTask(taskId)
Storage --> Service : task
Service -> Task : Complete()
activate Task
Task -> State : Complete(this)
alt состояние ActiveState
    State -> Task : SetState(new DoneState())
    Task --> Service : статус «Завершена»
else состояние ProposedState
    State --> Service : исключение: сначала начать выполнение
else состояние DoneState
    State --> Service : исключение: задание уже завершено ранее
end
deactivate Task
Service --> GUI : результат
deactivate Service
GUI --> Emp : подтверждение или сообщение об отказе
deactivate GUI

ref over Emp, GUI
  Вкладка «Учет времени» в карточке задания —
  см. диаграмму UC4 «Учет затраченного
  рабочего времени»
end ref

note over Task, State
  Паттерн State: TaskItem делегирует переход
  текущему состоянию. Допустимость перехода
  решает состояние, а не сервис —
  поэтому ветки alt живут внутри состояний.
end note

@enduml
```
