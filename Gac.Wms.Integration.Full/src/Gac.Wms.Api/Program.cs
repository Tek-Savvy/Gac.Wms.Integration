
using Microsoft.EntityFrameworkCore;
using Gac.Wms.Infrastructure.Data;
using Gac.Wms.Infrastructure.Services;
using Quartz;
using Gac.Wms.Api.Jobs;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add services
builder.Services.AddControllers();
//Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core - point to Infrastructure project's context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// Infrastructure services
builder.Services.AddScoped<IFileParser, XmlFileParser>();

// HttpClient + WmsClient
builder.Services.AddHttpClient<IWmsClient, WmsClient>();

// Quartz scheduling
builder.Services.AddQuartz(q =>
{
    q.SchedulerId = "GacWmsScheduler";
    var cron = configuration.GetValue<string>("FilePolling:Cron");
    if (!string.IsNullOrWhiteSpace(cron) && configuration.GetValue<bool>("FilePolling:Enabled"))
    {
        var jobKey = new JobKey("FilePollingJob");
        q.AddJob<FilePollingJob>(opts => opts.WithIdentity(jobKey));
        q.AddTrigger(opts => opts
            .ForJob(jobKey)
            .WithIdentity("FilePollingJob-trigger")
            .WithCronSchedule(cron));
    }
});
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var app = builder.Build();

// Migrate DB (development convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();
app.Run();
