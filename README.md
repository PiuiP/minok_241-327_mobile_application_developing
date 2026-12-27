# MP_241-327_C#

## Информация о студенте
- **ФИО:** Минок Алина Алексеевна
- **Группа:** 241-327 (Системная и программная инженерия, 3 курс, 1 семестр)

## Информация о курсе
- **Дисциплина:** Разработка мобильных приложений
- **Год:** 2026
- **Учебное заведение:** Московский Политех
- **Преподаватель:** Васильев Денис Борисович

Здесь лежат два независимых проекта, у каждого своё решение, свои тесты и своя документация.

| Проект | Что это | Папка |
|---|---|---|
| **PhotoGeoEditor** | Курсовой проект (тема №27): просмотр и редактор положения фотографий на карте по GPS из Exif | [PhotoGeoEditor/](PhotoGeoEditor/) |
| **FlashCards** | Второй проект: карточки для запоминания (свободная тема) | [FlashCards/](FlashCards/) |

Оба написаны на C# 14 / .NET 10 в Visual Studio 2026. Идея везде одна: вся логика вынесена в библиотеку классов (`*.Core`), а консольная программа и окно Windows Forms только вызывают её. Поэтому те же классы можно подключить и к WPF, и к вебу, и к MAUI.

## Документация

- Пояснительная записка к курсовому проекту: [PhotoGeoEditor/docs/Пояснительная\_записка\_PhotoGeoEditor (1).docx](PhotoGeoEditor/docs/Пояснительная_записка_PhotoGeoEditor%20%281%29.docx)
- Описание PhotoGeoEditor (структура, горячие клавиши): [PhotoGeoEditor/docs/PhotoGeoEditor.md](PhotoGeoEditor/docs/PhotoGeoEditor.md)
- Описание FlashCards: [FlashCards/docs/FlashCards.md](FlashCards/docs/FlashCards.md)
- Демонстрация в Jupyter: [PhotoGeoEditor/demo.ipynb](PhotoGeoEditor/demo.ipynb) и [FlashCards/FlashCards_demo.ipynb](FlashCards/FlashCards_demo.ipynb)
- README проектов: [PhotoGeoEditor/README.md](PhotoGeoEditor/README.md), [FlashCards/README.md](FlashCards/README.md)

## Что требовалось по заданию и где это в коде

- библиотека классов для повторного использования: `PhotoGeoEditor.Core`, `FlashCards.Core`;
- объекты, свойства, события, коллекции, наследование, интерфейсы: `ObservableObject`, `PhotoItem`, `Card`, `Deck`, `ObservableCollection`, `IGeoMetadataService`, `IDeckManager`, `ISerializable`;
- графический интерфейс: проекты `*.WinForms` и `FlashCards.App`;
- параметры командной строки: консольные проекты и `--file` / `--help` у FlashCards;
- настройки (тема и др.), режимы работы, горячие клавиши и справка по F1;
- сохранение и загрузка состояния приложения в файл (JSON);
- тесты xUnit, демонстрация в Jupyter.
