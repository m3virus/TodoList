using System;
using System.Collections.Generic;
using System.Text;
using Todolist.Domain.Common.Enums;

namespace Todolist.Infrastructure.Common.Dtos
{
    internal record GetTodoItemDto(Guid id, StatusEnum status, string title, string description)
    {
    }
}
