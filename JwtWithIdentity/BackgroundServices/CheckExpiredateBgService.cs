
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
                    foreach (var todos in dbContext.ToDoItems)
                    {
                        if (todos.Expiredate <= DateTime.Now.AddDays(1))
                        {
                            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == todos.UserId);
                            Console.WriteLine($"Todo: {todos.Title}, User: {user.UserName}");
                           await _emailService.SendEmailAsync(user.Email);
                        }
                    }

                }
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}
