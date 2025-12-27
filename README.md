# EventEase 🎉

A modern, full-featured event management system built with **Blazor WebAssembly** and **Tailwind CSS**. Manage events, registrations, and attendance tracking all in your browser with local storage persistence.

![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwind-css&logoColor=white)

## 📸 Screenshot

![EventEase Home Page](EventEase/wwwroot/Screenshot%202025-12-27%20at%2022.16.43.png)

## ✨ Features

### 🎯 Core Functionality
- **Event Management** - Browse 200+ sample tech events with advanced filtering
- **Smart Search** - Search events by name, description, category, or location
- **Quick Registration** - Register for events directly from event details with validation
- **Attendance Tracking** - Check-in system for event participants
- **User Profiles** - Personalized profiles with saved events and registration history

### 🎨 User Experience
- **Dark/Light/System Theme** - Full theme customization with CSS variables
- **Toast Notifications** - Real-time feedback for user actions
- **Responsive Design** - Optimized for desktop, tablet, and mobile
- **Smooth Animations** - Polished transitions and hover effects
- **Modal System** - Reusable modal components for confirmations and forms

### 👨‍💼 Admin Features
- **Dashboard Analytics** - Overview with total events, registrations, and check-ins
- **Event Management** - Create, edit, and delete events with modals
- **Registration Management** - View and manage all registrations with search
- **Attendance Management** - Mark attendees as present/absent per event
- **System Tools** - Data reset and restoration utilities
- **Per-Event Statistics** - Attendance rates and counts by event

### 🔧 Technical Features
- **Local Storage Persistence** - All data stored in browser localStorage
- **State Management** - Centralized state container for theme and profile
- **Service Architecture** - Clean separation with dedicated services
- **Component Library** - Reusable UI components (Modal, SearchBar, FilterPanel, Toast)
- **Form Validation** - DataAnnotations with real-time validation
- **No Backend Required** - Fully client-side application

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- Modern web browser (Chrome, Firefox, Edge, Safari)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/EventEase.git
   cd EventEase
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   cd EventEase
   dotnet run
   ```

4. **Open in browser**
   ```
   https://localhost:5001
   ```
   Or use `dotnet watch` for hot reload during development:
   ```bash
   dotnet watch
   ```

---

## 📖 Usage Guide

### For Event Attendees

1. **Browse Events** (`/events`)
   - View all upcoming events
   - Filter by category and location
   - Search by keywords
   - Click on an event to see details

2. **Register for Events** (`/events/{id}`)
   - Click "Register Now" on event details
   - Fill out the registration form
   - Receive confirmation toast notification
   - Button changes to "Registered" after successful registration

3. **Check-In** (`/attendance`)
   - Select an event from the dropdown
   - View your registration
   - Mark yourself as present

4. **Manage Profile** (`/profile`)
   - Update your name and email
   - Choose theme preference (Dark/Light/System)
   - View saved events
   - See your registration history

### For Event Organizers (Admin)

#### 🔐 Accessing Admin Panel

Navigate to `/admin` and enter PIN: **1234**

#### Admin Features:

1. **Dashboard** (`/admin`)
   - View total events, registrations, and check-ins
   - See attendance statistics per event
   - Quick action buttons

2. **Manage Events** (`/admin/events`)
   - View all events in a table
   - Create new events with the "Add Event" button
   - Edit existing events
   - Delete events (with confirmation modal)

3. **Manage Registrations** (`/admin/registrations`)
   - View all registrations with event details
   - Search by name, email, or event
   - Delete registrations

4. **Manage Attendance** (`/admin/attendance`)
   - Select an event
   - View all registrants
   - Mark attendees as Present/Absent
   - See real-time status badges

5. **System Tools** (`/admin/tools`)
   - Clear participant data (registrations & attendance)
   - Factory reset (wipes all data)
   - Restore sample events

---

## 🎨 Theme Customization

EventEase supports three theme modes:

- **Dark Mode** (default) - Optimized for low-light environments
- **Light Mode** - Clean, bright interface
- **System Default** - Automatically matches your OS preference

### Changing Theme

1. Go to Profile page (`/profile`)
2. Select your preferred theme from the dropdown
3. Click "Save Changes"
4. Theme applies immediately across all pages

### CSS Variables

The theme system uses CSS variables defined in `wwwroot/css/app.css`:

```css
:root {
  --bg: Background color
  --surface: Card/surface color
  --card: Main card background
  --border: Border color
  --text: Primary text color
  --muted: Muted/secondary text
  --accent: Accent/primary color
  --accent-contrast: Text on accent
}
```

---

## 📁 Project Structure

```
EventEase/
├── Components/
│   ├── Admin/              # Admin-specific components
│   │   ├── AdminGuard.razor
│   │   ├── DeleteEventConfirmation.razor
│   │   └── EventEditorModal.razor
│   ├── Events/             # Event-related components
│   │   ├── AdminEventEditor.razor
│   │   ├── EventCard.razor
│   │   └── SaveEventButton.razor
│   └── Shared/             # Reusable UI components
│       ├── FilterPanel.razor
│       ├── Modal.razor
│       ├── SearchBar.razor
│       └── ToastContainer.razor
├── Layout/
│   ├── AdminLayout.razor   # Admin panel layout
│   ├── AdminMenu.razor     # Admin sidebar navigation
│   └── MainLayout.razor    # Main app layout
├── Models/
│   ├── AttendanceModel.cs
│   ├── EventModel.cs
│   ├── RegistrationModel.cs
│   └── UserProfileModel.cs
├── Pages/
│   ├── Admin pages (AdminDashboard, AdminEvents, etc.)
│   ├── User pages (Home, Events, EventDetails, etc.)
│   └── Attendance.razor
├── Services/
│   ├── AttendanceService.cs
│   ├── EventService.cs
│   ├── LocalStorageService.cs
│   ├── RegistrationService.cs
│   ├── StateContainer.cs
│   ├── ToastService.cs
│   └── UserProfileService.cs
└── wwwroot/
    ├── css/
    │   └── app.css         # Theme variables & styles
    ├── sample-data/
    │   ├── events.json     # 200 sample events
    │   └── weather.json
    └── index.html
```

---

## 🔧 Configuration

### Local Storage Keys

Data is stored in browser localStorage with these keys:
- `eventease_events` - Event list
- `eventease_registrations` - Registration records
- `eventease_attendance` - Attendance records
- `eventease_user_profile` - User profile & preferences
- `eventease_admin_settings` - Admin PIN and settings

### Admin PIN

Default admin PIN: **1234**

To change, modify the PIN check in `Components/Admin/AdminGuard.razor`

---

## 🛠️ Development

### Tech Stack

- **Frontend Framework**: Blazor WebAssembly (.NET 10.0)
- **UI Framework**: Tailwind CSS (via CDN)
- **State Management**: Custom StateContainer service
- **Data Storage**: Browser localStorage via JSInterop
- **Icons**: Emoji unicode characters