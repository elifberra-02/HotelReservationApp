using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using HotelReservationApp.Models;

namespace HotelReservationApp.Services
{
    public interface IEmailService
    {
        Task SendContactEmailAsync(string name, string email, string subject, string message);
        Task SendReservationConfirmationAsync(Reservation reservation, User user, Hotel hotel);
        Task SendReplyEmailAsync(ContactMessage message, string replyText);
        Task SendCancellationEmailAsync(string email, string hotelName, DateTime checkInDate);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendContactEmailAsync(string name, string email, string subject, string message)
        {
            try
            {
                var receiverEmail = GetSmtpSetting("CONTACT_RECEIVER_EMAIL", "SmtpSettings:ContactReceiverEmail") ?? "staygoreservation@gmail.com";
                var senderUser = GetSmtpSetting("SMTP_USER", "SmtpSettings:Username") ?? "staygoreservation@gmail.com";
                var sentDate = DateTime.UtcNow.ToString("dd MMM yyyy, HH:mm") + " UTC";

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("StayGo", senderUser));
                mimeMessage.To.Add(new MailboxAddress("StayGo Support", receiverEmail));
                mimeMessage.ReplyTo.Add(new MailboxAddress(name, email));
                mimeMessage.Subject = "New Contact Message – StayGo";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <div style='background: linear-gradient(135deg, #1a2332, #2d3a4a); padding: 30px; text-align: center;'>
                            <h1 style='color: #c9a96e; margin: 0;'>StayGo</h1>
                            <p style='color: #94a3b8; margin: 5px 0 0;'>New Contact Form Submission</p>
                        </div>
                        <div style='padding: 30px; background: #f8f9fa;'>
                            <p><strong>Name:</strong> {name}</p>
                            <p><strong>Email:</strong> {email}</p>
                            <p><strong>Subject:</strong> {subject}</p>
                            <p><strong>Sent Date:</strong> {sentDate}</p>
                            <hr style='border: 1px solid #e5e7eb;' />
                            <p><strong>Message:</strong></p>
                            <p style='background: white; padding: 15px; border-radius: 8px; border: 1px solid #e5e7eb;'>{message}</p>
                        </div>
                        <div style='background: #1a2332; padding: 20px; text-align: center;'>
                            <p style='color: #94a3b8; margin: 0; font-size: 12px;'>StayGo – Where every journey begins.</p>
                        </div>
                    </div>"
                };
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(mimeMessage);
                _logger.LogInformation("Contact email sent successfully from {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send contact email from {Email}", email);
                throw;
            }
        }

        public async Task SendReservationConfirmationAsync(Reservation reservation, User user, Hotel hotel)
        {
            try
            {
                var senderUser = GetSmtpSetting("SMTP_USER", "SmtpSettings:Username") ?? "staygoreservation@gmail.com";

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("StayGo", senderUser));
                mimeMessage.To.Add(new MailboxAddress(user.Username, user.Email));
                mimeMessage.Subject = "Your Hotel Reservation Confirmation – StayGo";

                int nights = (reservation.CheckOutDate - reservation.CheckInDate).Days;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <div style='background: linear-gradient(135deg, #1a2332, #2d3a4a); padding: 30px; text-align: center;'>
                            <h1 style='color: #c9a96e; margin: 0;'>StayGo</h1>
                            <p style='color: #94a3b8; margin: 5px 0 0;'>Reservation Confirmation</p>
                        </div>
                        <div style='padding: 30px; background: #f8f9fa;'>
                            <h2 style='color: #1a2332;'>Hello {user.Username},</h2>
                            <p>Your reservation has been successfully created. Here are the details:</p>
                            
                            <div style='background: white; padding: 20px; border-radius: 12px; border: 1px solid #e5e7eb; margin: 20px 0;'>
                                <table style='width: 100%; border-collapse: collapse;'>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Hotel</td><td style='padding: 8px 0; font-weight: bold; text-align: right;'>{hotel.HotelName}</td></tr>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Location</td><td style='padding: 8px 0; text-align: right;'>{hotel.City}</td></tr>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Room Type</td><td style='padding: 8px 0; text-align: right;'>{hotel.RoomType}</td></tr>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Check-in</td><td style='padding: 8px 0; text-align: right;'>{reservation.CheckInDate:dd MMM yyyy}</td></tr>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Check-out</td><td style='padding: 8px 0; text-align: right;'>{reservation.CheckOutDate:dd MMM yyyy}</td></tr>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Guests</td><td style='padding: 8px 0; text-align: right;'>{reservation.GuestCount}</td></tr>
                                    <tr><td style='padding: 8px 0; color: #6b7280;'>Duration</td><td style='padding: 8px 0; text-align: right;'>{nights} night(s)</td></tr>
                                    <tr style='border-top: 2px solid #e5e7eb;'><td style='padding: 12px 0; font-weight: bold; font-size: 16px;'>Total Price</td><td style='padding: 12px 0; font-weight: bold; font-size: 18px; color: #c9a96e; text-align: right;'>€{reservation.TotalPrice:N0}</td></tr>
                                </table>
                            </div>

                            <div style='background: #fef3cd; padding: 15px; border-radius: 8px; border-left: 4px solid #f59e0b;'>
                                <p style='margin: 0; color: #92400e;'><strong>Status:</strong> {reservation.Status}</p>
                                <p style='margin: 5px 0 0; color: #92400e; font-size: 13px;'>Your reservation is pending admin confirmation.</p>
                            </div>
                        </div>
                        <div style='background: #1a2332; padding: 20px; text-align: center;'>
                            <p style='color: #c9a96e; margin: 0; font-size: 14px;'>Thank you for choosing StayGo – Where every journey begins.</p>
                            <p style='color: #64748b; margin: 8px 0 0; font-size: 12px;'>staygoreservation@gmail.com</p>
                        </div>
                    </div>"
                };
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(mimeMessage);
                _logger.LogInformation("Reservation confirmation email sent to {Email}", user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send reservation confirmation email to {Email}", user.Email);
                // Don't throw — reservation was already saved, email failure shouldn't break the flow
            }
        }

        public async Task SendReplyEmailAsync(ContactMessage message, string replyText)
        {
            try
            {
                var senderUser = GetSmtpSetting("SMTP_USER", "SmtpSettings:Username") ?? "staygoreservation@gmail.com";

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("StayGo Support", senderUser));
                mimeMessage.To.Add(new MailboxAddress(message.Name, message.Email));
                mimeMessage.Subject = "Response from StayGo Support";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; background: #f8f9fa; padding: 30px; border-radius: 8px;'>
                        <h2 style='color: #1a2332;'>Response from StayGo Support</h2>
                        <p>Dear {message.Name},</p>
                        
                        <div style='background: #ffffff; padding: 20px; border-radius: 8px; border-left: 4px solid #3b82f6; margin-bottom: 20px;'>
                            <h4 style='margin-top: 0; color: #64748b; font-size: 14px; text-transform: uppercase;'>Admin Reply</h4>
                            <p style='margin-bottom: 0; white-space: pre-wrap;'>{replyText}</p>
                        </div>

                        <div style='background: #e2e8f0; padding: 15px; border-radius: 8px; margin-bottom: 20px; font-size: 14px; color: #475569;'>
                            <p style='margin: 0 0 10px 0;'><strong>Original Subject:</strong> {message.Subject}</p>
                            <p style='margin: 0 0 5px 0;'><strong>Your Message:</strong></p>
                            <p style='margin: 0; white-space: pre-wrap; font-style: italic;'>{message.Message}</p>
                        </div>

                        <p>Thank you for contacting StayGo Support.</p>
                        
                        <hr style='border: 1px solid #e5e7eb; margin: 20px 0;' />
                        <div style='color: #64748b; font-size: 12px;'>
                            <p style='margin: 0 0 5px 0;'><strong>Sent Date:</strong> {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC</p>
                            <p style='margin: 0;'>StayGo – Where every journey begins.</p>
                        </div>
                    </div>"
                };
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(mimeMessage);
                _logger.LogInformation("Reply email sent to {Email}", message.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send reply email to {Email}", message.Email);
                throw; // Re-throw to be caught by AdminController and set error message
            }
        }

        public async Task SendCancellationEmailAsync(string email, string hotelName, DateTime checkInDate)
        {
            try
            {
                var senderUser = GetSmtpSetting("SMTP_USER", "SmtpSettings:Username") ?? "staygoreservation@gmail.com";

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("StayGo", senderUser));
                mimeMessage.To.Add(new MailboxAddress("Customer", email));
                mimeMessage.Subject = "Your StayGo Reservation Has Been Cancelled";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; background: #f8f9fa; padding: 30px;'>
                        <h2 style='color: #dc3545;'>Reservation Cancelled</h2>
                        <p>We are writing to inform you that your reservation for <strong>{hotelName}</strong> on <strong>{checkInDate:dd MMM yyyy}</strong> has been cancelled.</p>
                        <p>If you have any questions, please reply to this email.</p>
                        <hr style='border: 1px solid #e5e7eb;' />
                        <p style='color: #64748b; font-size: 12px;'>StayGo – Where every journey begins.</p>
                    </div>"
                };
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(mimeMessage);
                _logger.LogInformation("Cancellation email sent to {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send cancellation email to {Email}", email);
            }
        }

        /// <summary>
        /// Reads an SMTP setting from environment variable first, then falls back to appsettings.json.
        /// </summary>
        private string? GetSmtpSetting(string envVarName, string configKey)
        {
            var value = Environment.GetEnvironmentVariable(envVarName);
            if (!string.IsNullOrEmpty(value))
                return value;

            value = _config[configKey];
            return string.IsNullOrEmpty(value) ? null : value;
        }

        private async Task SendEmailAsync(MimeMessage message)
        {
            var host = GetSmtpSetting("SMTP_HOST", "SmtpSettings:Host");
            var portString = GetSmtpSetting("SMTP_PORT", "SmtpSettings:Port");
            var username = GetSmtpSetting("SMTP_USER", "SmtpSettings:Username");
            var password = GetSmtpSetting("SMTP_PASS", "SmtpSettings:Password");

            if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                _logger.LogWarning("SMTP settings are not fully configured. Email will not be sent. Set SMTP_HOST, SMTP_USER, and SMTP_PASS in .env or appsettings.json.");
                return;
            }

            int port = int.TryParse(portString, out int p) ? p : 587;

            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(username, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
