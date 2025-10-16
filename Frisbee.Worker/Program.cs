using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Frisbee.Core;
using Frisbee.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole();

builder.Services.AddHostedService<WorkerService>();

builder.Services.AddTransient<IRules, Rules>();

// HttpClient pour récupérer e2.json
builder.Services.AddHttpClient<ITournamentProvider, TournamentProvider>();

var host = builder.Build();
host.Run();