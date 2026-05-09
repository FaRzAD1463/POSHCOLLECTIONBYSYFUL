using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace POSHCOLLECTIONBYSYFUL.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        // ============================================================
        // 1. ORDER CONFIRMATION EMAIL
        // ============================================================
        public async Task SendOrderConfirmationAsync(
            string toEmail,
            string toName,
            int orderId,
            decimal total,
            string shippingAddress,
            List<(string ProductName, string Size, int Qty, decimal Price)> items)
        {
            var settings = _config.GetSection("EmailSettings");
            var smtpServer = settings["SmtpServer"]!;
            var smtpPort = int.Parse(settings["SmtpPort"]!);
            var senderEmail = settings["SenderEmail"]!;
            var senderName = settings["SenderName"]!;
            var password = settings["Password"]!;

            var itemRows = string.Join("", items.Select(i => $"""
                <tr>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;">
                        {i.ProductName}
                    </td>
                    <td style="padding:10px 16px; text-align:center;">
                        {i.Size}
                    </td>
                    <td style="padding:10px 16px; text-align:center;">
                        {i.Qty}
                    </td>
                    <td style="padding:10px 16px; text-align:right; font-weight:600;">
                        ৳{(i.Price * i.Qty).ToString("N0")}
                    </td>
                </tr>
            """));

            var html = $"""
            <!DOCTYPE html>
            <html>
            <body style="margin:0; padding:0; background:#f8f5f0;
                         font-family:'Helvetica Neue',Arial,sans-serif;">

                <div style="max-width:600px; margin:40px auto; background:#fff;">

                    <div style="background:#1a3a2a; padding:32px; text-align:center;">
                        <h1 style="color:#fff; margin:0;">POSH COLLECTION</h1>
                        <p style="color:#e2c97e; margin:6px 0 0;">BY SYFUL</p>
                    </div>

                    <div style="padding:40px;">
                        <h2 style="color:#1a3a2a;">Order Confirmed!</h2>
                        <p>Hi {toName}, thank you for your order.</p>

                        <div style="margin:20px 0;">
                            <strong>Order ID:</strong> #{orderId}<br/>
                            <strong>Total:</strong> ৳{total:N0}<br/>
                            <strong>Address:</strong> {shippingAddress}
                        </div>

                        <table style="width:100%; border-collapse:collapse;">
                            <thead>
                                <tr style="background:#1a3a2a; color:#e2c97e;">
                                    <th>Product</th>
                                    <th>Size</th>
                                    <th>Qty</th>
                                    <th>Subtotal</th>
                                </tr>
                            </thead>
                            <tbody>
                                {itemRows}
                            </tbody>
                        </table>
                    </div>

                </div>

            </body>
            </html>
            """;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = $"Order Confirmed — #{orderId}";
            message.Body = new TextPart("html") { Text = html };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task SendContactEmailAsync(
    string fromName,
    string fromEmail,
    string subject,
    string message)
        {
            var settings = _config.GetSection("EmailSettings");
            var smtpServer = settings["SmtpServer"]!;
            var smtpPort = int.Parse(settings["SmtpPort"]!);
            var senderEmail = settings["SenderEmail"]!;
            var senderName = settings["SenderName"]!;
            var password = settings["Password"]!;

            var html = $"""
    <!DOCTYPE html>
    <html>
    <body style="margin:0; padding:0; background:#f8f5f0;
                 font-family:'Helvetica Neue',Arial,sans-serif;">
        <div style="max-width:600px; margin:40px auto; background:#ffffff;">

            <div style="background:#1a3a2a; padding:32px 40px; text-align:center;">
                <h1 style="color:#ffffff; margin:0; font-size:22px;
                           letter-spacing:0.2em; font-weight:400;">
                    NEW CONTACT MESSAGE
                </h1>
                <p style="color:#e2c97e; margin:6px 0 0;
                           font-size:12px; letter-spacing:0.14em;">
                    POSH COLLECTION BY SYFUL
                </p>
            </div>

            <div style="padding:40px;">

                <table style="width:100%; border-collapse:collapse;
                              margin-bottom:28px; background:#f8f5f0;
                              border-left:4px solid #c9a84c;">
                    <tr>
                        <td style="padding:12px 16px; font-size:13px;
                                   color:#6b6358; width:100px; font-weight:700;">
                            From
                        </td>
                        <td style="padding:12px 16px; font-size:13px;
                                   color:#2a2420; font-weight:600;">
                            {fromName}
                        </td>
                    </tr>
                    <tr style="background:#f2ede4;">
                        <td style="padding:12px 16px; font-size:13px;
                                   color:#6b6358; font-weight:700;">
                            Email
                        </td>
                        <td style="padding:12px 16px; font-size:13px;
                                   color:#2a2420;">
                            <a href="mailto:{fromEmail}"
                               style="color:#c9a84c;">{fromEmail}</a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:12px 16px; font-size:13px;
                                   color:#6b6358; font-weight:700;">
                            Subject
                        </td>
                        <td style="padding:12px 16px; font-size:13px;
                                   color:#2a2420;">
                            {subject}
                        </td>
                    </tr>
                </table>

                <h3 style="font-size:13px; font-weight:700; color:#6b6358;
                            letter-spacing:0.12em; text-transform:uppercase;
                            margin:0 0 12px;">
                    Message
                </h3>
                <div style="background:#f8f5f0; border-left:4px solid #1a3a2a;
                            padding:20px 24px; font-size:14px; color:#2a2420;
                            line-height:1.8; white-space:pre-wrap;">
                    {message}
                </div>

                <div style="margin-top:28px; padding:16px 20px;
                            background:#fff8e6; border-left:4px solid #c9a84c;
                            font-size:13px; color:#6b6358;">
                    Reply directly to this email to respond to {fromName}.
                </div>

            </div>

            <div style="background:#f2ede4; padding:20px 40px;
                        text-align:center; border-top:1px solid #e8e4de;">
                <p style="margin:0; font-size:12px; color:#b0a89a;
                           letter-spacing:0.08em;">
                    © {DateTime.Now.Year} Posh Collection By Syful · Dhaka, Bangladesh
                </p>
            </div>

        </div>
    </body>
    </html>
    """;

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(senderName, senderEmail));
            email.To.Add(new MailboxAddress(senderName, senderEmail)); // sends to yourself
            email.ReplyTo.Add(new MailboxAddress(fromName, fromEmail)); // reply goes to customer
            email.Subject = $"[Contact] {subject} — from {fromName}";
            email.Body = new TextPart("html") { Text = html };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, password);
            await client.SendAsync(email);
            await client.DisconnectAsync(true);
        }

        // ============================================================
        // 2. ORDER STATUS UPDATE EMAIL
        // ============================================================
        public async Task SendOrderStatusUpdateAsync(
            string toEmail,
            string toName,
            int orderId,
            string newStatus,
            decimal total)
        {
            var settings = _config.GetSection("EmailSettings");
            var smtpServer = settings["SmtpServer"]!;
            var smtpPort = int.Parse(settings["SmtpPort"]!);
            var senderEmail = settings["SenderEmail"]!;
            var senderName = settings["SenderName"]!;
            var password = settings["Password"]!;

            var statusColor = newStatus switch
            {
                "Processing" => "#3498db",
                "Shipped" => "#27ae60",
                "Delivered" => "#1a3a2a",
                _ => "#856404"
            };

            var statusMessage = newStatus switch
            {
                "Processing" => "We are preparing your order.",
                "Shipped" => "Your order is on the way!",
                "Delivered" => $"Delivered. Please pay ৳{total:N0}.",
                _ => "Your order status has been updated."
            };

            var html = $"""
            <!DOCTYPE html>
            <html>
            <body style="margin:0; padding:0; background:#f8f5f0;
                         font-family:'Helvetica Neue',Arial,sans-serif;">

                <div style="max-width:600px; margin:40px auto; background:#fff;">

                    <div style="background:#1a3a2a; padding:32px; text-align:center;">
                        <h1 style="color:#fff; margin:0;">POSH COLLECTION</h1>
                        <p style="color:#e2c97e; margin:6px 0 0;">BY SYFUL</p>
                    </div>

                    <div style="padding:40px; text-align:center;">

                        <h2 style="color:#1a3a2a;">Order Update</h2>

                        <div style="display:inline-block; padding:12px 30px;
                                    background:{statusColor}; color:#fff;
                                    font-weight:700; margin:20px 0;">
                            {newStatus.ToUpper()}
                        </div>

                        <p>{statusMessage}</p>

                        <p><strong>Order ID:</strong> #{orderId}</p>
                        <p><strong>Total:</strong> ৳{total:N0}</p>

                    </div>

                </div>

            </body>
            </html>
            """;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = $"Order #{orderId} — {newStatus}";
            message.Body = new TextPart("html") { Text = html };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}