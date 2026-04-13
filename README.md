# MADS-CINEMA-2

## О проекте

**MADS-CINEMA-2** — это desktop-приложение для работы с каталогом фильмов, разработанное на **C#**, **.NET 8** и **Avalonia UI** с использованием паттерна **MVVM**.

### Основная идея
Приложение позволяет:
- просматривать список фильмов;
- искать фильмы по названию;
- фильтровать фильмы по автору;
- фильтровать фильмы по дате выхода;
- добавлять новые фильмы;
- добавлять новых авторов;
- отмечать фильмы как избранные;
- просматривать недавно просмотренные фильмы.

---

## Пример форматирования

### Выделение текста
*Это курсив*  
**Это жирный текст**  
***Это жирный курсив***  
~~Это зачеркнутый текст~~  
<ins>Это подчеркнутый текст</ins>

---

## Пример цитаты
> «MADS-CINEMA-2» — учебный проект для изучения Avalonia UI, MVVM и организации работы с коллекцией фильмов.

---

## Технологии

### Используемый стек
- C#
- .NET 8
- Avalonia UI
- CommunityToolkit.Mvvm
- MVVM
- In-Memory Repository

### Структура проекта
1. **Models**
   - `Film`
   - `Author`
2. **Repositories**
   - `IFilmRepository`
   - `InMemoryFilmRepository`
3. **ViewModels**
   - `MainWindowViewModel`
   - `AddFilm`
   - `AddActor`
   - `FavoritesViewModel`
   - `RecentViewModel`
4. **Views**
   - `MainWindow`
   - `AddFilmView`
   - `AddActorView`
   - `FavoritesView`
   - `RecentView`

---

## Возможности приложения

### Что умеет программа
- Поиск фильма по названию
- Фильтрация по автору
- Фильтрация по дате
- Сброс выбранных фильтров
- Добавление фильма
- Добавление автора
- Просмотр избранных фильмов
- Просмотр недавно открытых фильмов

### Внутренний список
- Раздел **фильтрации** включает:
  - поиск по названию;
  - выбор автора;
  - выбор даты;
  - очистку одного фильтра;
  - полный сброс фильтров.

---

## Чек-лист проекта

- [x] Реализованы модели
- [x] Реализован репозиторий
- [x] Использован паттерн MVVM
- [x] Есть экран добавления фильма
- [x] Есть экран добавления автора
- [x] Есть экран избранного
- [x] Есть экран недавних просмотров
- [x] Есть README-файл с Markdown-оформлением
- [ ] Есть оценка за эту практическую

---

## Ссылки

- [Репозиторий проекта](https://github.com/bubus1kk/MADS-CINEMA-2)
- [Документация Avalonia UI](https://docs.avaloniaui.net/)
- [Документация .NET](https://learn.microsoft.com/dotnet/)
- [Мудл](https://moodle.ngknn.ru/)
- [Мой тг (запрещенка угу)](https://t.me/Bubus1kk)

---

## Картинки

### Изображение из проекта
![Placeholder](https://raw.githubusercontent.com/bubus1kk/MADS-CINEMA-2/main/Assets/placeholder.jpg)

### Логотип технологии
![Avalonia Logo](https://avatars.mds.yandex.net/i?id=d015662be11bcb3e8240871d110b6f02d719e81c-8358323-images-thumbs&n=13)

---

## Пример кода

### Модель фильма
```csharp
public class Film
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; } = DateTime.Now;
    public string Description { get; set; } = string.Empty;
    public Author? Authors;
    public string Genre { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public DateTime? LastViewed { get; set; }

    public void MarkAsViewed()
    {
        LastViewed = DateTime.Now;
    }

    public void ToggleFavorite()
    {
        IsFavorite = !IsFavorite;
    }
}
```

---

## Таблица

| Компонент | Назначение |
|---|---|
| `Film` | Хранит информацию о фильме |
| `Author` | Хранит информацию об авторе |
| `IFilmRepository` | Описывает контракт для работы с фильмами |
| `InMemoryFilmRepository` | Реализует хранение данных в памяти |
| `MainWindowViewModel` | Управляет логикой главного окна |
| `FavoritesViewModel` | Отвечает за избранные фильмы |
| `RecentViewModel` | Отвечает за недавно просмотренные фильмы |

---

## Установка и запуск

### Шаги запуска
1. Склонировать репозиторий:
   ```bash
   git clone https://github.com/bubus1kk/MADS-CINEMA-2.git
   ```

2. Перейти в папку проекта:
   ```bash
   cd MADS-CINEMA-2
   ```

3. Открыть решение в Visual Studio или JetBrains Rider.

4. Восстановить зависимости и запустить проект.

---

## Итог

**MADS-CINEMA-2** — это учебный проект, демонстрирующий:
- работу с **Avalonia UI**;
- применение паттерна **MVVM**;
- использование **репозитория**;
- организацию моделей, представлений и ViewModel;
- базовые возможности приложения для управления коллекцией фильмов.

---

### Авторский комментарий
~~Проект не является финальной коммерческой системой~~  
**Проект предназначен для учебной практики и демонстрации архитектуры приложения.**
