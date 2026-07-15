using Amazon.Lambda.Core;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;

// Converte o JSON de entrada da Lambda em uma classe .NET
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace ContatoNotificacaoLambda;

// Dados que o app envia para a função
public class Contato
{
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefone { get; set; } = "";
}

public class Function
{
    // E-mail verificado no SES (remetente E destinatário — modo sandbox)
    private const string EmailVerificado = "davidviniciusalves@gmail.com";

    public async Task FunctionHandler(Contato input, ILambdaContext context)
    {
        context.Logger.LogInformation($"Novo contato recebido: {input.Nome} <{input.Email}>");

        using var ses = new AmazonSimpleEmailServiceClient();

        var request = new SendEmailRequest
        {
            Source = EmailVerificado,
            Destination = new Destination
            {
                ToAddresses = new List<string> { EmailVerificado }
            },
            Message = new Message
            {
                Subject = new Content("Novo contato cadastrado"),
                Body = new Body
                {
                    Text = new Content(
                        "Um novo contato foi cadastrado:\n\n" +
                        $"Nome: {input.Nome}\n" +
                        $"E-mail: {input.Email}\n" +
                        $"Telefone: {input.Telefone}")
                }
            }
        };

        var response = await ses.SendEmailAsync(request);
        context.Logger.LogInformation($"E-mail enviado. MessageId: {response.MessageId}");
    }
}