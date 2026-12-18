# Лабораторная работа №3. Принципы проектирования на уровне методов и классов

## Титульный блок

| Поле | Значение |
|---|---|
| **Учащийся** | Ванюков Никита Алексеевич |
| **Группа** | РИС-23-4 |
| **Вариант** | Индивидуальный, по теме ВКР — «Помогатор» |
| **Ссылка на работу №1** | [Отчёт по ЛР №1](https://github.com/Nikitkaaav/VKR_Bloom_Labs/blob/lab1-report/Lab%20Work%20%E2%84%961/docs/lab1_report.md) |
| **Ссылка на работу №2** | [Отчёт по ЛР №2](https://github.com/Nikitkaaav/VKR_Bloom_Labs/blob/lab2-report/Lab%20Work%20%E2%84%962/docs/LAB_2_REPORT.md) |
| **Хранилище** | [VKR_Bloom_Labs](https://github.com/Nikitkaaav/VKR_Bloom_Labs) |
| **Выбранный вариант использования** | UC-02 [FR-04] «Проверить формулировку» |

**Тема:** Использование принципов проектирования на уровне методов и классов.

**Цель:** Получить опыт проектирования и реализации модулей с использованием принципов KISS, YAGNI, DRY, SOLID и других.

---

## Краткое описание выбранного варианта использования

Преподаватель вводит планируемый результат обучения (ПРО) и выбирает уровень таксономии Блума. Сценарий UC-02 выбран потому, что для проверки одной формулировки нужно распознать стоп-фразу, проверить начальный глагол и сопоставить глагол и объект с выбранным уровнем. Обработчик формы передаёт данные сервису формулировок, а правила проверки получают сведения из репозитория базы знаний. Если глаголу соответствует единственный другой уровень, преподаватель видит предложение перенести формулировку на этот уровень.

---

## Оглавление

1. [Диаграмма контейнеров](#1-диаграмма-контейнеров)
2. [Диаграмма компонентов](#2-диаграмма-компонентов)
3. [Диаграмма последовательности](#3-диаграмма-последовательности)
4. [Модель базы данных](#4-модель-базы-данных)
5. [Применение основных принципов разработки](#5-применение-основных-принципов-разработки)
6. [Дополнительные принципы разработки](#6-дополнительные-принципы-разработки)

---

## 1. Диаграмма контейнеров

На диаграмме контейнеров из работы №2 зелёной рамкой выделено веб-приложение «Помогатора», в котором реализована проверка формулировки ПРО.

![Диаграмма контейнеров](./Lab%20Work%20%E2%84%963/docs/c4/02-containers.png)

<details>
<summary>Исходник Mermaid</summary>

```mermaid
---
config:
  theme: neutral
  flowchart:
    htmlLabels: true
    wrappingWidth: 200
    nodeSpacing: 85
    rankSpacing: 80
---
flowchart TB
  teacher(["Преподаватель<br/>[Person]"])
  manager(["Администратор базы знаний<br/>[Person]"])
  customer(["Представитель ЦПЦО<br/>[Person]"])

  subgraph bloom["Помогатор · [System]"]
    web["Веб-приложение<br/>[Container: Web App]<br/>ASP.NET Core 8, Razor Pages"]
    ml["Пакетная обработка глаголов<br/>[Container: Batch]<br/>Python"]
    db[("База знаний<br/>[Container: Database]<br/>Microsoft SQL Server")]

    ml -->|HTTPS / REST · получить очередь и передать рекомендации| web
    web -->|SQL / TDS поверх TLS · чтение и запись| db
  end

  teacher -->|HTTPS · составляет ПРО| web
  manager -->|HTTPS · ведёт базу знаний| web
  customer -.->|HTTPS · просмотр ПРО в перспективе| web

  classDef actor fill:#eaf3fc,stroke:#45698c,color:#172638
  classDef container fill:#eaf3fc,stroke:#45698c,color:#172638
  class teacher,manager,customer actor
  class web,ml,db container
  classDef selected stroke:#165c43,stroke-width:4px
  class web selected
```

</details>

---

## 2. Диаграмма компонентов

![Диаграмма компонентов](./Lab%20Work%20%E2%84%963/docs/c4/03-components.png)

<details>
<summary>Исходник Mermaid</summary>

```mermaid
---
config:
  theme: neutral
  flowchart:
    htmlLabels: true
    wrappingWidth: 180
    nodeSpacing: 46
    rankSpacing: 42
---
flowchart TB
  teacher(["Преподаватель<br/>[Person]"])
  manager(["Администратор базы знаний<br/>[Person]"])
  customer(["Представитель ЦПЦО<br/>[Person]"])

  subgraph web["Веб-приложение · ASP.NET Core 8"]
    pages["Интерфейс и обработчики<br/>[Component] Razor Pages, JavaScript<br/>FR-01–FR-10, FR-12"]
    compose["Сервис формулировок<br/>[Component] C#<br/>FR-02–FR-05"]
    rules["Правила проверки и согласования<br/>[Component] C#<br/>FR-04, FR-05"]
    export["Сервис экспорта<br/>[Component] C# / OpenXML SDK<br/>FR-08"]
    admin["Сервис базы знаний<br/>[Component] C#<br/>FR-09, FR-10, FR-12"]
    notify["Публикатор решения модерации<br/>[Component] C#<br/>FR-10"]
    repo["Репозиторий базы знаний<br/>[Component] SqlClient (ЛР №3)<br/>FR-02–FR-05, FR-09–FR-12"]
    batch["Обработка очереди модерации<br/>[Component] C#<br/>FR-11"]
    client["API очереди модерации<br/>[Component] ASP.NET Core<br/>FR-11"]

    pages -->|вызов сервиса| compose
    pages -->|вызов сервиса| export
    pages -->|вызов сервиса| admin
    compose -->|вызов правил| rules
    compose -->|чтение справочников| repo
    rules -->|чтение словарей| repo
    admin -->|управление справочниками| repo
    admin -->|публикация в процессе| notify
    notify -->|сохранение решения| repo
    batch -->|чтение очереди и меток<br/>запись рекомендаций| repo
    client -->|вызов обработки очереди| batch
  end

  db[("База знаний<br/>[ContainerDb] SQL Server")]
  ml["Пакетная обработка глаголов<br/>[Container] Python"]

  repo -->|SQL / TDS поверх TLS| db
  ml -->|HTTPS / REST · получить очередь и передать рекомендации| client

  teacher -->|HTTPS · составляет ПРО| pages
  manager -->|HTTPS · ведёт базу знаний| pages
  customer -.->|HTTPS · просмотр ПРО в перспективе| pages

  classDef actor fill:#eaf3fc,stroke:#45698c,color:#172638
  classDef component fill:#f5faff,stroke:#7399bb,color:#172638
  classDef container fill:#eaf3fc,stroke:#45698c,color:#172638
  class teacher,manager,customer actor
  class pages,compose,rules,export,admin,notify,repo,batch,client component
  class db,ml container
  classDef selected stroke:#165c43,stroke-width:4px
  class pages,compose,rules,repo selected
```

</details>

| № | Компонент | Роль | Функциональное требование | Файл с кодом |
|---|---|---|---|---|
| [1] | Интерфейс и обработчики | Принимает данные формы и показывает результат | FR-04 | [Index.cshtml.cs](./Lab%20Work%20%E2%84%963/src/Pages/Index.cshtml.cs) |
| [2] | Сервис формулировок | Проверяет входные данные и передаёт формулировку на проверку по правилам | FR-04 | [FormulationService.cs](./Lab%20Work%20%E2%84%963/src/Application/FormulationService.cs) |
| [3] | Правила проверки и согласования | Для FR-04 проверяют начальную фразу, уровень глагола и ограничения объекта | FR-04 | [FormulationPolicy.cs](./Lab%20Work%20%E2%84%963/src/Domain/FormulationPolicy.cs) |
| [4] | Репозиторий базы знаний | Читает справочники SQL Server через Microsoft.Data.SqlClient | Поддерживает FR-04 | [SqlValidationLexicon.cs](./Lab%20Work%20%E2%84%963/src/Infrastructure/SqlValidationLexicon.cs) |

---

## 3. Диаграмма последовательности

Диаграмма показывает обработку запроса UC-02 «Проверить формулировку» от отправки формы до вывода результата преподавателю.

![Проверка формулировки](./Lab%20Work%20%E2%84%963/docs/sequence.png)

<details>
<summary>Исходник Mermaid</summary>

```mermaid
sequenceDiagram
  actor T as Преподаватель
  participant P as Интерфейс и<br/>обработчики
  participant S as Сервис<br/>формулировок
  participant R as Правила проверки<br/>и согласования
  participant K as Репозиторий<br/>базы знаний
  participant D as База знаний<br/>SQL Server
  T->>P: POST /?handler=Check<br/>(FormulationText, SelectedLevel)
  P->>P: OnPostCheckAsync(ct)
  P->>S: CheckAsync(text, selectedLevel, ct)
  S->>S: Formulation.TryCreate(text, selectedLevel)
  alt Ошибка ввода
    S-->>P: ValidationResult (InvalidInput)
  else Текст и уровень приняты
    S->>R: CheckAsync(formulation, ct)
    R->>K: ReadAsync(formulation.InitialWord, ct)
    K->>D: OpenAsync(ct)
    D-->>K: Соединение открыто
    K->>D: ExecuteReaderAsync(ct)<br/>@word = initialWord
    D-->>K: Уровни, стоп-фразы, объекты
    K-->>R: LexiconSnapshot
    loop До первого нарушения или конца списка
      R->>R: rule.Check(formulation, snapshot)
    end
    alt Все правила выполнены
      R-->>S: Correct
    else У глагола один другой уровень
      R-->>S: WrongVerbLevel и SuggestedLevel
    else Другое нарушение
      R-->>S: Код нарушения и сообщение
    end
    S-->>P: ValidationResult
  end
  P-->>T: HTTP 200, страница с результатом
```

</details>

**Пояснения к сценарию:**

Обработчик передаёт текст и выбранный уровень сервису формулировок. Если текст пуст или уровень выходит за пределы диапазона от 1 до 6, сервис возвращает ошибку до обращения к базе. В остальных случаях репозиторий получает из SQL Server уровни глагола, стоп-фразы и ограничения объектов. Правила выполняются до первого нарушения. Форма показывает подтверждение, сообщение об ошибке или рекомендуемый уровень.

---

## 4. Модель базы данных

![Модель базы знаний](./Lab%20Work%20%E2%84%963/docs/db-classes.png)

<details>
<summary>Исходник Mermaid</summary>

```mermaid
erDiagram
  BloomLevels ||--o{ ClassifiedVerbs : "уровень глагола"
  BloomLevels ||--o{ ObjectAllowedLevels : "допустимый уровень"
  ObjectTerms ||--o{ ObjectAllowedLevels : "допуски объекта"

  BloomLevels {
    tinyint Id PK "NOT NULL"
    nvarchar(60) Name UK "NOT NULL"
  }
  ClassifiedVerbs {
    int Id PK "NOT NULL IDENTITY"
    nvarchar(100) Word "NOT NULL, UQ вместе с LevelId"
    tinyint LevelId FK "NOT NULL, UQ вместе с Word"
  }
  ObjectTerms {
    int Id PK "NOT NULL IDENTITY"
    nvarchar(100) Text UK "NOT NULL"
  }
  ObjectAllowedLevels {
    int ObjectId PK,FK "NOT NULL, часть составного PK"
    tinyint LevelId PK,FK "NOT NULL, часть составного PK"
  }
  StopPhrases {
    int Id PK "NOT NULL IDENTITY"
    nvarchar(100) Text UK "NOT NULL"
  }
```

</details>

**Пояснения:**

Каждая запись в `ClassifiedVerbs` ссылается на один уровень из `BloomLevels`, а одному уровню может соответствовать любое число записей. Уникальность пары `(Word, LevelId)` позволяет связать глагол «сравнить» с уровнями 4 и 5 без дублирования пар. Для одного объекта из `ObjectTerms` допустимы разные уровни, и на каждом уровне могут встречаться разные объекты, поэтому связь «многие ко многим» реализована через `ObjectAllowedLevels`. Справочник `StopPhrases` хранит стоп-фразы, общие для всех уровней.

---

## 5. Применение основных принципов разработки

### 5.1 KISS — «делай проще»

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| KISS | [VerbLevelRule.cs](./Lab%20Work%20%E2%84%963/src/Domain/VerbLevelRule.cs) | `lexicon.VerbLevels.Contains(formulation.SelectedLevel)` | Достаточно сравнить выбранный уровень со списком утверждённых уровней глагола. |

### 5.2 YAGNI — «не понадобится — не делай»

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| YAGNI | [Index.cshtml](./Lab%20Work%20%E2%84%963/src/Pages/Index.cshtml) | `asp-page-handler="Check"` | Для проверки достаточно одной операции. Форма не зависит от экспорта и обучения модели. |

### 5.3 DRY — «не повторяйся»

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| DRY | [Formulation.cs](./Lab%20Work%20%E2%84%963/src/Domain/Formulation.cs) | `Tokenize(phrase)`, `MatchesAt(fragment, start)` | Стоп-фразы и объекты сравниваются с текстом по единым правилам нормализации и сравнения целых слов. |

### 5.4 SRP — принцип единственной ответственности

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| SRP | [SqlValidationLexicon.cs](./Lab%20Work%20%E2%84%963/src/Infrastructure/SqlValidationLexicon.cs) и [VerbLevelRule.cs](./Lab%20Work%20%E2%84%963/src/Domain/VerbLevelRule.cs) | `ReadAsync(initialWord, cancellationToken)` и `Check(formulation, lexicon)` | Запрос к SQL Server можно изменить независимо от правила проверки уровня глагола. |

### 5.5 OCP — принцип открытости/закрытости

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| OCP | [FormulationPolicy.cs](./Lab%20Work%20%E2%84%963/src/Domain/FormulationPolicy.cs) и [Program.cs](./Lab%20Work%20%E2%84%963/src/Program.cs) | `IEnumerable<IValidationRule> rules` | Новое правило можно зарегистрировать в DI. Цикл применения правил остаётся прежним. |

### 5.6 LSP — принцип подстановки Барбары Лисков

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| LSP | [StopPhraseRule.cs](./Lab%20Work%20%E2%84%963/src/Domain/StopPhraseRule.cs), [ObjectLevelRule.cs](./Lab%20Work%20%E2%84%963/src/Domain/ObjectLevelRule.cs) | `ValidationResult? Check(Formulation formulation, LexiconSnapshot lexicon)` | Любое правило возвращает первое найденное нарушение либо `null`, сохраняя исходные данные. Обработчику не нужно определять тип правила. |

### 5.7 ISP — принцип разделения интерфейсов

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| ISP | [IValidationLexicon.cs](./Lab%20Work%20%E2%84%963/src/Domain/IValidationLexicon.cs) | `ReadAsync(string initialWord, CancellationToken cancellationToken)` | Правила получают данные через узкий контракт чтения. Операции изменения справочников в нём отсутствуют. |

### 5.8 DIP — принцип инверсии зависимостей

| Принцип | Где | Фрагмент | Что даёт |
|---|---|---|---|
| DIP | [FormulationPolicy.cs](./Lab%20Work%20%E2%84%963/src/Domain/FormulationPolicy.cs) и [Program.cs](./Lab%20Work%20%E2%84%963/src/Program.cs) | `AddScoped<IValidationLexicon, SqlValidationLexicon>()` | Политика зависит от интерфейса справочника. Конкретное подключение SQL Server выбирается при регистрации зависимостей. |

---

## 6. Дополнительные принципы разработки

### 6.1 BDUF — масштабное проектирование прежде всего

**Что это:** BDUF предполагает детальную проработку всей системы до начала реализации.  
**Применимость в проекте:** Для UC-02 достаточно определить порядок проверок и состав данных, которые возвращает справочник.  
**Заключение:** отклоняем, поскольку устройство очереди модерации и дообучения модели не влияет на проверку утверждённых глаголов.

### 6.2 SoC — разделение ответственности

**Что это:** SoC разделяет задачи программы между компонентами.  
**Применимость в проекте:** Страница принимает ввод, правила определяют причину ошибки, а репозиторий читает справочники.  
**Заключение:** применяем, поскольку изменение способа чтения данных не требует переработки формы.

### 6.3 MVP — минимально жизнеспособный продукт

**Что это:** MVP представляет собой минимальную версию продукта, с которой пользователь может решить конкретную задачу.  
**Применимость в проекте:** Преподаватель вводит ПРО, выбирает уровень и получает результат проверки.  
**Заключение:** применяем, поскольку пользу проверки можно оценить до реализации экспорта и администрирования.

### 6.4 PoC — доказательство концепции

**Что это:** PoC позволяет проверить осуществимость технического решения на ограниченном примере.  
**Применимость в проекте:** Для глагола «анализировать» в справочнике указан уровень 4. При выборе уровня 2 система предлагает уровень 4.  
**Заключение:** применяем, чтобы проверить возможность рекомендации уровня для известного глагола без вызова ML-модели.
