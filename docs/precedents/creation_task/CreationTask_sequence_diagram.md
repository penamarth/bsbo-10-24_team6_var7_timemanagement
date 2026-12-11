<img width="1649" height="1627" alt="ZLTDJoD74BtFhsXnmefn5EM6vDMkKBJQGwH8X1kNmUxT7SMUiMRQ9DoC2VcGL_9bfLmIRNBEnNZnOcom9Nv1zr_8Bychckxvi8S446QwgwlczQjNrUtdYV9ZrUzsF1MeZXH71ryqXFvBh_IDljOJVQ_dUYOmcD3G_Apduf_1Uu7175CVpG2VT_YT2BtMAtEkbte6uqfFiNg8vwL" src="https://github.com/user-attachments/assets/dcdb9be8-428a-4858-9854-4f58d0e541d1" />

```plantuml
@startuml
title UC1. Создание задачи — диаграмма последовательности
autonumber
hide footbox

actor Руководитель as Manager
boundary "GUI\nформа создания задачи" as GUI
control SessionService as Session
control TaskService as Service
database UserStorage as Users
database TaskStorage as Storage
entity TaskItem as Task
participant ProposedState as Proposed

== Подготовка формы ==
Manager -> GUI : открывает раздел «Задачи»,\nнажимает «Создать задачу»
activate GUI
GUI -> Users : GetEmployees()
activate Users
Users --> GUI : список сотрудников
deactivate Users
GUI --> Manager : форма новой задачи\n(поля + список исполнителей)

== Заполнение формы ==
Manager -> GUI : заполняет название, описание,\nсрок, выбирает исполнителя

opt прикрепление файлов
    Manager -> GUI : «Прикрепить файл»
    GUI --> Manager : список прикрепленных файлов
end

== Сохранение задачи ==
Manager -> GUI : нажимает «Сохранить»
GUI -> Service : CreateTask(title, description,\ndeadline, assigneeId, files)
activate Service
Service -> Session : RequireRole(MANAGER)
activate Session

alt пользователь не руководитель
    Session --> Service : исключение: нужна роль MANAGER
    deactivate Session
    Service --> GUI : отказ в доступе
    GUI --> Manager : сообщение об ошибке
else руководитель
    Session --> Service : currentUser (роль MANAGER)
    deactivate Session
    Service -> Service : валидация обязательных полей
    alt поля не заполнены / дата в прошлом
        Service --> GUI : ошибка валидации
        GUI --> Manager : подсветка полей,\nвведенные данные сохранены
    else данные корректны
        Service -> Task : new TaskItem(...,\nassigneeId, creatorId)
        activate Task
        Task -> Proposed : начальное состояние
        loop для каждого прикрепленного файла
            create entity Attachment as Att
            Service -> Att : new Attachment(file)
            Service -> Task : AddAttachment(att)
        end
        Service -> Storage : AddTask(task)
        Storage --> Service : задача сохранена
        deactivate Task
        Service --> GUI : task
        GUI --> Manager : задача в списке созданных,\nстатус «Предложена»
    end
end
deactivate Service
deactivate GUI

note right of Session
  Сервис сессии контекста
  «Пользователи и доступ»:
  RequireRole() проверяет роль
  текущего пользователя.
end note

note over Task, Proposed
  Новая задача всегда стартует
  в состоянии ProposedState.
  Дальнейшие переходы — UC3.
end note

note over Manager, Storage
  Созданная задача появится
  в разделе «Мои задания»
  исполнителя — см. UC3.
end note

@enduml
```
