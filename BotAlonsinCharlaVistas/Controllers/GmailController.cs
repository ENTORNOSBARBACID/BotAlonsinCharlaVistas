using BotAlonsinCharlaVistas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
using Telegram.Bot;

namespace BotAlonsinCharlaVistas.Controllers
{
    public class GmailController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EnviarCorreo(MensajeViewModel modelo)
        {
            try
            {
                string miCorreo = "alfonsin1bot@gmail.com";
                string miPassword = "pjvmzdjdicoupasn";

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(miCorreo, miPassword),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(miCorreo),
                    Subject = modelo.Asunto,
                    Body = $"<h2>{modelo.CuerpoMensaje}</h2>",
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(modelo.EmailDestino);

                await smtpClient.SendMailAsync(mailMessage);


                var botClient = new TelegramBotClient("8692671767:AAHo8zXIrGLwa7EzmU6_mUmArFzfQ_ZrVOg");

                long miChatId = 6732030556;

                await botClient.SendMessage(
                    chatId: miChatId,
                    text: $"✅ <b>NUEVO CORREO ENVIADO DESDE LA WEB</b>\n\nDestino: {modelo.EmailDestino}\nAsunto: {modelo.Asunto}",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html); 

                ViewBag.MensajeExito = "¡Correo enviado y notificación de Telegram recibida!";
            }
            catch (Exception ex)
            {
                ViewBag.MensajeError = $"Hubo un error: {ex.Message}";
            }

            return View("Index");
        }





        [HttpPost]
        public async Task<IActionResult> EnviarCorreoAutomatico(string emailUsuario)
        {
            try
            {

                string miCorreo = "alfonsin1bot@gmail.com";
                string miPassword = "pjvmzdjdicoupasn";

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(miCorreo, miPassword),
                    EnableSsl = true,
                };

                // 2. EL MENSAJE AUTOMÁTICO (Escribe aquí lo que quieres que les llegue)
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(miCorreo),
                    Subject = "¡Gracias por asistir a mi charla de .NET! 🎉",
                    Body = @"
                <h3>Hola colega</h3>
                <p>Si estás leyendo esto, es que el sistema automático que he programado en <b>C# y ASP.NET Core</b> funciona perfectisimamente.</p>
                <p>Espero que te haya molado la demostración de cómo enviar un correo automatizado desde una web (Os va a ser muy util y encima es gratis).</p>
                <br>
                <b>¡Un saludo y gracias por participar!</b>
                <br>
                <img src='https://i.pinimg.com/736x/78/c1/a0/78c1a006d11511ac7929d67beac89e8e.jpg' alt='Foto' style='max-width:150px; height:150px;' />",
                    IsBodyHtml = true, 
                };
                mailMessage.To.Add(emailUsuario);

                await smtpClient.SendMailAsync(mailMessage);
                var botClient = new TelegramBotClient("8692671767:AAHo8zXIrGLwa7EzmU6_mUmArFzfQ_ZrVOg");
                long miChatId = 6732030556; 

                await botClient.SendMessage(
                    chatId: miChatId,
                    text: $"🚀 <b>NUEVO AUTOMATISMO USADO</b>\nAlguien ha introducido su correo en la web.\nDestino: {emailUsuario}",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);

                ViewBag.MensajeExitoAuto = $"¡Enviado! Revisa la bandeja de entrada de {emailUsuario}.";
            }
            catch (Exception ex)
            {
                ViewBag.MensajeErrorAuto = $"Hubo un error: {ex.Message}";
            }

            return View("CorreoAutomatico"); // Recargamos esta misma página
        }

        // Función para cargar la página la primera vez que entras
        public IActionResult CorreoAutomatico()
        {
            return View();
        }
    }
}
