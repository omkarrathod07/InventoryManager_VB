# Suchi – Inventory Management System

![Platform](https://shields.io)
![Framework](https://shields.io)
![Language](https://shields.io)
![Database](https://shields.io)

**Suchi** is a role-based desktop Inventory Management System built with **VB.NET (.NET Framework 4.8)** and **SQL Server LocalDB (`.mdf`)**. It streamlines stock tracking, enforces position-based access control across staff accounts, and generates formatted multi-page inventory valuation reports without requiring an external database server.

---

## ✨ Key Features

* **Role-Based Access Control (`LoginForm`):** Authenticates users against a local SQL database and enforces distinct permissions based on job position:
  * **Admin:** Full access to product CRUD operations, reporting, and user account management.
  * **Staff A:** Permitted to add new products and update existing stock details.
  * **Staff B:** Restricted to viewing and deleting product records.
* **Inventory CRUD & Live Search (`Product`):** Add, edit, delete, and filter inventory items in real time by product name, category, quantity, and unit price using parameterized ADO.NET SQL queries.
* **Admin User Management (`UserManagement`):** Dedicated Admin-only interface to create, modify, and remove staff accounts while preventing duplicate usernames or accidental deletion of the primary admin account.
* **Multi-Page Stock Report Printing:** Built-in `PrintDocument` and `PrintPreviewDialog` integration that formats current/filtered inventory records into paginated reports with timestamps, active user role attribution, and automatic total stock valuation (supports **Microsoft Print to PDF**).

---

## 🛠️ Tech Stack

* **Language:** Visual Basic .NET (VB.NET)
* **Framework:** .NET Framework 4.8 (Windows Forms)
* **Database:** SQL Server LocalDB (`InventoryDB.mdf`) via `System.Data.SqlClient`
* **IDE:** Visual Studio

---

## 🗄️ Database Schema

The local database (`InventoryDB.mdf`) consists of two main tables:

### `Products`

| Column | Type | Constraints |
| :--- | :--- | :--- |
| `ProductID` | `INT` | `PRIMARY KEY, IDENTITY(1,1)` |
| `ProductName` | `NVARCHAR(100)` | `NOT NULL` |
| `Category` | `NVARCHAR(50)` | `NULL` |
| `Quantity` | `INT` | `NOT NULL` |
| `UnitPrice` | `DECIMAL(10, 2)` | `NOT NULL` |

### `Users`

| Column | Type | Constraints |
| :--- | :--- | :--- |
| `UserID` | `INT` | `PRIMARY KEY, IDENTITY(1,1)` |
| `Username` | `NVARCHAR(50)` | `NOT NULL, UNIQUE` |
| `Password` | `NVARCHAR(50)` | `NOT NULL` |
| `Role` | `NVARCHAR(20)` | `NOT NULL` (`Admin`, `Staff A`, `Staff B`) |

---

## 🚀 Getting Started

### Prerequisites
* Windows OS
* [Visual Studio 2019 / 2022](https://microsoft.com) with the **.NET desktop development** workload installed
* **SQL Server Express LocalDB** (included with Visual Studio)

### Installation & Setup
1. **Clone the repository:**
   ```bash
   git clone https://github.com/omkarrathod07/InventoryManager_VB
   ```
2. **Open the solution:**
   Double-click the `.sln` file in Visual Studio.
3. **Verify database properties:**
   In **Solution Explorer**, select `InventoryDB.mdf` and ensure **Copy to Output Directory** is set to `Copy if newer` so your changes persist across builds.
4. **Run the project:**
   Press `F5` (or click **Start**) to launch `LoginForm`.

---

## 🔐 Default Login Credentials

| Role | Username | Password | Permissions |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `admin123` | All Product CRUD + User Management + Reports |
| **Staff A** | `staffa` | `staffa123` | Add & Update Products + Reports |
| **Staff B** | `staffb` | `staffb123` | Delete Products + Reports |

---

## 🔮 Future Enhancements

* Password hashing (`SHA-256`) for stored user credentials
* Low-stock visual alerts and automated reorder thresholds
* Sales / billing module with stock-out deduction and receipt printing
* CSV / Excel export alongside printed reports

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).