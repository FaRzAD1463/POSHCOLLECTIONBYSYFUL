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

            // ── Build HTML email body ──
            var itemRows = string.Join("", items.Select(i => $"""
                <tr>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-family:'Helvetica Neue',Arial,sans-serif;
                               font-size:14px; color:#2a2420;">
                        {i.ProductName}
                    </td>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-family:'Helvetica Neue',Arial,sans-serif;
                               font-size:14px; color:#6b6358; text-align:center;">
                        {i.Size}
                    </td>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-family:'Helvetica Neue',Arial,sans-serif;
                               font-size:14px; color:#6b6358; text-align:center;">
                        {i.Qty}
                    </td>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-family:'Helvetica Neue',Arial,sans-serif;
                               font-size:14px; color:#1a3a2a; text-align:right;
                               font-weight:600;">
                        ৳{(i.Price * i.Qty).ToString("N0")}
                    </td>
                </tr>
            """));

            var html = $"""
            <!DOCTYPE html>
            <html>
            <body style="margin:0; padding:0; background:#f8f5f0;
                         font-family:'Helvetica Neue',Arial,sans-serif;">

                <div style="max-width:600px; margin:40px auto; background:#ffffff;">

                    <!-- Header -->
                    <div style="background:#1a3a2a; padding:32px 40px; text-align:center;">
                        <h1 style="color:#ffffff; margin:0; font-size:24px;
                                   letter-spacing:0.2em; font-weight:400;">
                            POSH COLLECTION
                        </h1>
                        <p style="color:#e2c97e; margin:6px 0 0; font-size:12px;
                                  letter-spacing:0.14em;">
                            BY SYFUL
                        </p>
                    </div>

                    <!-- Body -->
                    <div style="padding:40px;">

                        <h2 style="color:#1a3a2a; font-size:22px; margin:0 0 8px;
                                   font-weight:400;">
                            Order Confirmed!
                        </h2>
                        <p style="color:#6b6358; font-size:14px; line-height:1.7; margin:0 0 32px;">
                            Hi {toName}, thank you for your order.
                            We have received it and will process it shortly.
                        </p>

                        <!-- Order summary box -->
                        <div style="background:#f8f5f0; padding:20px 24px;
                                    margin-bottom:32px; border-left:4px solid #c9a84c;">
                            <table style="width:100%; border-collapse:collapse;">
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:4px 0;">Order ID</td>
                                    <td style="font-size:13px; color:#1a3a2a; font-weight:700;
                                               text-align:right;">#@{orderId}</td>
                                </tr>
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:4px 0;">Date</td>
                                    <td style="font-size:13px; color:#1a3a2a; text-align:right;">
                                        {DateTime.Now.ToString("dd MMM yyyy, HH:mm")}
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:4px 0;">Shipping To</td>
                                    <td style="font-size:13px; color:#1a3a2a; text-align:right;">
                                        {shippingAddress}
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:4px 0;">Payment</td>
                                    <td style="font-size:13px; color:#1a3a2a; text-align:right;">
                                        Cash on Delivery
                                    </td>
                                </tr>
                            </table>
                        </div>

                        <!-- Items table -->
                        <h3 style="color:#1a3a2a; font-size:14px; font-weight:700;
                                   letter-spacing:0.1em; text-transform:uppercase;
                                   margin:0 0 12px;">
                            Items Ordered
                        </h3>
                        <table style="width:100%; border-collapse:collapse;
                                      border:1px solid #e8e4de; margin-bottom:24px;">
                            <thead>
                                <tr style="background:#1a3a2a;">
                                    <th style="padding:10px 16px; text-align:left;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em; font-weight:600;">
                                        PRODUCT
                                    </th>
                                    <th style="padding:10px 16px; text-align:center;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em; font-weight:600;">
                                        SIZE
                                    </th>
                                    <th style="padding:10px 16px; text-align:center;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em; font-weight:600;">
                                        QTY
                                    </th>
                                    <th style="padding:10px 16px; text-align:right;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em; font-weight:600;">
                                        SUBTOTAL
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                {itemRows}
                            </tbody>
                        </table>

                        <!-- Total -->
                        <div style="display:flex; justify-content:space-between;
                                    padding:16px 0; border-top:2px solid #1a3a2a;
                                    margin-bottom:32px;">
                            <span style="font-size:15px; font-weight:700;
                                         color:#1a3a2a; letter-spacing:0.08em;">
                                TOTAL DUE ON DELIVERY
                            </span>
                            <span style="font-size:18px; font-weight:700; color:#1a3a2a;">
                                ৳{total.ToString("N0")}
                            </span>
                        </div>

                        <!-- COD notice -->
                        <div style="background:#fff8e6; border-left:4px solid #c9a84c;
                                    padding:16px 20px; margin-bottom:32px;">
                            <p style="margin:0; font-size:13px; color:#6b6358; line-height:1.6;">
                                <strong style="color:#2a2420;">Cash on Delivery</strong> —
                                Please have <strong style="color:#1a3a2a;">
                                ৳{total.ToString("N0")}</strong> ready in cash
                                when your order arrives at your door.
                            </p>
                        </div>

                        <!-- Track order -->
                        <div style="text-align:center; margin-bottom:32px;">
                            <p style="font-size:13px; color:#6b6358; margin:0 0 12px;">
                                You can track your order anytime using your Order ID
                            </p>
                            <div style="background:#1a3a2a; display:inline-block;
                                        padding:12px 32px;">
                                <span style="color:#e2c97e; font-size:12px;
                                             letter-spacing:0.1em;">YOUR ORDER ID</span>
                                <br/>
                                <span style="color:#ffffff; font-size:28px;
                                             font-weight:700; letter-spacing:0.08em;">
                                    #{orderId}
                                </span>
                            </div>
                        </div>

                        <p style="font-size:13px; color:#6b6358; line-height:1.7;
                                  text-align:center;">
                            Questions? Reply to this email or contact us at
                            <a href="mailto:support@poshcollection.com"
                               style="color:#c9a84c; text-decoration:none;">
                                support@poshcollection.com
                            </a>
                        </p>
                    </div>

                    <!-- Footer -->
                    <div style="background:#f2ede4; padding:24px 40px; text-align:center;
                                border-top:1px solid #e8e4de;">
                        <p style="margin:0; font-size:12px; color:#b0a89a;
                                  letter-spacing:0.08em;">
                            © {DateTime.Now.Year} Posh Collection By Syful · Dhaka, Bangladesh
                        </p>
                    </div>

                </div>
            </body>
            </html>
            """;

            // ── Send the email ──
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = $"Order Confirmed — #{orderId} | Posh Collection By Syful";
            message.Body = new TextPart("html") { Text = html };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}