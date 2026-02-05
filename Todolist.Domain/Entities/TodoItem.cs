using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Todolist.Domain.Common.Enums;

namespace Todolist.Domain.Entities
{
    public class TodoItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreateDate { get; private set; }
        public StatusEnum Status { get; private set; }


        public TodoItem(string title, string description, DateTime createDate)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
                throw new ArgumentNullException("Title or description are null");

            this.Title = title;
            this.Description = description;
            this.Id = Guid.NewGuid();
            this.Status = StatusEnum.InProgress;
        }

        public void Completed()
        {
            if (this.Status == StatusEnum.Completed)
                throw new InvalidOperationException("Task completed already");
            this.Status = StatusEnum.Completed;
        }
    }
}
