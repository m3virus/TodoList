using System;
using System.Collections.Generic;
using System.Text;
using Todolist.Domain.Entities;
using Todolist.Domain.Repositories;

namespace Todolist.Infrastructure.Repositories
{
    internal class TodolistRepository : ITodolistRepository
    {
        private readonly string _pathFile = "todo.csv";
        public async Task CreateTodolistAsync(TodoItem entry)
        {
            var newLine = ToCsv(entry);
            await File.AppendAllTextAsync(_pathFile, newLine + Environment.NewLine);
        }

        public async Task DeleteTodolistAsync(Guid id)
        {
            if(!File.Exists(_pathFile))
                throw new FileNotFoundException("We couldn't find the file");

            var lines = await File.ReadAllLinesAsync(_pathFile);

            var remainingLines = lines
            .Where(line => !line.StartsWith(id.ToString()))
            .ToList();

            await File.WriteAllLinesAsync(_pathFile, remainingLines);
        }

        public async Task<List<TodoItem>> GetTodolistAsync(DateTime creatDate)
        {
            throw new NotImplementedException();
        }

        public Task<TodoItem> GetTodolistByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateTodolistAsync(TodoItem entry)
        {
            throw new NotImplementedException();
        }


        private string ToCsv(TodoItem todo)
        {
            return $"{todo.Id},{todo.Title},{todo.Description},{todo.CreateDate:o},{todo.Status}";
        }

        private TodoItem FromCsv(string line)
        {
            var parts = line.Split(',');

            return new TodoItem(
                parts[1],
                parts[2],
                DateTime.Parse(parts[3]))
            {
                // چون private set داری:
                // یا constructor مخصوص Load
            };
        }
    }
}
