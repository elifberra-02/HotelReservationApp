# StayGo – Hotel Reservation Platform

A modern, premium hotel reservation system built with **ASP.NET Core MVC 8.0**, featuring a glassmorphism UI, multi-hotel management, booking workflows, and email notifications.

## 🚀 Features

- **Unified Login Portal**: Modern `/login` selection screen branching into separate User and Admin flows.
- **Dedicated Admin Portal**: Completely separated admin login (`/login/admin`) with role-based access control. Admin operations include managing hotels, reservations, and customer messages.
- **Hotel Booking Engine**: Seamless flow from browsing to simulated secure payment validation (12-digit card, CVV, exp date).
- **Customer Support System**: Contact form submissions are saved directly to the database. Admins can review, update status, and send replies directly from the dashboard via email.
- **Automated Email Notifications**: Uses MailKit to dispatch confirmation emails on booking, and cancellation/reply emails from the admin dashboard.
- **Glassmorphism UI**: Beautiful, premium, and fully responsive user interface utilizing Bootstrap 5 and custom CSS.
- **User Authentication**: Secure user registration with BCrypt hashing, profile management, and required constraint validations (Phone, Address, Full Name). Email-based authentication ensures uniqueness.
- **SQLite Database**: Lightweight data store using Entity Framework Core for users, hotels, reservations, reviews, and contact messages.
- **Email Notifications**: Contact form and reservation confirmation emails via SMTP
- **Reviews & Ratings**: Authenticated users can rate and review hotels
- **Responsive Design**: Premium glassmorphism UI with dark mode aesthetics

## 💶 Currency

All prices are displayed in **Euro (€)**. The `DailyPrice` field in the database represents the nightly rate in EUR.

## 📧 Contact Form & Email Setup

The contact form sends emails to `staygoreservation@gmail.com` via the `/api/contact/send` API endpoint.

### Contact API Endpoint

```
POST /api/contact/send
Content-Type: application/json

{
  "name": "Customer Name",
  "email": "customer@example.com",
  "subject": "Question",
  "message": "Message text"
}
```

**Responses:**
- `200 OK` – Email sent successfully
- `400 Bad Request` – Missing or invalid fields
- `500 Internal Server Error` – SMTP/email failure

### Gmail App Password Setup

To enable email sending, you need a **Gmail App Password**:

1. Go to [Google Account Security](https://myaccount.google.com/security)
2. Enable **2-Factor Authentication** (required)
3. Navigate to **App Passwords**
4. Select **Mail** and generate a new password
5. Copy the 16-character password

### SMTP Configuration

Create a `.env` file in the project root (copy from `.env.example`):

```env
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=staygoreservation@gmail.com
SMTP_PASS=your_gmail_app_password_here
CONTACT_RECEIVER_EMAIL=staygoreservation@gmail.com
```

Alternatively, SMTP settings can be configured in `appsettings.json` under the `SmtpSettings` section. Environment variables take priority over appsettings.

> ⚠️ **Security**: Never commit your `.env` file or real passwords to version control.

## 📨 Customer Messages & Admin Reply Flow

The Admin Panel includes a dedicated **Customer Messages** section (`/Admin/Messages`) where administrators can view all incoming contact messages.

- **Message Details Modal**: Clicking "View / Reply" opens a globally managed modal to display the message details cleanly without refreshing the page.
- **Admin Reply API**: Admins can type a response and send it directly to the customer. This triggers a `POST /api/admin/messages/{id}/reply` API call. The backend automatically formats and sends an email to the customer using MailKit.
- **Dynamic Status Updates**: After an email is successfully sent, the message status automatically updates to **Resolved**. Admins can also manually update a message status to **New**, **Reviewed**, or **Resolved** via the `POST /api/admin/messages/{id}/status` endpoint.

### 📜 User Message History and Admin Reply System
- **Sending a Message**: The user sends a message via the Contact page.
- **Admin Processing**: The admin views the message in the Admin Panel and submits a reply.
- **Dual Notification System**: The reply is sent to the user via email AND is also saved persistently in the database (`AdminReply`, `RepliedAt`).
- **My Messages Dashboard**: The user can log in to their account and navigate to **"My Messages"** to see a full history of their sent messages, complete with the Admin's response and status badges (New, Reviewed, Resolved).

## 🛠️ Setup & Run

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A Gmail account with App Password (for email features)

### Installation

```bash
cd HotelReservationApp/HotelReservationApp

# Copy environment file and add your credentials
cp .env.example .env
# Edit .env with your Gmail App Password

# Restore dependencies
dotnet restore

# Run the application
dotnet run
```

The app will start at `http://localhost:5143`.

### Default Accounts

| Role  | Username  | Password    |
|-------|-----------|-------------|
| Admin | `admin`   | `Admin123!` |
| User  | `testuser`| `User123!`  |

## 📁 Project Structure

```
HotelReservationApp/
├── Controllers/
│   ├── HomeController.cs          # Home, About, Contact pages
│   ├── HotelController.cs         # Hotel listing, details, booking
│   ├── AccountController.cs       # Auth, profile, reservations
│   ├── AdminController.cs         # Admin dashboard & management
│   └── ContactApiController.cs    # REST API for contact form
├── Models/
│   ├── Hotel.cs, User.cs, Reservation.cs, Review.cs
│   └── ViewModels/
├── Services/
│   └── EmailService.cs            # SMTP email service (MailKit)
├── Data/
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs                # Database seeding (EUR prices)
├── Views/                         # Razor views with glassmorphism UI
├── wwwroot/                       # Static assets (CSS, JS, images)
├── appsettings.json               # App configuration
├── .env.example                   # Environment variable template
└── Program.cs                     # App entry point
```

## 📝 License

This project is for educational purposes.
