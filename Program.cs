
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;
using Microsoft.Extensions.Options;
using NextStepLeadGeneratorAPI.DTOS;
using NextStepLeadGeneratorAPI.Middlewares;
using NextStepLeadGeneratorAPI.Services;
using System.Transactions;

namespace NextStepLeadGeneratorAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddControllers();

            // Registrazione di CalendarService con DI
            builder.Services.AddScoped<CalendarService>(sp =>
            {
                var serviceAccountFile = "service-account.json";

                GoogleCredential credential;
                using (var stream = new FileStream(serviceAccountFile, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleCredential.FromStream(stream)
                        .CreateScoped(CalendarService.Scope.Calendar);
                }

                return new CalendarService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Calendar Service Account Example",
                });
            });
            builder.Services.Configure<GoogleSchedulerOptions>(builder.Configuration.GetSection("GoogleScheduler"));
            builder.Services.AddScoped<GoogleSchedulerSrv>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<GoogleSchedulerOptions>>().Value;
                var calendarService = sp.GetRequiredService<CalendarService>();
                return new GoogleSchedulerSrv(calendarService,options.CalendarId,options.HolidaysFilePath);
            });

            //builder.Services.AddScoped<GoogleSchedulerSrv>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())

            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.MapControllers();

            app.Run();
        }
    }
}
