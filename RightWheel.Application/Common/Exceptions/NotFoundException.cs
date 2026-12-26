namespace RightWheel.Application.Сommon.Exceptions
{
    public class NotFoundException : AppException
    {
        private NotFoundException(string errorCode, string message)
            : base(errorCode, message) {}

        public static NotFoundException Part(long id) =>
            new NotFoundException("NOT_FOUND_PART", $"Запчасть с id {id} не найдена");

        public static NotFoundException Car(long id) =>
            new NotFoundException("NOT_FOUND_CAR", $"Конфигурация машины с id {id} не найдена");

        public static NotFoundException Order(long id) =>
            new NotFoundException("NOT_FOUND_ORDER", $"Заявка с id {id} не найдена");

        public static NotFoundException Category(long id) =>
            new NotFoundException("NOT_FOUND_CATEGORY", $"Категория с id {id} не найдена");

        public static NotFoundException Image(long id) =>
            new NotFoundException("NOT_FOUND_IMAGE", $"Картинка с id {id} не найдена");
    }
}
