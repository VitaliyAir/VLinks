using VLinks.Domain.Abstractions;

namespace VLinks.Domain.Errors
{
    public static class VFolderErrors
    {
        public static Error NotFound(Guid id) => new(
            "VFolder.NotFound",
            $"Папка с идентификатором '{id}' не найдена");

        public static readonly Error ParentNotFound = new(
            "VFolder.ParentNotFound",
            "Родительская папка не найдена");

        public static readonly Error ParentIsSelf = new(
            "VFolder.ParentIsSelf",
            "Папка не может быть родителем самой себя");

        public static readonly Error CircularReference = new(
            "VFolder.CircularReference",
            "Перемещение создаст циклическую ссылку в иерархии папок");

        public static readonly Error NameTaken = new(
            "VFolder.NameTaken",
            "Папка с таким названием уже есть на этом уровне");

        public static readonly Error NotEmpty = new(
            "VFolder.NotEmpty",
            "Нельзя удалить папку, пока в ней или во вложенных папках есть ссылки (включая архивные)");

        public static readonly Error ReorderMismatch = new(
            "VFolder.ReorderMismatch",
            "Список сортировки не совпадает с набором папок");
    }
}
