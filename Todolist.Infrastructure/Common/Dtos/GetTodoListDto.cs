using System;
using System.Collections.Generic;
using System.Text;
using Todolist.Domain.Common.Enums;

namespace Todolist.Infrastructure.Common.Dtos
{
    internal record GetTodoListDto(Guid id, StatusEnum status, string title)
    {
    }
}
