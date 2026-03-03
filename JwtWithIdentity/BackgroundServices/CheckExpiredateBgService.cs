using JwtWithIdentity.Datas;
using JwtWithIdentity.Services.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.BackgroundServices
{
    public class CheckExpiredateBgService : BackgroundService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly IEmailService _emailService;

        public CheckExpiredateBgService(IDbContextFactory<AppDbContext> dbContextFactory, IEmailService emailService)
        {
            _dbContextFactory = dbContextFactory;
            _emailService = emailService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var dbContext = await _dbContextFactory.CreateDbContextAsync())
                {
                    var todosWithUsers = await dbContext.ToDoItems
                        .Include(t => t.User)
                        .Where(t => t.Expiredate <= DateTime.UtcNow.AddDays(1))
                        .ToListAsync(stoppingToken);

                    foreach (var todo in todosWithUsers)
                    {
                        if (todo.User == null)
                        {
                            Console.WriteLine($"Todo: {todo.Title} - User tapilmadi");
                            continue;
                        }

                        if (string.IsNullOrEmpty(todo.User.Email))
                        {
                            Console.WriteLine($"Todo: {todo.Title} - userin emaili nulldur: {todo.User.UserName}");
                            continue;
                        }
                        await _emailService.SendEmailAsync(todo.User.Email);
                    }
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}