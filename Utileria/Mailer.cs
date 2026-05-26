using api_safi_sura_login.Modelos.Mailer;
using api_safi_sura_login.Modelos.Parametro;
using api_safi_sura_login.Modelos.Usuario;
using System;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace api_safi_sura_login.Utileria
{
    public class Mailer
    {
        private string _direccion = "https://data-credit.site/IDashboard_sura/";
        private Log _log = new Log();

        public Mailer() { 

        }
        public mMailerRespuesta MailerBienvenido(string uid, int id_empresa, mUsuario usuario, mParametro parametro)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " - Ingresa clase LoginNegocio metodo MailerBienvenido");
            mMailerRespuesta vRespuesta = new mMailerRespuesta();

            try
            {
                string htmlMessage = string.Format(@"<!DOCTYPE html>
                                    <html lang='es'>
                                        <head>
                                            <meta charset='utf-8'>
                                            <title>DataCredit</title>
                                        </head>
                                        <body>
                                            <table style='max-width: 600px; padding: 10px; margin:0 auto; border-collapse: collapse;'>
                                                <tr style='background-color: #1D366C; height:10px;'>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style='background-color: #ecf0f1; color: #5a5a5a;  font-size: 18px; font-family: sans-serif; font-weight:bold; padding: 10px 20px 40px 20px; text-align: center;'>
                                                        <h2 style='color: #1D366C; text-align: left;'>HOLA {0}!</h2>
                                                        <p>Hemos recibido una petición para generar tu password.</p>
                                                        <p>Por favor da clic en el siguiente botón:</p>
                                                        <div style='background-color: #015ca5;'>
                                                            <a style='text-decoration: none; padding: 10px; font-weight: 600; font-size: 20px; color: #ffffff; background-color: #015ca5; border-radius: 6px; border: 2px solid #015ca5;' href='{1}'>
                                                                Generar contraseña
                                                            </a>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr style='background-color: #1D366C'>
                                                    <td>
                                                        <p style='color:white; text-align: center; margin: 30px 0px 30px 0px; font-size: 15px; font-weight:bold;'>&copy; {2} DataCredit</p>
                                                    </td>
                                                </tr>
                                            </table>
                                        </body>
                                    </html>", usuario.nombre_1 + " " + usuario.nombre_2, _direccion + "#/password-nuevo/" + usuario.token, DateTime.Now.Year.ToString());

                SmtpClient mailClient = new SmtpClient("smtp.hostinger.com", 587);
                MailMessage MyMailMessage = new MailMessage(parametro.valor, usuario.email, "Genera contraseña", htmlMessage);

                AlternateView view = AlternateView.CreateAlternateViewFromString(htmlMessage, Encoding.UTF8, MediaTypeNames.Text.Html);

                /*string mediaType = MediaTypeNames.Image.Jpeg;
                string path = AppDomain.CurrentDomain.BaseDirectory;

                LinkedResource resource = new LinkedResource(@"" + path + "Images/encabezado.jpg", mediaType);
                resource.ContentId = "encabezado";
                resource.ContentType.MediaType = mediaType;
                resource.TransferEncoding = TransferEncoding.Base64;
                resource.ContentType.Name = resource.ContentId;
                resource.ContentLink = new Uri("cid:" + resource.ContentId);
                view.LinkedResources.Add(resource);

                MyMailMessage.AlternateViews.Add(view);*/
                MyMailMessage.IsBodyHtml = true;

                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(parametro.valor, parametro.password);

                mailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                mailClient.EnableSsl = true;
                mailClient.UseDefaultCredentials = false;

                mailClient.Credentials = mailAuthentication;

                mailClient.Send(MyMailMessage);
                vRespuesta.respuesta = true;
                vRespuesta.descripcion = "Se envio el email correctamente";
            }
            catch (Exception exc)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = exc.ToString();
            }

            return vRespuesta;
        }

        public mMailerRespuesta MailerPassword(string uid, int id_empresa, mUsuario usuario, mParametro parametro)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " - Ingresa clase LoginNegocio metodo MailerPassword");
            mMailerRespuesta vRespuesta = new mMailerRespuesta();

            try
            {
                string htmlMessage = string.Format(@"<!DOCTYPE html>
                                    <html lang='es'>
                                        <head>
                                            <meta charset='utf-8'>
                                            <title>DataCredit</title>
                                        </head>
                                        <body>
                                            <table style='max-width: 600px; padding: 10px; margin:0 auto; border-collapse: collapse;'>
                                                <tr style='background-color: #1D366C; height:10px;'>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style='background-color: #ecf0f1; color: #5a5a5a;  font-size: 18px; font-family: sans-serif; font-weight:bold; padding: 10px 20px 40px 20px; text-align: center;'>
                                                        <h2 style='color: #1D366C; text-align: left;'>HOLA {0}!</h2>
                                                        <p>Hemos recibido una petición para recuperar tu password.</p>
                                                        <p>Por favor da clic en el siguiente botón:</p>
                                                        <div style='background-color: #015ca5;'>
                                                            <a style='text-decoration: none; padding: 10px; font-weight: 600; font-size: 20px; color: #ffffff; background-color: #015ca5; border-radius: 6px; border: 2px solid #015ca5;' href='{1}'>
                                                                Generar contraseña
                                                            </a>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr style='background-color: #1D366C'>
                                                    <td>
                                                        <p style='color:white; text-align: center; margin: 30px 0px 30px 0px; font-size: 15px; font-weight:bold;'>&copy; {2} DataCredit</p>
                                                    </td>
                                                </tr>
                                            </table>
                                        </body>
                                    </html>", usuario.nombre_1 + " " + usuario.nombre_2, _direccion + "#/password-nuevo/" + usuario.token, DateTime.Now.Year.ToString());

                SmtpClient mailClient = new SmtpClient("smtp.hostinger.com", 587);
                MailMessage MyMailMessage = new MailMessage(parametro.valor, usuario.email, "Recuperar contraseña", htmlMessage);

                AlternateView view = AlternateView.CreateAlternateViewFromString(htmlMessage, Encoding.UTF8, MediaTypeNames.Text.Html);

                /*string mediaType = MediaTypeNames.Image.Jpeg;
                string path = AppDomain.CurrentDomain.BaseDirectory;

                LinkedResource resource = new LinkedResource(@"" + path + "Images/encabezado.jpg", mediaType);
                resource.ContentId = "encabezado";
                resource.ContentType.MediaType = mediaType;
                resource.TransferEncoding = TransferEncoding.Base64;
                resource.ContentType.Name = resource.ContentId;
                resource.ContentLink = new Uri("cid:" + resource.ContentId);
                view.LinkedResources.Add(resource);

                MyMailMessage.AlternateViews.Add(view);*/
                MyMailMessage.IsBodyHtml = true;

                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(parametro.valor, parametro.password);

                mailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                mailClient.EnableSsl = true;
                mailClient.UseDefaultCredentials = false;

                mailClient.Credentials = mailAuthentication;

                mailClient.Send(MyMailMessage);
                vRespuesta.respuesta = true;
                vRespuesta.descripcion = "Se envio el email correctamente";
            }
            catch (Exception exc)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = exc.ToString();
            }

            return vRespuesta;
        }
    }
}
