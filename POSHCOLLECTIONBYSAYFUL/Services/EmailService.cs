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