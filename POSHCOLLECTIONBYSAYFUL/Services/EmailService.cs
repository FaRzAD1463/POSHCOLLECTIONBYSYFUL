using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using System.Net; // CRITICAL FIX #7 — for WebUtility.HtmlEncode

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
        // SHARED — get SMTP settings (called once, stored in variable)
        // ============================================================
        private (string server, int port, string email, string name, string password)
            GetSettings()
        {
            var s = _config.GetSection("EmailSettings");
            return (
                s["SmtpServer"]!,
                int.Parse(s["SmtpPort"]!),
                s["SenderEmail"]!,
                s["SenderName"]!,
                s["Password"]!
            );
        }

        private async Task SendAsync(MimeMessage message)
        {
            var (server, port, email, _, password) = GetSettings();
            using var client = new SmtpClient();
            await client.ConnectAsync(server, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(email, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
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
            // CRITICAL FIX #7 — encode all user-supplied values before HTML insertion
            var safeToName = WebUtility.HtmlEncode(toName);
            var safeShippingAddress = WebUtility.HtmlEncode(shippingAddress);

            // Call GetSettings once and reuse (fixes the double-call bug too)
            var settings = GetSettings();

            var itemRows = string.Join("", items.Select(i =>
            {
                var safeName = WebUtility.HtmlEncode(i.ProductName);
                var safeSize = WebUtility.HtmlEncode(i.Size);
                return $"""
                <tr>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;">
                        {safeName}
                    </td>
                    <td style="padding:10px 16px; text-align:center;">
                        {safeSize}
                    </td>
                    <td style="padding:10px 16px; text-align:center;">
                        {i.Qty}
                    </td>
                    <td style="padding:10px 16px; text-align:right; font-weight:600;">
                        ৳{(i.Price * i.Qty).ToString("N0")}
                    </td>
                </tr>
            """;
            }));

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
                        <p>Hi {safeToName}, thank you for your order.</p>
                        <div style="margin:20px 0;">
                            <strong>Order ID:</strong> #{orderId}<br/>
                            <strong>Total:</strong> ৳{total:N0}<br/>
                            <strong>Address:</strong> {safeShippingAddress}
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
                            <tbody>{itemRows}</tbody>
                        </table>
                    </div>
                </div>
            </body>
            </html>
            """;

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(settings.name, settings.email));
            msg.To.Add(new MailboxAddress(safeToName, toEmail));
            msg.Subject = $"Order Confirmed — #{orderId}";
            msg.Body = new TextPart("html") { Text = html };
            await SendAsync(msg);
        }

        // ============================================================
        // 2. CONTACT EMAIL
        // ============================================================
        public async Task SendContactEmailAsync(
            string fromName,
            string fromEmail,
            string subject,
            string message)
        {
            // CRITICAL FIX #7 — encode ALL four user-supplied contact fields
            var safeName = WebUtility.HtmlEncode(fromName);
            var safeEmail = WebUtility.HtmlEncode(fromEmail);
            var safeSubject = WebUtility.HtmlEncode(subject);
            var safeMessage = WebUtility.HtmlEncode(message);

            var settings = GetSettings();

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
                                    {safeName}
                                </td>
                            </tr>
                            <tr style="background:#f2ede4;">
                                <td style="padding:12px 16px; font-size:13px;
                                           color:#6b6358; font-weight:700;">
                                    Email
                                </td>
                                <td style="padding:12px 16px; font-size:13px;">
                                    <a href="mailto:{safeEmail}"
                                       style="color:#c9a84c;">{safeEmail}</a>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding:12px 16px; font-size:13px;
                                           color:#6b6358; font-weight:700;">
                                    Subject
                                </td>
                                <td style="padding:12px 16px; font-size:13px;
                                           color:#2a2420;">{safeSubject}</td>
                            </tr>
                        </table>
                        <h3 style="font-size:13px; font-weight:700; color:#6b6358;
                                    letter-spacing:0.12em; text-transform:uppercase;
                                    margin:0 0 12px;">Message</h3>
                        <div style="background:#f8f5f0; border-left:4px solid #1a3a2a;
                                    padding:20px 24px; font-size:14px; color:#2a2420;
                                    line-height:1.8; white-space:pre-wrap;">
                            {safeMessage}
                        </div>
                        <div style="margin-top:28px; padding:16px 20px;
                                    background:#fff8e6; border-left:4px solid #c9a84c;
                                    font-size:13px; color:#6b6358;">
                            Reply directly to this email to respond to {safeName}.
                        </div>
                    </div>
                    <div style="background:#f2ede4; padding:20px 40px;
                                text-align:center; border-top:1px solid #e8e4de;">
                        <p style="margin:0; font-size:12px; color:#b0a89a;">
                            © {DateTime.Now.Year} Posh Collection By Syful · Dhaka, Bangladesh
                        </p>
                    </div>
                </div>
            </body>
            </html>
            """;

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(settings.name, settings.email));
            email.To.Add(new MailboxAddress(settings.name, settings.email));
            email.ReplyTo.Add(new MailboxAddress(safeName, fromEmail)); // raw email for mailto
            email.Subject = $"[Contact] {safeSubject} — from {safeName}";
            email.Body = new TextPart("html") { Text = html };
            await SendAsync(email);
        }

        // ============================================================
        // 3. ORDER STATUS UPDATE EMAIL
        // ============================================================
        public async Task SendOrderStatusUpdateAsync(
            string toEmail,
            string toName,
            int orderId,
            string newStatus,
            decimal total)
        {
            // CRITICAL FIX #7 — encode user-supplied name and status
            var safeToName = WebUtility.HtmlEncode(toName);
            var safeNewStatus = WebUtility.HtmlEncode(newStatus);

            var settings = GetSettings();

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
                            {safeNewStatus.ToUpper()}
                        </div>
                        <p>{WebUtility.HtmlEncode(statusMessage)}</p>
                        <p><strong>Order ID:</strong> #{orderId}</p>
                        <p><strong>Total:</strong> ৳{total:N0}</p>
                    </div>
                </div>
            </body>
            </html>
            """;

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(settings.name, settings.email));
            msg.To.Add(new MailboxAddress(safeToName, toEmail));
            msg.Subject = $"Order #{orderId} — {safeNewStatus}";
            msg.Body = new TextPart("html") { Text = html };
            await SendAsync(msg);
        }

        // ============================================================
        // 4. SHIPPED EMAIL
        // ============================================================
        public async Task SendShippedEmailAsync(
            string toEmail,
            string toName,
            int orderId,
            decimal total,
            string shippingAddress)
        {
            // CRITICAL FIX #7 — encode user-supplied values
            var safeToName = WebUtility.HtmlEncode(toName);
            var safeShippingAddress = WebUtility.HtmlEncode(shippingAddress);

            var settings = GetSettings();

            var html = $"""
            <!DOCTYPE html>
            <html>
            <body style="margin:0; padding:0; background:#f8f5f0;
                         font-family:'Helvetica Neue',Arial,sans-serif;">
                <div style="max-width:600px; margin:40px auto; background:#ffffff;">
                    <div style="background:#1a3a2a; padding:32px 40px; text-align:center;">
                        <h1 style="color:#ffffff; margin:0; font-size:22px;
                                   letter-spacing:0.2em; font-weight:400;">
                            POSH COLLECTION
                        </h1>
                        <p style="color:#e2c97e; margin:6px 0 0;
                                   font-size:12px; letter-spacing:0.14em;">BY SYFUL</p>
                    </div>
                    <div style="padding:40px;">
                        <div style="text-align:center; margin-bottom:28px;">
                            <div style="width:72px; height:72px; background:#edf7f0;
                                        border-radius:50%; display:inline-flex;
                                        align-items:center; justify-content:center;
                                        font-size:2rem;">🚚</div>
                        </div>
                        <h2 style="color:#1a3a2a; font-size:22px; margin:0 0 8px;
                                   font-weight:400; text-align:center;">
                            Your Order is On Its Way!
                        </h2>
                        <p style="color:#6b6358; font-size:14px; line-height:1.7;
                                   margin:0 0 32px; text-align:center;">
                            Hi {safeToName}, great news — your order has been shipped
                            and is heading to you.
                        </p>
                        <div style="background:#f8f5f0; border-left:4px solid #c9a84c;
                                    padding:20px 24px; margin-bottom:28px;">
                            <table style="width:100%; border-collapse:collapse;">
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:5px 0;">
                                        Order ID
                                    </td>
                                    <td style="font-size:13px; color:#1a3a2a;
                                               font-weight:700; text-align:right;">
                                        #{orderId}
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:5px 0;">
                                        Delivering To
                                    </td>
                                    <td style="font-size:13px; color:#1a3a2a; text-align:right;">
                                        {safeShippingAddress}
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-size:13px; color:#6b6358; padding:5px 0;">
                                        Amount Due
                                    </td>
                                    <td style="font-size:13px; color:#1a3a2a;
                                               font-weight:700; text-align:right;">
                                        ৳{total:N0}
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div style="background:#fff8e6; border-left:4px solid #c9a84c;
                                    padding:16px 20px; margin-bottom:28px;
                                    font-size:13px; color:#6b6358; line-height:1.7;">
                            💰 <strong style="color:#2a2420;">Cash on Delivery</strong> —
                            Please have <strong style="color:#1a3a2a;">
                            ৳{total:N0}</strong> ready in cash when your order arrives.
                        </div>
                        <div style="text-align:center; margin-bottom:32px;">
                            <p style="font-size:13px; color:#6b6358; margin:0 0 12px;">
                                Track your order anytime using your Order ID
                            </p>
                            <div style="background:#1a3a2a; display:inline-block;
                                        padding:12px 32px;">
                                <span style="color:#e2c97e; font-size:11px;
                                             letter-spacing:0.1em;">YOUR ORDER ID</span>
                                <br/>
                                <span style="color:#ffffff; font-size:28px;
                                             font-weight:700;">#{orderId}</span>
                            </div>
                        </div>
                        <p style="font-size:13px; color:#6b6358; text-align:center;">
                            Questions? Contact us on
                            <a href="https://wa.me/8801874365699"
                               style="color:#c9a84c; text-decoration:none;">WhatsApp</a>
                        </p>
                    </div>
                    <div style="background:#f2ede4; padding:24px 40px;
                                text-align:center; border-top:1px solid #e8e4de;">
                        <p style="margin:0; font-size:12px; color:#b0a89a;">
                            © {DateTime.Now.Year} Posh Collection By Syful · Dhaka, Bangladesh
                        </p>
                    </div>
                </div>
            </body>
            </html>
            """;

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(settings.name, settings.email));
            msg.To.Add(new MailboxAddress(safeToName, toEmail));
            msg.Subject = $"Your Order #{orderId} Has Been Shipped! 🚚";
            msg.Body = new TextPart("html") { Text = html };
            await SendAsync(msg);
        }
        // ============================================================
        // 5. EMAIL CONFIRMATION
        // ============================================================
        public async Task SendEmailConfirmationAsync(
            string toEmail,
            string customerName,
            string confirmationLink)
        {
            var safeName = WebUtility.HtmlEncode(customerName);
            var settings = GetSettings();

            var html = $"""
    <!DOCTYPE html>
    <html>
    <body style="margin:0; padding:0; background:#f8f5f0;
                 font-family:'Helvetica Neue',Arial,sans-serif;">
        <div style="max-width:600px; margin:40px auto; background:#ffffff;">
            <div style="background:#1a3a2a; padding:32px 40px; text-align:center;">
                <h1 style="color:#ffffff; margin:0; font-size:22px;
                           letter-spacing:0.2em; font-weight:400;">
                    POSH COLLECTION
                </h1>
                <p style="color:#e2c97e; margin:6px 0 0;
                           font-size:12px; letter-spacing:0.14em;">BY SYFUL</p>
            </div>
            <div style="padding:40px;">
                <div style="text-align:center; margin-bottom:28px;">
                    <div style="width:72px; height:72px; background:#fff8e6;
                                border-radius:50%; display:inline-flex;
                                align-items:center; justify-content:center;
                                font-size:2rem;">✉️</div>
                </div>
                <h2 style="color:#1a3a2a; font-size:22px; margin:0 0 8px;
                           font-weight:400; text-align:center;">
                    Confirm Your Email
                </h2>
                <p style="color:#6b6358; font-size:14px; line-height:1.8;
                           text-align:center; margin:0 0 8px;">
                    Hi {safeName},
                </p>
                <p style="color:#6b6358; font-size:14px; line-height:1.8;
                           text-align:center; margin:0 0 32px;">
                    Thank you for creating an account at Posh Collection By Syful.
                    Please confirm your email address by clicking the button below.
                </p>
                <div style="text-align:center; margin:32px 0;">
                    <a href="{confirmationLink}"
                       style="background:#c9a84c; color:#ffffff; padding:14px 40px;
                              font-size:12px; font-weight:700; letter-spacing:0.2em;
                              text-decoration:none; display:inline-block;">
                        CONFIRM MY EMAIL
                    </a>
                </div>
                <p style="color:#b0a89a; font-size:12px; line-height:1.8;
                           margin-top:28px; text-align:center;">
                    If the button doesn't work, copy and paste this link:
                </p>
                <p style="color:#c9a84c; font-size:11px; word-break:break-all;
                           text-align:center;">
                    {confirmationLink}
                </p>
                <p style="color:#b0a89a; font-size:12px; line-height:1.8;
                           margin-top:24px; text-align:center;">
                    If you did not create an account, please ignore this email.
                </p>
            </div>
            <div style="background:#f2ede4; padding:24px 40px;
                        text-align:center; border-top:1px solid #e8e4de;">
                <p style="margin:0; font-size:12px; color:#b0a89a;">
                    © {DateTime.Now.Year} Posh Collection By Syful · Dhaka, Bangladesh
                </p>
            </div>
        </div>
    </body>
    </html>
    """;

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(settings.name, settings.email));
            msg.To.Add(new MailboxAddress(safeName, toEmail));
            msg.Subject = "Confirm Your Email — Posh Collection By Syful";
            msg.Body = new TextPart("html") { Text = html };
            await SendAsync(msg);
        }

        // ============================================================
        // 6. DELIVERED EMAIL WITH RECEIPT
        // ============================================================
        public async Task SendDeliveredEmailAsync(
            string toEmail,
            string toName,
            int orderId,
            decimal total,
            string shippingAddress,
            List<(string ProductName, string Size, int Qty, decimal Price)> items)
        {
            // CRITICAL FIX #7 — encode all user-supplied values
            var safeToName = WebUtility.HtmlEncode(toName);
            var safeShippingAddress = WebUtility.HtmlEncode(shippingAddress);

            var settings = GetSettings();

            var itemRows = string.Join("", items.Select(i =>
            {
                var safeName = WebUtility.HtmlEncode(i.ProductName);
                var safeSize = WebUtility.HtmlEncode(i.Size);
                return $"""
                <tr>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-size:14px; color:#2a2420;">{safeName}</td>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-size:14px; color:#6b6358; text-align:center;">
                               {safeSize}</td>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-size:14px; color:#6b6358; text-align:center;">
                               {i.Qty}</td>
                    <td style="padding:10px 16px; border-bottom:1px solid #f0ede8;
                               font-size:14px; color:#1a3a2a; text-align:right;
                               font-weight:600;">৳{(i.Price * i.Qty):N0}</td>
                </tr>
            """;
            }));

            var html = $"""
            <!DOCTYPE html>
            <html>
            <body style="margin:0; padding:0; background:#f8f5f0;
                         font-family:'Helvetica Neue',Arial,sans-serif;">
                <div style="max-width:600px; margin:40px auto; background:#ffffff;">
                    <div style="background:#1a3a2a; padding:32px 40px; text-align:center;">
                        <h1 style="color:#ffffff; margin:0; font-size:22px;
                                   letter-spacing:0.2em; font-weight:400;">
                            POSH COLLECTION
                        </h1>
                        <p style="color:#e2c97e; margin:6px 0 0;
                                   font-size:12px; letter-spacing:0.14em;">BY SYFUL</p>
                    </div>
                    <div style="padding:40px;">
                        <div style="text-align:center; margin-bottom:28px;">
                            <div style="width:72px; height:72px; background:#edf7f0;
                                        border-radius:50%; display:inline-flex;
                                        align-items:center; justify-content:center;
                                        font-size:2rem;">✅</div>
                        </div>
                        <h2 style="color:#1a3a2a; font-size:22px; margin:0 0 8px;
                                   font-weight:400; text-align:center;">
                            Order Delivered!
                        </h2>
                        <p style="color:#6b6358; font-size:14px; line-height:1.7;
                                   margin:0 0 32px; text-align:center;">
                            Hi {safeToName}, your order has been delivered.
                            Thank you for shopping with Posh Collection By Syful!
                        </p>
                        <h3 style="font-size:13px; font-weight:700; color:#6b6358;
                                    letter-spacing:0.14em; text-transform:uppercase;
                                    margin:0 0 12px; padding-bottom:10px;
                                    border-bottom:2px solid #1a3a2a;">
                            YOUR RECEIPT
                        </h3>
                        <div style="background:#f8f5f0; padding:16px 20px;
                                    margin-bottom:20px; font-size:13px; color:#6b6358;">
                            <table style="width:100%; border-collapse:collapse;">
                                <tr>
                                    <td style="padding:4px 0;">Order ID</td>
                                    <td style="text-align:right; color:#1a3a2a;
                                               font-weight:700;">#{orderId}</td>
                                </tr>
                                <tr>
                                    <td style="padding:4px 0;">Date</td>
                                    <td style="text-align:right; color:#1a3a2a;">
                                        {DateTime.Now.ToString("dd MMM yyyy")}
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding:4px 0;">Delivered To</td>
                                    <td style="text-align:right; color:#1a3a2a;">
                                        {safeShippingAddress}
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding:4px 0;">Payment</td>
                                    <td style="text-align:right; color:#27ae60;
                                               font-weight:700;">
                                        ✓ Cash Collected on Delivery
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <table style="width:100%; border-collapse:collapse;
                                      border:1px solid #e8e4de; margin-bottom:20px;">
                            <thead>
                                <tr style="background:#1a3a2a;">
                                    <th style="padding:10px 16px; text-align:left;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em;">PRODUCT</th>
                                    <th style="padding:10px 16px; text-align:center;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em;">SIZE</th>
                                    <th style="padding:10px 16px; text-align:center;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em;">QTY</th>
                                    <th style="padding:10px 16px; text-align:right;
                                               font-size:11px; color:#e2c97e;
                                               letter-spacing:0.12em;">TOTAL</th>
                                </tr>
                            </thead>
                            <tbody>{itemRows}</tbody>
                        </table>
                        <div style="padding:16px 0; border-top:2px solid #1a3a2a;
                                    margin-bottom:32px; display:flex;
                                    justify-content:space-between;">
                            <span style="font-size:15px; font-weight:700;
                                         color:#1a3a2a; letter-spacing:0.08em;">
                                TOTAL PAID
                            </span>
                            <span style="font-size:18px; font-weight:700;
                                         color:#27ae60;">৳{total:N0}</span>
                        </div>
                        <p style="font-size:13px; color:#6b6358; text-align:center;
                                   margin-bottom:8px;">
                            We hope you love your purchase! 🎉
                        </p>
                        <p style="font-size:13px; color:#6b6358; text-align:center;">
                            Questions? Contact us on
                            <a href="https://wa.me/8801874365699"
                               style="color:#c9a84c; text-decoration:none;">WhatsApp</a>
                        </p>
                    </div>
                    <div style="background:#f2ede4; padding:24px 40px;
                                text-align:center; border-top:1px solid #e8e4de;">
                        <p style="margin:0; font-size:12px; color:#b0a89a;">
                            © {DateTime.Now.Year} Posh Collection By Syful · Dhaka, Bangladesh
                        </p>
                    </div>
                </div>
            </body>
            </html>
            """;

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(settings.name, settings.email));
            msg.To.Add(new MailboxAddress(safeToName, toEmail));
            msg.Subject = $"Order #{orderId} Delivered — Your Receipt 🧾";
            msg.Body = new TextPart("html") { Text = html };
            await SendAsync(msg);
        }
    }
}