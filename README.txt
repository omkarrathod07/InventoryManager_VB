Suchi Login:
Username / Password
admin / admin123

Suchi – Inventory Management System (VB.NET, .NET Framework 4.8, SQL Server LocalDB)
Developed a desktop inventory tracking application featuring multi-tier role-based authentication (Admin, Staff A, Staff B), full product CRUD operations with real-time search, 
Admin-only user management, and automated multi-page stock valuation report printing.

Overview - Suchi is a Windows Forms desktop application designed to replace manual stock registers with a structured, local database-driven inventory system. 
Built on the .NET Framework 4.8 using VB.NET and ADO.NET, the application stores records locally in a SQL Server .mdf database file without requiring external server setup.

Key Modules & Features:
• Role-Based Access Control (RBAC): Enforces distinct operational permissions upon login—Admin holds full system and user-management privileges, Staff A handles adding and updating stock, and Staff B manages stock removal.
• Inventory Management (Product Module): Supports adding, editing, deleting, and live-filtering products by name, category, quantity, and unit price using parameterized SQL queries.
• User Administration (UserManagement Module): Enables administrators to create, modify, and remove staff accounts while protecting primary admin credentials.
• Automated Stock Reporting: Uses PrintDocument and PrintPreviewDialog to generate formatted, multi-page inventory reports complete with timestamps, active user role tracking, and automatic total stock valuation.