# Document Type Reminder

## English

This extension validates the document type when creating outgoing documents.

If the "Object Number" field is filled in, the document can only be created when the document type is either **"Letter"** or **"Letter During Construction"**.

The extension performs validation when the user clicks the **Create** button. If the document type is not specified, an incorrect type is selected, or multiple document types are assigned simultaneously, the creation process is blocked and a warning message is displayed.

The validation is based on explicitly configured reference item identifiers and may require adjustment when migrating to another database.

---

## Русский

Данное расширение предназначено для проверки вида документа при создании исходящих документов.

Если заполнено поле **"Номер объекта"**, создание документа разрешается только при указании одного из видов документа:
- **"Письмо"**
- **"Письмо в период строительства"**

Проверка выполняется в момент нажатия кнопки **"Создать"**. Если вид документа не указан, указан неверно или одновременно выбраны оба допустимых значения, создание документа блокируется и выводится предупреждение.

Проверка основана на явно заданных идентификаторах элементов справочника, поэтому при смене базы данных может потребоваться актуализация настроек расширения.

![Визуальное описание](FOR_README.png)
