#  Purchase Order Management System (Console – C#)

A console-based Purchase Order Management System built in C# that demonstrates enterprise-style business workflows similar to SAP MM / S/4HANA.

This project focuses on **status-driven logic**, **validation**, and **clean separation of concerns**, commonly used in real-world backend systems.

---

##  Features

- Create Purchase Orders
- Add line items to Purchase Orders
- Automatic total calculation
- Submit Purchase Orders for approval
- Approve or reject submitted Purchase Orders
- Status-based action control
- View all Purchase Orders and their details

---

##  Business Workflow (SAP-style)


### Status Rules
- **Draft**
  - Items can be added
  - Purchase Order can be submitted
- **Submitted**
  - No edits allowed
  - Awaiting approval or rejection
- **Approved / Rejected**
  - Final states
  - Read-only

All rules are enforced in the **service layer**, not the UI.

---

##  Architecture

The project follows a clean, layered structure:

PurchaseOrderSystem
│
├── Models // Business entities and enums
├── Services // Business rules and workflow logic
└── Program.cs // Console UI (no business logic)


This mirrors enterprise and SAP-style backend design.

---

##  Technologies Used

- C# (.NET Console Application)
- Visual Studio Code
- Git & GitHub

---

##  Purpose of This Project

This project was built to demonstrate:
- Business process modeling
- State-driven validation
- Separation of concerns
- SAP-style backend thinking
- Readable and maintainable C# code

It is intended as a **portfolio project** for junior developer roles and enterprise system environments.

---

## 👤 Author

**Zolani Mjikeliso**
