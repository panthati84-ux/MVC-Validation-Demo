# ASP.NET MVC Validation Demo

A demonstration project that explains **Client-Side and Server-Side Validation in ASP.NET MVC**.

This project shows how to validate user input using:

- Data Annotations (Server-side validation)
- jQuery Validation (Client-side validation)
- ModelState validation in controllers

The application ensures that user inputs are **validated before processing**, improving both **data integrity and user experience**.

---

# 🚀 Tech Stack

| Technology | Purpose |
|------------|--------|
| ASP.NET MVC 5 | Web framework |
| .NET Framework | Runtime |
| C# | Backend logic |
| Razor Views | UI rendering |
| jQuery Validation | Client-side validation |
| Bootstrap | UI styling |
| Visual Studio | Development |

---

# 📂 Project Structure

```
MVC-Validation-Demo
│
├── App_Data
│
├── App_Start
│   ├── BundleConfig.cs
│   ├── FilterConfig.cs
│   └── RouteConfig.cs
│
├── Controllers
│   └── EmployeeController.cs
│
├── Models
│   └── Employee.cs
│
├── Views
│   ├── Employee
│   │   ├── Create.cshtml
│   │   └── Details.cshtml
│   └── Shared
│       ├── _Layout.cshtml
│       └── Error.cshtml
│
├── Scripts
│   ├── jquery.validate.js
│   ├── jquery.validate.unobtrusive.js
│
├── Content
│
├── Global.asax
├── Web.config
└── packages.config
```

---

# 🧠 What This Project Demonstrates

This project covers:

✔ Model validation using Data Annotations  
✔ Client-side validation using jQuery  
✔ Server-side validation using ModelState  
✔ Error message display in UI  
✔ Validation flow from UI to controller  

---

# 🔄 Validation Flow

```
User Input
   │
   ▼
Client-Side Validation (jQuery)
   │
   ▼
Server-Side Validation (ModelState)
   │
   ▼
Controller Action
   │
   ▼
View with Success/Error Messages
```

---

# 🧩 Model Example

Validation rules are defined using **Data Annotations**.

```csharp
public class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; }

    [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
    public int Age { get; set; }
}
```

---

# 📌 Server-Side Validation

Controller checks validation using **ModelState**.

```csharp
[HttpPost]
public ActionResult Create(Employee employee)
{
    if (ModelState.IsValid)
    {
        return View("Details", employee);
    }

    return View(employee);
}
```

---

# 📌 Client-Side Validation

Enabled using:

- `jquery.validate.js`
- `jquery.validate.unobtrusive.js`

These scripts automatically validate form inputs in the browser.

---

# 📌 Example Validation Rules

| Field | Validation |
|------|-----------|
| Name | Required |
| Email | Required + Email format |
| Age | Range (18–60) |

---

# 📷 Example Flow

1. User opens Create Employee page  
2. User enters invalid data  
3. Client-side validation shows error messages  
4. If bypassed, server-side validation triggers  
5. Valid data redirects to Details page  

---

# ▶ Running the Project

### 1 Clone Repository

```
git clone https://github.com/yourusername/MVC-Validation-Demo.git
```

---

### 2 Open the Project

Open in **Visual Studio**

```
MVC-Validation-Demo.sln
```

---

### 3 Run the Application

Press:

```
F5
```

---

# 🎯 Learning Outcomes

After completing this project, you will understand:

✔ Difference between client-side and server-side validation  
✔ How Data Annotations work  
✔ How ModelState validates data  
✔ How validation errors are displayed in UI  
✔ MVC validation pipeline  

---


# 👨‍💻 Author

**Praveen Anthati**  
.NET Full Stack Developer
