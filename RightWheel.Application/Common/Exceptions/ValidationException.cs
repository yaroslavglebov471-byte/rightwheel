namespace RightWheel.Application.Сommon.Exceptions
{
    public class ValidationException : AppException
    {
        private ValidationException(string errorCode, string message) : base(errorCode, message) { }

        public static ValidationException NonexistentСategoryIds() =>
            new ValidationException("NON_EXISTENT_CATEGORY_IDS", "Переданы несуществующие id категорий");
        public static ValidationException NonexistentCarsIds() =>
            new ValidationException("NON_EXISTENT_CARS_IDS", "Переданы несуществующие id машин");
        public static ValidationException UnknownParts() =>
            new ValidationException("UNKNOWN_PARTS", "Некоторые детали не найдены");
        public static ValidationException NotexistentStatus() =>
            new ValidationException("NON_EXISTENT_STATUS", "Передан несуществующий статус");
        public static ValidationException WrongContentType() =>
            new ValidationException("WRONG_CONTENT_TYPE", "Для загрузки файла выбран неправильный тип контента");
        public static ValidationException WrongFileSize() =>
            new ValidationException("WRONG_FILE_SIZE", "Размер файла должен быть больше 0 и не больше 5 МБ");
    }
}
