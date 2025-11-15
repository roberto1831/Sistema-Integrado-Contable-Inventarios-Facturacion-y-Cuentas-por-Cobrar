using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Backend.Hubs
{
    public class ChatHub : Hub
    {
        // Este método será llamado por el cliente (Vue) para enviar un mensaje.
        public async Task EnviarMensaje(string usuario, string mensaje)
        {
            // Esto reenvía el mensaje recibido a TODOS los clientes conectados.
            // El método "RecibirMensaje" será escuchado en el frontend.
            await Clients.All.SendAsync("RecibirMensaje", usuario, mensaje);
        }
    }
}
