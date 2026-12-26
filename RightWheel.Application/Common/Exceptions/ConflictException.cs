namespace RightWheel.Application.Сommon.Exceptions
{
    public class ConflictException : AppException
    {
        private ConflictException(string errorCode, string message) : base(errorCode, message) { }

        public static ConflictException ExistsOrderWithPart(long partId) =>
            new ConflictException("EXISTS_ORDER_WITH_DELETED_PART_CONFLICT", $"Нельзя удалить запчасть с id {partId}! Существуют заявки с этой запчастью");

        public static ConflictException QuantityOrderItemMoreThanRemain(string name) =>
            new ConflictException("QUANTITY_MORE_THAN_REMAIN", $"Не удалось оформить заказ. Количество товара с именем {name} в заказе больше чем остаток на складе");

        public static ConflictException CancelCancelledOrCompletedOrder(long orderId) =>
            new ConflictException("CANCEL_CANCELLED_OR_COMPLETED_ORDER", "Нельзя отменить заявку, которая уже отменена или выполнена");

        public static ConflictException DeleteCategoryWithSubCategories(long categoryId) =>
            new ConflictException("DELETE_CATEGORY_WITH_SUBCATEGORIES", "Нельзя удалить категорию с существующими подкатегориями.");

        public static ConflictException SetStatuOfCancelledOrCompletedOrder(long orderId) =>
            new ConflictException("CANCEL_CANCELLED_OR_COMPLETED_ORDER", "Нельзя изменить статус заявки, которая отменена или выполнена");

    }
}
