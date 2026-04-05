using Microsoft.EntityFrameworkCore;
using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;
using API_Banco_Geral.Repository;

namespace API_Banco_Geral
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Configurar a String de Conexão (Pegando do appsettings.json)
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // 2. Registrar o DbContext para usar SQL Server
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            // 3. Registrar os Repositórios (Injeção de Dependência)
            // Usamos AddScoped para que uma nova instância seja criada por requisição HTTP
            builder.Services.AddScoped<IBancoRepository, BancoRepository>();
            builder.Services.AddScoped<IContaRepository, ContaRepository>();
            builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            builder.Services.AddScoped<ITransferenciaRepository, TransferenciaRepository>();
            builder.Services.AddScoped<IHistoricoRepository, HistoricoRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options => {
                options.AddPolicy("AllowVue",
                    builder => builder.WithOrigins("http://localhost:5173", "https://localhost:5173")
                                      .AllowAnyMethod()
                                      .AllowAnyHeader());
            });

            var app = builder.Build();
            app.UseCors("AllowVue");
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}

//Add-Migration Inicial_CriacaoTabelas
//Update-Database

//--1.Criação da Tabela Usuario
//CREATE TABLE [Usuario] (
//    [Id] int NOT NULL IDENTITY(1,1),
//    [Nome] nvarchar(max) NOT NULL,
//    [CPF] nvarchar(max) NOT NULL,
//    [Email] nvarchar(max) NOT NULL,
//    [SenhaHash] nvarchar(max) NOT NULL,
//    [DataCadastro] datetime2 NOT NULL,
//    [DataUltimoAcesso] datetime2 NULL,
//    CONSTRAINT[PK_Usuario] PRIMARY KEY ([Id])
//);

//--2.Criação da Tabela Banco
//CREATE TABLE [Banco] (
//    [Id] int NOT NULL IDENTITY(1,1),
//    [Nome] nvarchar(max) NOT NULL,
//    [Numero] nvarchar(max) NOT NULL,
//    CONSTRAINT[PK_Banco] PRIMARY KEY ([Id])
//);

//--3.Criação da Tabela Conta
//CREATE TABLE [Conta] (
//    [Id] int NOT NULL IDENTITY(1,1),
//    [BancoId] int NOT NULL,
//    [UsuarioId] int NOT NULL,
//    [NumeroAgencia] nvarchar(450) NOT NULL,
//    [NumeroConta] nvarchar(450) NOT NULL,
//    [DigitoVerificador] nvarchar(max) NOT NULL,
//    [Saldo] decimal(18,4) NOT NULL,
//    [TipoConta] int NOT NULL,
//    [Status] bit NOT NULL,
//    CONSTRAINT[PK_Conta] PRIMARY KEY ([Id]),
//    CONSTRAINT[FK_Conta_Banco_BancoId] FOREIGN KEY([BancoId]) REFERENCES[Banco]([Id]) ON DELETE CASCADE,
//    CONSTRAINT[FK_Conta_Usuario_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES[Usuario]([Id]) ON DELETE CASCADE
//);

//--4.Criação da Tabela HistoricoAuditoria
//CREATE TABLE [HistoricoAuditoria] (
//    [Id] bigint NOT NULL IDENTITY(1,1),
//    [UsuarioId] int NOT NULL,
//    [Acao] nvarchar(max) NOT NULL,
//    [DescricaoDetalhada] nvarchar(max) NULL,
//    [DataEvento] datetime2 NOT NULL,
//    [IpAcesso] nvarchar(max) NULL,
//    CONSTRAINT[PK_HistoricoAuditoria] PRIMARY KEY ([Id]),
//    CONSTRAINT[FK_HistoricoAuditoria_Usuario_UsuarioId] FOREIGN KEY([UsuarioId]) REFERENCES[Usuario]([Id]) ON DELETE CASCADE
//);

//--5.Criação da Tabela Transferencia
//CREATE TABLE [Transferencia] (
//    [Id] uniqueidentifier NOT NULL,
//    [ContaOrigemId] int NULL,
//    [ContaDestinoId] int NULL,
//    [Valor] decimal(18,2) NOT NULL,
//    [DataOperacao] datetime2 NOT NULL,
//    [TipoOperacao] int NOT NULL,
//    [Status] int NOT NULL,
//    CONSTRAINT[PK_Transferencia] PRIMARY KEY ([Id]),
//    CONSTRAINT[FK_Transferencia_Conta_ContaDestinoId] FOREIGN KEY([ContaDestinoId]) REFERENCES[Conta]([Id]),
//    CONSTRAINT[FK_Transferencia_Conta_ContaOrigemId] FOREIGN KEY([ContaOrigemId]) REFERENCES[Conta]([Id])
//);

//--6.Criação de Índices Adicionais
//GO

//-- Índice Único para garantir que não existam contas duplicadas no mesmo banco/agência
//CREATE UNIQUE INDEX [IX_Conta_BancoId_NumeroAgencia_NumeroConta]
//ON[Conta]([BancoId], [NumeroAgencia], [NumeroConta]);

//--Índices de busca para chaves estrangeiras
//CREATE INDEX [IX_Conta_UsuarioId] ON[Conta]([UsuarioId]);
//CREATE INDEX[IX_HistoricoAuditoria_UsuarioId] ON [HistoricoAuditoria] ([UsuarioId]);
//CREATE INDEX[IX_Transferencia_ContaDestinoId] ON [Transferencia] ([ContaDestinoId]);
//CREATE INDEX[IX_Transferencia_ContaOrigemId] ON [Transferencia] ([ContaOrigemId]);
//GO
