<img width="1649" height="1627" alt="ZLTDJoD74BtFhsXnmefn5EM6vDMkKBJQGwH8X1kNmUxT7SMUiMRQ9DoC2VcGL_9bfLmIRNBEnNZnOcom9Nv1zr_8Bychckxvi8S446QwgwlczQjNrUtdYV9ZrUzsF1MeZXH71ryqXFvBh_IDljOJVQ_dUYOmcD3G_Apduf_1Uu7175CVpG2VT_YT2BtMAtEkbte6uqfFiNg8vwL" src="https://github.com/user-attachments/assets/dcdb9be8-428a-4858-9854-4f58d0e541d1" />

```plantuml
@startuml
title UC1. Создание задачи — диаграмма последовательности
autonumber
hide footbox

actor Руководитель as Manager
boundary "GUI\nраздел «Задачи» / диалог создания" as GUI
control SessionService as Session
control TaskService as Service
database UserStorage as Users
database TaskStorage as Storage
entity TaskItem as Task
participant ProposedState as Proposed

== Проверка прав при нажатии ==
Manager -> GUI : нажимает «Создать задачу»
activate GUI
GUI -> Session : RequireRole(MANAGER)
activate Session

alt текущая роль не MANAGER
    Session --> GUI : исключение UnauthorizedAccessException
    deactivate Session
    GUI --> Manager : warning-окно «Недостаточно прав»\n(форма не открывается)
else руководитель
    Session --> GUI : currentUser (роль MANAGER)
    deactivate Session

    == Подготовка формы ==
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
    Session --> Service : currentUser (роль MANAGER)
    deactivate Session
    Service -> Service : валидация обязательных полей,\nпроверка дубликата названия

    alt поля не заполнены / дата в прошлом
        Service --> GUI : ошибка валидации
        GUI --> Manager : сообщение об ошибке,\nвведенные данные сохранены
    else найдена задача с таким названием
        Service --> GUI : DuplicateTaskTitleException
        GUI --> Manager : диалог «Создать задачу\nс таким названием?»
        alt руководитель отменяет
            GUI --> Manager : форма остается открытой,\nзадача не создается
        else руководитель подтверждает
            GUI -> Service : CreateTask(...,\nallowDuplicate = true)
            activate Service
            Service -> Task : new TaskItem(...,\nassigneeId, creatorId)
            loop для каждого прикрепленного файла
                Service -> Task : AddAttachment(att)
            end
            Service -> Storage : AddTask(task)
            Storage --> Service : задача сохранена
            Service --> GUI : task
            deactivate Service
            GUI --> Manager : задача в списке созданных
        end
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
    deactivate Service
end
deactivate GUI

note right of Session
  Роль проверяется дважды:
  1) при нажатии «Создать задачу» —
     форма не открывается без прав;
  2) внутри TaskService.CreateTask —
     защита на уровне сервиса (шаг 4 UC1).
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
