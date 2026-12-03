# ⚡ VoltRide - Онлайн магазин за електрически тротинетки

ASP.NET Core MVC приложение за управление на каталог с електрически тротинетки, поръчки и потребители.

![Admin Panel](Admin.jpg)

## 🚀 Функционалности

### 🛒 Клиентска част
- **Каталог продукти** - преглед на електрически тротинетки с филтри
- **Количка (Cart)** - добавяне на артикули, изчисляване на сума
- **Checkout** - оформяне на поръчка с валидация на доставка
- **Моите поръчки** - преглед и управление на собствени поръчки
  - Изтриване на поръчки в статус "Изчакваща" с JS потвърждение
  - Real-time статус (Изчакваща, В обработка, Изпратена, Доставена, Отказана)

### 🔐 Автентикация
- **Регистрация** с валидация:
  - Име (само букви кирилица/латиница)
  - Email (уникален)
  - Парола (мин. 8 символа, главна буква, цифра, специален символ)
  - Password toggle (показване/скриване)
- **Вход** с Email **ИЛИ** пълно име (case-insensitive)
- Cookie-based authentication
- Password hashing с ASP.NET Core Identity

### 👨‍💼 Админ панел
- **Dashboard** - статистики (поръчки, приходи, статуси)
- **Управление на поръчки** - преглед, филтриране, промяна на статус
- **Управление на продукти** - CRUD операции
- **Преглед на потребители** - списък с брой поръчки

## 🛠️ Технологии

- **Backend:** ASP.NET Core 8.0 MVC
- **Database:** SQLite + Entity Framework Core
- **Frontend:** Razor Views, Bootstrap 5, Bootstrap Icons
- **Authentication:** Cookie Authentication + Password Hashing
- **Validation:** Data Annotations + Regex (кирилица/латиница)

## 📦 Структура на проекта

```
Scooters/
├── Controllers/
│   ├── AccountController.cs    # Автентикация, профил, поръчки
│   ├── AdminController.cs      # Админ панел
│   ├── CartController.cs       # Количка, checkout
│   ├── HomeController.cs       # Начална страница
│   └── ProductController.cs    # CRUD продукти
├── Models/
│   ├── User.cs                 # Потребител (Email, FullName, IsAdmin)
│   ├── Product.cs              # Продукт (тротинетка)
│   ├── Order.cs                # Поръчка (статус, доставка, сума)
│   ├── OrderItem.cs            # Артикул в поръчка
│   ├── OrderStatus.cs          # Enum (Pending, Processing, Shipped, Delivered, Cancelled)
│   ├── CheckoutViewModel.cs    # Валидация при checkout
│   └── DeliveryValidation.cs   # Regex за телефон/адрес/град
├── Views/
│   ├── Account/                # Login, Register, Orders, OrderDetails
│   ├── Admin/                  # Dashboard, Orders, Products, Users
│   ├── Cart/                   # Index, Checkout, OrderConfirmation
│   ├── Product/                # Index, Create, Edit, Details, Delete
│   └── Shared/                 # _Layout, _ValidationScripts
├── Data/
│   ├── AppDbContext.cs         # EF Context
│   └── DbSeeder.cs             # Seed данни (demo user, admin user, продукти)
├── Database/
│   └── scooters.db             # SQLite база
└── Migrations/                 # EF миграции
```

## 🚦 Стартиране

### Предварителни изисквания
- .NET 8.0 SDK
- SQLite (вградена в EF Core)

### Инсталация

1. **Clone на репото:**
```bash
git clone https://github.com/AlexDimitrov4444/Scooters.git
cd Scooters
```

2. **Прилагане на миграциите:**
```bash
dotnet ef database update
```

3. **Стартиране на приложението:**
```bash
dotnet run --project Scooters
```

4. **Отваряне в браузър:**
```
https://localhost:5001
```

## 👤 Demo акаунти

### Обикновен потребител
- **Email:** demo@volt.bg
- **Парола:** Demo123!

### Администратор
- **Email:** admin@scooters.bg
- **Парола:** Admin123!

## 📋 Основни workflow-и

### 1. Регистрация и вход
```
Register → Валидация (парола 8+ символи) → Автоматичен вход
Login → Email ИЛИ FullName → Cookie сесия
```

### 2. Поръчка
```
Каталог → Добави в количка → Checkout (валидация адрес/телефон) 
→ Order Confirmation → Моите поръчки
```

### 3. Админ управление
```
Admin Login → Dashboard → Поръчки (промяна статус) 
→ Продукти (CRUD) → Потребители (преглед)
```

## 🔒 Сигурност

- ✅ Password hashing с `IPasswordHasher<User>`
- ✅ Anti-CSRF tokens (`[ValidateAntiForgeryToken]`)
- ✅ Authorization policies (`[Authorize(Policy="AdminOnly")]`)
- ✅ Ownership проверки (потребител вижда само своите поръчки)
- ✅ Input validation (Regex за име, адрес, телефон)
- ✅ SQL Injection защита (EF Core parameterized queries)

## 📊 База данни

### Таблици
- **Users** - потребители (Email уникален index)
- **Products** - продукти (тротинетки)
- **Orders** - поръчки (FK към Users с Restrict)
- **OrderItems** - артикули (FK към Orders с Cascade delete)

### Seed данни
- 1 demo потребител
- 1 admin потребител
- 5 продукта (тротинетки)

## 🎨 UI/UX Features

- 🎨 Bootstrap 5 responsive дизайн
- 🌙 Тъмен purple theme
- 👁️ Password toggle (show/hide) с Bootstrap Icons
- ✅ Client-side + server-side валидация
- 🔔 TempData alerts (success/error съобщения)
- 📱 Mobile-friendly навигация
- 🛡️ Accessibility (ARIA labels, semantic HTML)

## 🧪 Валидации

### Регистрация
```csharp
FullName: ^[А-Яа-яA-Za-z\s\-]+$  // Само букви, интервали, тирета
Email: [EmailAddress]             // ASP.NET валиден имейл
Password: ^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$
```

### Доставка
```csharp
Phone: ^0[0-9]{9}$               // 0888888888
Address: (ул|бул|пл)\. .+        // "ул. Васил Левски 10"
City: ^[А-Яа-я\s\-]+$            // Само кирилица
```

## 📝 TODO / Бъдещи подобрения

- [ ] Pagination за продуктите
- [ ] Image upload за продукти
- [ ] Email notifications при промяна на статус
- [ ] Advanced filtering (цена, скорост, обхват)
- [ ] User profile редакция
- [ ] Forgot password functionality
- [ ] Integration tests
- [ ] Docker containerization

## 👨‍💻 Автор

**Alex Dimitrov**  
GitHub: [@AlexDimitrov4444](https://github.com/AlexDimitrov4444)

## 📄 Лиценз

Този проект е създаден за учебни цели.

---

⚡ **VoltRide** - Вашият партньор за електрическа мобилност!
