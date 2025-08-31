using CadeaubonnenProject.Domein.DTOs;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;

namespace CadeaubonnenProject.Domein.Services {
    public static class EmailService
    {
        public static void VerstuurVerificatieCode(GebruikerDto gebruikerDto, string verificatiecode)
        {
            SmtpSettings config = ConfigReader.LoadSmtpSettings();

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Cadeaubonnen App", config.Username));
            message.To.Add(new MailboxAddress("", gebruikerDto.Emailadres));
            message.Subject = "Wachtwoord opnieuw instellen";

            var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "giftcard.png");
            var image = new MimePart("image", "png")
            {
                Content = new MimeContent(File.OpenRead(imagePath)),
                ContentId = MimeUtils.GenerateMessageId(),
                ContentDisposition = new ContentDisposition(ContentDisposition.Inline),
                ContentTransferEncoding = ContentEncoding.Base64
            };

            var builder = new BodyBuilder();
            builder.HtmlBody = $@"
                <html>
                    <body style='font-family: Arial, sans-serif; background-color: #f6f6f6; padding: 0; margin: 0;'>
                        <div style='max-width: 520px; margin: 40px auto; background: #fff; border-radius: 10px; box-shadow: 0 2px 12px rgba(0,0,0,0.07); overflow: hidden;'>
                            <img src='cid:{image.ContentId}' 
                                 alt='Cadeaubon' 
                                 style='width: 100%; height: 160px; object-fit: cover; border-bottom: 1px solid #eee;'>
                            <div style='padding: 32px 28px 24px 28px;'>
                                <p style='font-size: 18px; color: #222; margin-bottom: 8px;'>Beste {gebruikerDto.Voornaam},</p>
                                <p style='font-size: 16px; color: #333; margin-top: 0;'>
                                    Wachtwoord vergeten?<br>
                                    Geen probleem. Geef de onderstaande verificatiecode in en je kan je wachtwoord meteen opnieuw instellen.
                                </p>
                                <div style='margin: 32px 0; text-align: center;'>
                                    <span style='display: inline-block; font-size: 32px; letter-spacing: 8px; color: #2d7ff9; font-weight: bold; background: #f0f4ff; padding: 16px 32px; border-radius: 6px;'>
                                        {verificatiecode}
                                    </span>
                                </div>
                                <p style='font-size: 14px; color: #888; text-align: center;'>
                                    Deze code is slechts korte tijd geldig.
                                </p>
                            </div>
                            <div style='background: #f6f6f6; border-top: 1px solid #e0e0e0; padding: 18px 28px; text-align: center; font-size: 13px; color: #666;'>
                                Met vriendelijke groeten,<br>
                                Lorenzo<br>
                                <span style='color: #666;'>verstuurd naar: {gebruikerDto.Emailadres}</span>
                            </div>
                        </div>
                    </body>
                </html>";
            builder.LinkedResources.Add(image);

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            SecureSocketOptions options = config.EnableSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            client.Connect(config.Host, config.Port, options);
            client.Authenticate(config.Username, config.Password);
            client.Send(message);
            client.Disconnect(true);
        }

        public static void VerstuurCadeaubon(GebruikerDto gebruikerDto, CadeaubonDto cadeaubonDto, string betalingsReferentie)
        {
            SmtpSettings config = ConfigReader.LoadSmtpSettings();

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Cadeaubonnen App", config.Username));
            message.To.Add(new MailboxAddress("", gebruikerDto.Emailadres));
            message.Subject = "Je hebt een cadeaubon ontvangen!";

            var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "giftcard.png");
            var image = new MimePart("image", "png")
            {
                Content = new MimeContent(File.OpenRead(imagePath)),
                ContentId = MimeUtils.GenerateMessageId(),
                ContentDisposition = new ContentDisposition(ContentDisposition.Inline),
                ContentTransferEncoding = ContentEncoding.Base64
            };

            var builder = new BodyBuilder();

            string htmlContent = $@"
            <html>
                <body style='font-family: Arial, sans-serif; background-color: #f6f6f6; padding: 0; margin: 0;'>
                    <div style='max-width: 520px; margin: 40px auto; background: #fff; border-radius: 10px; box-shadow: 0 2px 12px rgba(0,0,0,0.07); overflow: hidden;'>
                        <img src='cid:{image.ContentId}' 
                             alt='Cadeaubon' 
                             style='width: 100%; height: 160px; object-fit: cover; border-bottom: 1px solid #eee;'>
                        <div style='padding: 32px 28px 24px 28px;'>
                            <p style='font-size: 18px; color: #222;'>Beste {gebruikerDto.Voornaam},</p>
                            <p style='font-size: 16px; color: #333;'>
                                Je hebt een {cadeaubonDto.Thema} cadeaubon ontvangen ter waarde van <strong>{cadeaubonDto.Aankoopwaarde} euro</strong>!<br>
                                Gebruik de onderstaande code om je cadeaubon te verzilveren.
                            </p>
                            <div style='margin: 32px 0; text-align: center;'>
                                <span style='display: inline-block; font-size: 32px; letter-spacing: 4px; color: #2d7ff9; font-weight: bold; background: #f0f4ff; padding: 16px 32px; border-radius: 6px;'>
                                    {cadeaubonDto.UniekeCode}
                                </span>
                            </div>
                            <p style='font-size: 14px; color: #888; text-align: center;'>
                                Deze code is uniek en slechts éénmalig te gebruiken.
                                <br>
                                Voor meer informatie over je gekochte cadeaubon, print zeker de pdf in bijlage af!
                            </p>
                        </div>
                        <div style='background: #f6f6f6; border-top: 1px solid #e0e0e0; padding: 18px 28px; text-align: center; font-size: 13px; color: #666;'>
                            Met vriendelijke groeten,<br>
                            Lorenzo<br>
                            <span style='color: #666;'>verstuurd naar: {gebruikerDto.Emailadres}</span>
                        </div>
                    </div>
                </body>
            </html>";

            builder.HtmlBody = htmlContent;
            builder.LinkedResources.Add(image);

            // PDF genereren en toevoegen als bijlage
            byte[] pdfBytes = GenereerCadeaubonPdf(gebruikerDto, cadeaubonDto, betalingsReferentie);
            var pdfAttachment = new MimePart("application", "pdf")
            {
                Content = new MimeContent(new MemoryStream(pdfBytes)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = $"cadeaubon_{cadeaubonDto.UniekeCode}.pdf"
            };

            builder.Attachments.Add(pdfAttachment);

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            var options = config.EnableSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;

            client.Connect(config.Host, config.Port, options);
            client.Authenticate(config.Username, config.Password);
            client.Send(message);
            client.Disconnect(true);
        }

        private static byte[] GenereerCadeaubonPdf(GebruikerDto gebruiker, CadeaubonDto bon, string referentie)
        {
            using var ms = new MemoryStream();
            using var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            var font = new XFont("Arial", 14, XFontStyle.Regular);
            var boldFont = new XFont("Arial", 16, XFontStyle.Bold);

            int y = 40;

            gfx.DrawString("Cadeaubon", boldFont, XBrushes.DarkBlue, new XRect(0, y, page.Width, 30), XStringFormats.TopCenter);
            y += 50;

            gfx.DrawString($"Voor: {gebruiker.Voornaam} {gebruiker.Naam}", font, XBrushes.Black, 40, y); y += 25;
            gfx.DrawString($"Thema: {bon.Thema}", font, XBrushes.Black, 40, y); y += 25;
            gfx.DrawString($"Waarde: {bon.Aankoopwaarde} euro", font, XBrushes.Black, 40, y); y += 25;
            gfx.DrawString($"Unieke code: {bon.UniekeCode}", font, XBrushes.Black, 40, y); y += 25;
            gfx.DrawString($"Betalingsreferentie: {referentie}", font, XBrushes.Gray, 40, y); y += 25;
            gfx.DrawString("Deze bon is slechts éénmalig te gebruiken.", font, XBrushes.Red, 40, y);

            document.Save(ms);
            return ms.ToArray();
        }
    }
}