namespace ExclusiveApi.Domain.Entities.NotificationEvents;

public enum EventStatus
{
    Sent,           // Todos os usuários receberam
    PartiallySent,  // Usuários recebendo enquanto a fila funciona (passa para Sent quando finaliza o envio da fila)
    Failed          // Algum usuário não recebeu, por falha ou erro
}
